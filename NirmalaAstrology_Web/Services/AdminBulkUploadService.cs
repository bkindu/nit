using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Xml;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using NirmalaAstrology_Web.DAL;
using NirmalaAstrology_Web.Models;

namespace NirmalaAstrology_Web.Services
{
    /// <summary>
    /// Shared CSV/XLSX parse + batch logging for Admin master UPSERT uploads.
    /// </summary>
    public sealed class AdminBulkUploadService
    {
        private readonly AdminMasterService _masters = new AdminMasterService();

        public byte[] BuildTemplateCsv(string masterType)
        {
            string header;
            string sample;
            switch ((masterType ?? "").Trim().ToLowerInvariant())
            {
                case "place":
                case "places":
                    header = "place_name,state_name,country,latitude,longitude,time_zone,smt_corr,is_active";
                    sample = "Jaipur,Rajasthan,India,26.9124,75.7873,5.30,N,1";
                    break;
                case "article":
                case "articles":
                    header = "title,slug,summary,body_html,is_published";
                    sample = "Sample Article,sample-article,Short summary,<p>Body</p>,1";
                    break;
                case "mantra":
                case "mantras":
                    header = "title,deity,day_name,sanskrit,transliteration,meaning,benefit,chant_count,audio_url,is_active";
                    sample = "Gayatri,Surya,Sunday,ॐ...,Om...,Meaning,Benefit,108,,1";
                    break;
                case "remedy":
                case "remedies":
                    header = "title,planet_or_problem,description,procedure_text,is_active";
                    sample = "Shani Shanti,Saturn,Donate black sesame,Fast on Saturday,1";
                    break;
                case "user":
                case "users":
                    header = "username,email,mobile,display_name,password,role,licence_key,licence_expires_at,is_active";
                    sample = "demo.user,demo@example.com,9999999999,Demo User,ChangeMe123!,Public,,2027-12-31,1";
                    break;
                default:
                    throw new ArgumentException("Unknown master type: " + masterType);
            }
            return Encoding.UTF8.GetBytes(header + "\r\n" + sample + "\r\n");
        }

        public List<Dictionary<string, string>> Preview(Stream stream, string fileName, int maxRows = 20)
        {
            var table = ReadTable(stream, fileName);
            return table.Take(Math.Max(1, maxRows)).ToList();
        }

        public BulkUploadResult ProcessUpload(Stream stream, string fileName, string masterType, int? uploadedBy)
        {
            var rows = ReadTable(stream, fileName);
            var result = new BulkUploadResult
            {
                MasterType = NormalizeMaster(masterType),
                RowsTotal = rows.Count
            };

            int batchId = CreateBatch(result.MasterType, fileName ?? "upload.csv", uploadedBy, rows.Count);
            result.BatchId = batchId;

            for (int i = 0; i < rows.Count; i++)
            {
                int rowNum = i + 2; // header is row 1
                try
                {
                    string outcome = UpsertRow(result.MasterType, rows[i], uploadedBy);
                    if (outcome == "inserted") result.Inserted++;
                    else if (outcome == "updated") result.Updated++;
                    else result.Skipped++;
                }
                catch (Exception ex)
                {
                    result.Failed++;
                    var err = new BulkUploadError
                    {
                        RowNumber = rowNum,
                        Reason = ex.Message,
                        RawRowJson = JsonConvert.SerializeObject(rows[i])
                    };
                    result.Errors.Add(err);
                    LogError(batchId, err);
                }
            }

            FinalizeBatch(batchId, result);
            return result;
        }

        public byte[] BuildErrorReportCsv(BulkUploadResult result)
        {
            var sb = new StringBuilder();
            sb.AppendLine("row_number,reason,raw_row_json");
            foreach (var e in result.Errors ?? new List<BulkUploadError>())
            {
                sb.Append(e.RowNumber).Append(',')
                    .Append(CsvEscape(e.Reason)).Append(',')
                    .Append(CsvEscape(e.RawRowJson)).AppendLine();
            }
            return Encoding.UTF8.GetBytes(sb.ToString());
        }

        private string UpsertRow(string master, Dictionary<string, string> row, int? by)
        {
            switch (master)
            {
                case "place":
                    return _masters.UpsertPlace(row, by);
                case "article":
                    return _masters.UpsertArticle(row, by);
                case "mantra":
                    return _masters.UpsertMantra(row, by);
                case "remedy":
                    return _masters.UpsertRemedy(row, by);
                case "user":
                    return _masters.UpsertUser(row, by);
                default:
                    throw new InvalidOperationException("Unsupported master: " + master);
            }
        }

        public static List<Dictionary<string, string>> ReadTable(Stream stream, string fileName)
        {
            if (stream == null) throw new ArgumentNullException("stream");
            string ext = Path.GetExtension(fileName ?? "").ToLowerInvariant();
            if (ext == ".xlsx")
                return ReadXlsx(stream);
            return ReadCsv(stream);
        }

        public static List<Dictionary<string, string>> ReadCsv(Stream stream)
        {
            var list = new List<Dictionary<string, string>>();
            using (var reader = new StreamReader(stream, Encoding.UTF8, true, 1024, true))
            {
                string headerLine = reader.ReadLine();
                if (string.IsNullOrWhiteSpace(headerLine)) return list;
                var headers = ParseCsvLine(headerLine).Select(h => NormalizeHeader(h)).ToArray();
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    var cells = ParseCsvLine(line);
                    var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    for (int i = 0; i < headers.Length; i++)
                    {
                        if (string.IsNullOrEmpty(headers[i])) continue;
                        dict[headers[i]] = i < cells.Count ? (cells[i] ?? "").Trim() : "";
                    }
                    list.Add(dict);
                }
            }
            return list;
        }

        private static List<Dictionary<string, string>> ReadXlsx(Stream stream)
        {
            // Minimal sheet1 reader for files we generate (inlineStr) and simple shared-string sheets.
            using (var zip = new ZipArchive(stream, ZipArchiveMode.Read, true))
            {
                var shared = LoadSharedStrings(zip);
                var sheet = zip.GetEntry("xl/worksheets/sheet1.xml");
                if (sheet == null)
                {
                    sheet = zip.Entries.FirstOrDefault(e =>
                        e.FullName.StartsWith("xl/worksheets/sheet", StringComparison.OrdinalIgnoreCase)
                        && e.FullName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase));
                }
                if (sheet == null) throw new InvalidOperationException("XLSX has no worksheet.");

                var grid = new Dictionary<int, Dictionary<int, string>>();
                int maxRow = 0, maxCol = 0;
                using (var s = sheet.Open())
                using (var xr = XmlReader.Create(s))
                {
                    int row = 0, col = 0;
                    string cellType = null;
                    while (xr.Read())
                    {
                        if (xr.NodeType == XmlNodeType.Element && xr.LocalName == "c")
                        {
                            cellType = xr.GetAttribute("t");
                            var r = xr.GetAttribute("r");
                            ParseCellRef(r, out col, out row);
                            if (row > maxRow) maxRow = row;
                            if (col > maxCol) maxCol = col;
                        }
                        else if (xr.NodeType == XmlNodeType.Element && (xr.LocalName == "v" || xr.LocalName == "t"))
                        {
                            string val = xr.ReadElementContentAsString();
                            if (cellType == "s")
                            {
                                int idx;
                                if (int.TryParse(val, out idx) && idx >= 0 && idx < shared.Count)
                                    val = shared[idx];
                            }
                            if (!grid.ContainsKey(row)) grid[row] = new Dictionary<int, string>();
                            grid[row][col] = val ?? "";
                        }
                    }
                }

                if (maxRow < 1) return new List<Dictionary<string, string>>();
                var headers = new List<string>();
                Dictionary<int, string> headerRow;
                if (!grid.TryGetValue(1, out headerRow)) return new List<Dictionary<string, string>>();
                for (int c = 1; c <= maxCol; c++)
                {
                    string h;
                    headerRow.TryGetValue(c, out h);
                    headers.Add(NormalizeHeader(h));
                }

                var list = new List<Dictionary<string, string>>();
                for (int r = 2; r <= maxRow; r++)
                {
                    Dictionary<int, string> rowMap;
                    if (!grid.TryGetValue(r, out rowMap)) continue;
                    var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    bool any = false;
                    for (int c = 0; c < headers.Count; c++)
                    {
                        if (string.IsNullOrEmpty(headers[c])) continue;
                        string v;
                        rowMap.TryGetValue(c + 1, out v);
                        v = (v ?? "").Trim();
                        if (v.Length > 0) any = true;
                        dict[headers[c]] = v;
                    }
                    if (any) list.Add(dict);
                }
                return list;
            }
        }

        private static List<string> LoadSharedStrings(ZipArchive zip)
        {
            var list = new List<string>();
            var entry = zip.GetEntry("xl/sharedStrings.xml");
            if (entry == null) return list;
            using (var s = entry.Open())
            using (var xr = XmlReader.Create(s))
            {
                while (xr.Read())
                {
                    if (xr.NodeType == XmlNodeType.Element && xr.LocalName == "t")
                        list.Add(xr.ReadElementContentAsString());
                }
            }
            return list;
        }

        private static void ParseCellRef(string r, out int col, out int row)
        {
            col = 1; row = 1;
            if (string.IsNullOrEmpty(r)) return;
            int i = 0;
            int c = 0;
            while (i < r.Length && char.IsLetter(r[i]))
            {
                c = c * 26 + (char.ToUpperInvariant(r[i]) - 'A' + 1);
                i++;
            }
            col = c > 0 ? c : 1;
            int rn;
            if (int.TryParse(r.Substring(i), out rn)) row = rn;
        }

        public static List<string> ParseCsvLine(string line)
        {
            var cells = new List<string>();
            if (line == null) return cells;
            var sb = new StringBuilder();
            bool inQuotes = false;
            for (int i = 0; i < line.Length; i++)
            {
                char ch = line[i];
                if (inQuotes)
                {
                    if (ch == '"')
                    {
                        if (i + 1 < line.Length && line[i + 1] == '"') { sb.Append('"'); i++; }
                        else inQuotes = false;
                    }
                    else sb.Append(ch);
                }
                else
                {
                    if (ch == '"') inQuotes = true;
                    else if (ch == ',') { cells.Add(sb.ToString()); sb.Clear(); }
                    else sb.Append(ch);
                }
            }
            cells.Add(sb.ToString());
            return cells;
        }

        public static string NormalizeHeader(string h)
        {
            return (h ?? "").Trim().ToLowerInvariant().Replace(' ', '_');
        }

        public static string Get(Dictionary<string, string> row, params string[] keys)
        {
            if (row == null) return "";
            foreach (var k in keys)
            {
                string v;
                if (row.TryGetValue(k, out v) && !string.IsNullOrWhiteSpace(v))
                    return v.Trim();
            }
            return "";
        }

        public static bool GetBool(Dictionary<string, string> row, string key, bool defaultValue = true)
        {
            string v = Get(row, key);
            if (string.IsNullOrEmpty(v)) return defaultValue;
            if (v == "1" || v.Equals("true", StringComparison.OrdinalIgnoreCase) || v.Equals("yes", StringComparison.OrdinalIgnoreCase))
                return true;
            if (v == "0" || v.Equals("false", StringComparison.OrdinalIgnoreCase) || v.Equals("no", StringComparison.OrdinalIgnoreCase))
                return false;
            return defaultValue;
        }

        public static decimal GetDecimal(Dictionary<string, string> row, string key, decimal fallback = 0)
        {
            string v = Get(row, key);
            decimal d;
            if (decimal.TryParse(v, NumberStyles.Any, CultureInfo.InvariantCulture, out d)) return d;
            if (decimal.TryParse(v, NumberStyles.Any, CultureInfo.CurrentCulture, out d)) return d;
            return fallback;
        }

        private static string NormalizeMaster(string masterType)
        {
            switch ((masterType ?? "").Trim().ToLowerInvariant())
            {
                case "places": return "place";
                case "articles": return "article";
                case "mantras": return "mantra";
                case "remedies": return "remedy";
                case "users": return "user";
                default: return (masterType ?? "").Trim().ToLowerInvariant();
            }
        }

        private static string CsvEscape(string v)
        {
            if (v == null) return "";
            if (v.IndexOfAny(new[] { ',', '"', '\n', '\r' }) >= 0)
                return "\"" + v.Replace("\"", "\"\"") + "\"";
            return v;
        }

        private int CreateBatch(string master, string fileName, int? by, int total)
        {
            using (var db = new DatabaseHelper())
            {
                return db.ExecuteScalarWithIdentity(@"
INSERT INTO tbl_admin_upload_batch
(master_type, file_name, uploaded_by, rows_total, status)
VALUES (@m,@f,@by,@t,'Processing')",
                    new MySqlParameter("@m", master),
                    new MySqlParameter("@f", fileName ?? "upload"),
                    new MySqlParameter("@by", by.HasValue ? (object)by.Value : DBNull.Value),
                    new MySqlParameter("@t", total));
            }
        }

        private void LogError(int batchId, BulkUploadError err)
        {
            using (var db = new DatabaseHelper())
            {
                db.ExecuteNonQuery(@"
INSERT INTO tbl_admin_upload_error (batch_id, `row_number`, error_reason, raw_row_json)
VALUES (@b,@r,@e,@j)",
                    new MySqlParameter("@b", batchId),
                    new MySqlParameter("@r", err.RowNumber),
                    new MySqlParameter("@e", Trunc(err.Reason, 500)),
                    new MySqlParameter("@j", (object)err.RawRowJson ?? DBNull.Value));
            }
        }

        private void FinalizeBatch(int batchId, BulkUploadResult result)
        {
            using (var db = new DatabaseHelper())
            {
                db.ExecuteNonQuery(@"
UPDATE tbl_admin_upload_batch
SET rows_inserted=@i, rows_updated=@u, rows_skipped=@s, rows_failed=@f, status='Completed'
WHERE batch_id=@id",
                    new MySqlParameter("@i", result.Inserted),
                    new MySqlParameter("@u", result.Updated),
                    new MySqlParameter("@s", result.Skipped),
                    new MySqlParameter("@f", result.Failed),
                    new MySqlParameter("@id", batchId));
            }
        }

        private static string Trunc(string s, int max)
        {
            if (string.IsNullOrEmpty(s)) return s;
            return s.Length <= max ? s : s.Substring(0, max);
        }
    }
}
