using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using NirmalaAstrology_Web.DAL;
using NirmalaAstrology_Web.Models;

namespace NirmalaAstrology_Web.Services
{
    /// <summary>
    /// Reads, validates, updates /data/mantras.json and mirrors entries to tbl_mantra.
    /// </summary>
    public sealed class MantraCatalogService
    {
        private static readonly object FileLock = new object();

        public string GetJsonFilePath()
        {
            try
            {
                if (HttpContext.Current != null && HttpContext.Current.Server != null)
                    return HttpContext.Current.Server.MapPath("~/data/mantras.json");
            }
            catch { }
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", "mantras.json");
        }

        public MantraDataset LoadDataset()
        {
            string path = GetJsonFilePath();
            lock (FileLock)
            {
                try
                {
                    if (File.Exists(path))
                    {
                        var json = File.ReadAllText(path);
                        var ds = JsonConvert.DeserializeObject<MantraDataset>(json);
                        if (ds != null && ds.mantras != null) return ds;
                    }
                }
                catch { }
            }
            return new MantraDataset { version = 1, mantras = new List<MantraItem>() };
        }

        public string LoadRawJson()
        {
            string path = GetJsonFilePath();
            lock (FileLock)
            {
                if (File.Exists(path)) return File.ReadAllText(path);
            }
            return JsonConvert.SerializeObject(new MantraDataset { version = 1 }, Formatting.Indented);
        }

        public MantraItem GetMantraForDay(DateTime date)
        {
            var ds = LoadDataset();
            if (ds.mantras == null || ds.mantras.Count == 0) return null;
            string dayName = date.DayOfWeek.ToString();
            var match = ds.mantras.FirstOrDefault(m => string.Equals(m.day, dayName, StringComparison.OrdinalIgnoreCase));
            return match ?? ds.mantras[0];
        }

        public string SaveRawJson(string rawJson, out MantraDataset parsed)
        {
            parsed = null;
            if (string.IsNullOrWhiteSpace(rawJson))
                return "JSON content cannot be empty.";
            try
            {
                parsed = JsonConvert.DeserializeObject<MantraDataset>(rawJson);
                if (parsed == null || parsed.mantras == null || parsed.mantras.Count == 0)
                    return "JSON must contain a non-empty 'mantras' array.";
                foreach (var m in parsed.mantras)
                {
                    if (m.id <= 0 || string.IsNullOrWhiteSpace(m.title) || string.IsNullOrWhiteSpace(m.sanskrit))
                        return "Every mantra must have a positive 'id', 'title', and 'sanskrit' text.";
                    if (m.count <= 0) m.count = 108;
                    if (string.IsNullOrWhiteSpace(m.day)) m.day = "Any";
                }
            }
            catch (Exception ex)
            {
                return "Invalid JSON format: " + ex.Message;
            }

            string path = GetJsonFilePath();
            string formatted = JsonConvert.SerializeObject(parsed, Formatting.Indented);
            lock (FileLock)
            {
                string dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
                File.WriteAllText(path, formatted, System.Text.Encoding.UTF8);
            }
            SyncJsonToDatabase(parsed);
            return null;
        }

        public void SaveDataset(MantraDataset ds)
        {
            string formatted = JsonConvert.SerializeObject(ds, Formatting.Indented);
            MantraDataset parsed;
            var err = SaveRawJson(formatted, out parsed);
            if (!string.IsNullOrEmpty(err)) throw new InvalidOperationException(err);
        }

        public void SyncJsonToDatabase(MantraDataset dataset = null)
        {
            var ds = dataset ?? LoadDataset();
            if (ds == null || ds.mantras == null) return;
            try
            {
                using (var db = new DatabaseHelper())
                {
                    db.ExecuteNonQuery("DELETE FROM tbl_mantra");
                    const string sql = @"INSERT INTO tbl_mantra
  (mantra_id, day_name, deity, title, sanskrit, transliteration, meaning, benefit, chant_count, audio_url)
VALUES (@Id, @Day, @Deity, @Title, @Sanskrit, @Trans, @Meaning, @Benefit, @Count, @Audio)";
                    foreach (var m in ds.mantras)
                    {
                        db.ExecuteNonQuery(sql,
                            new MySqlParameter("@Id", m.id),
                            new MySqlParameter("@Day", m.day ?? "Any"),
                            new MySqlParameter("@Deity", m.deity ?? ""),
                            new MySqlParameter("@Title", m.title ?? ""),
                            new MySqlParameter("@Sanskrit", m.sanskrit ?? ""),
                            new MySqlParameter("@Trans", m.transliteration ?? ""),
                            new MySqlParameter("@Meaning", m.meaning ?? ""),
                            new MySqlParameter("@Benefit", m.benefit ?? ""),
                            new MySqlParameter("@Count", m.count > 0 ? m.count : 108),
                            new MySqlParameter("@Audio", m.audioUrl ?? ""));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("[MantraCatalogService.Sync] " + ex.Message);
            }
        }
    }
}
