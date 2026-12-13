using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Threading;
using System.Web.Hosting;
using MySql.Data.MySqlClient;
using NirmalaAstrology_Web.DAL;

namespace NirmalaAstrology_Web.Repositories
{
    /// <summary>
    /// Legacy equivalent: Access <c>MatchDet</c> 36×36 guna matrix
    /// (<c>nMatchMaking.FindGunaString_FrVb6</c> / <c>mMatching.bas</c>).
    /// MySQL: <c>tbl_match_det</c> columns <c>field_01</c>…<c>field_36</c> map to Access <c>Field1</c>…<c>Field36</c>.
    /// Matrix is static master data — loaded once per AppDomain.
    /// If the table is missing or empty, the seed file fills memory (and is inserted when the database allows it).
    /// </summary>
    public sealed class MatchDetRepository
    {
        private static readonly object Gate = new object();
        private static string[,] _matrix; // [row 1..36, col 1..36]

        private const string CreateSql =
            "CREATE TABLE IF NOT EXISTS tbl_match_det (" +
            "id SMALLINT UNSIGNED NOT NULL," +
            "field_01 VARCHAR(64) NOT NULL DEFAULT ''," +
            "field_02 VARCHAR(64) NOT NULL DEFAULT ''," +
            "field_03 VARCHAR(64) NOT NULL DEFAULT ''," +
            "field_04 VARCHAR(64) NOT NULL DEFAULT ''," +
            "field_05 VARCHAR(64) NOT NULL DEFAULT ''," +
            "field_06 VARCHAR(64) NOT NULL DEFAULT ''," +
            "field_07 VARCHAR(64) NOT NULL DEFAULT ''," +
            "field_08 VARCHAR(64) NOT NULL DEFAULT ''," +
            "field_09 VARCHAR(64) NOT NULL DEFAULT ''," +
            "field_10 VARCHAR(64) NOT NULL DEFAULT ''," +
            "field_11 VARCHAR(64) NOT NULL DEFAULT ''," +
            "field_12 VARCHAR(64) NOT NULL DEFAULT ''," +
            "field_13 VARCHAR(64) NOT NULL DEFAULT ''," +
            "field_14 VARCHAR(64) NOT NULL DEFAULT ''," +
            "field_15 VARCHAR(64) NOT NULL DEFAULT ''," +
            "field_16 VARCHAR(64) NOT NULL DEFAULT ''," +
            "field_17 VARCHAR(64) NOT NULL DEFAULT ''," +
            "field_18 VARCHAR(64) NOT NULL DEFAULT ''," +
            "field_19 VARCHAR(64) NOT NULL DEFAULT ''," +
            "field_20 VARCHAR(64) NOT NULL DEFAULT ''," +
            "field_21 VARCHAR(64) NOT NULL DEFAULT ''," +
            "field_22 VARCHAR(64) NOT NULL DEFAULT ''," +
            "field_23 VARCHAR(64) NOT NULL DEFAULT ''," +
            "field_24 VARCHAR(64) NOT NULL DEFAULT ''," +
            "field_25 VARCHAR(64) NOT NULL DEFAULT ''," +
            "field_26 VARCHAR(64) NOT NULL DEFAULT ''," +
            "field_27 VARCHAR(64) NOT NULL DEFAULT ''," +
            "field_28 VARCHAR(64) NOT NULL DEFAULT ''," +
            "field_29 VARCHAR(64) NOT NULL DEFAULT ''," +
            "field_30 VARCHAR(64) NOT NULL DEFAULT ''," +
            "field_31 VARCHAR(64) NOT NULL DEFAULT ''," +
            "field_32 VARCHAR(64) NOT NULL DEFAULT ''," +
            "field_33 VARCHAR(64) NOT NULL DEFAULT ''," +
            "field_34 VARCHAR(64) NOT NULL DEFAULT ''," +
            "field_35 VARCHAR(64) NOT NULL DEFAULT ''," +
            "field_36 VARCHAR(64) NOT NULL DEFAULT ''," +
            "PRIMARY KEY (id)" +
            ") ENGINE=InnoDB DEFAULT CHARSET=utf8mb4";

        public void EnsureReady()
        {
            EnsureLoaded();
        }

        public string GetGunaString(int rowId, int column)
        {
            if (rowId < 1 || rowId > 36 || column < 1 || column > 36)
                throw new ArgumentOutOfRangeException("column", "MatchDet coordinates must be 1-36.");

            EnsureLoaded();
            return _matrix[rowId, column] ?? "";
        }

        private static void EnsureLoaded()
        {
            if (_matrix != null) return;
            lock (Gate)
            {
                if (_matrix != null) return;
                string[,] grid = null;
                Exception dbError = null;
                try
                {
                    grid = TryLoadDatabase();
                }
                catch (Exception ex)
                {
                    dbError = ex;
                    System.Diagnostics.Trace.WriteLine("[MatchDet] database load failed: " + ex.Message);
                }

                if (!MatrixHasData(grid))
                {
                    var fromFile = TryLoadSeedFile();
                    if (MatrixHasData(fromFile))
                    {
                        grid = fromFile;
                        if (dbError == null)
                        {
                            try
                            {
                                PersistSeed(fromFile);
                            }
                            catch (Exception ex)
                            {
                                System.Diagnostics.Trace.WriteLine("[MatchDet] seed insert skipped: " + ex.Message);
                            }
                        }
                    }
                }

                if (!MatrixHasData(grid))
                {
                    throw new InvalidOperationException("tbl_match_det is not available. The guna matrix could not be loaded.");
                }

                Thread.MemoryBarrier();
                _matrix = grid;
            }
        }

        private static string[,] TryLoadDatabase()
        {
            using (var db = new DatabaseHelper())
            {
                DataTable count;
                try
                {
                    count = db.ExecuteDataTable("SELECT COUNT(*) AS n FROM tbl_match_det");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.WriteLine("[MatchDet] table missing: " + ex.Message);
                    return new string[37, 37];
                }

                var n = 0;
                if (count.Rows.Count > 0 && count.Rows[0]["n"] != DBNull.Value)
                    n = Convert.ToInt32(count.Rows[0]["n"]);
                if (n < 36)
                    return new string[37, 37];

                return GridFromTable(db.ExecuteDataTable("SELECT * FROM tbl_match_det ORDER BY id"));
            }
        }

        private static void PersistSeed(string[,] grid)
        {
            using (var db = new DatabaseHelper())
            {
                db.ExecuteNonQuery(CreateSql);
                var cols = new StringBuilder("id");
                var parms = new StringBuilder("@id");
                for (var c = 1; c <= 36; c++)
                {
                    cols.Append(",field_").Append(c.ToString("00"));
                    parms.Append(",@f").Append(c.ToString("00"));
                }
                var sql = "INSERT IGNORE INTO tbl_match_det (" + cols + ") VALUES (" + parms + ")";
                for (var id = 1; id <= 36; id++)
                {
                    if (string.IsNullOrEmpty(grid[id, 1])) continue;
                    var parameters = new MySqlParameter[37];
                    parameters[0] = new MySqlParameter("@id", id);
                    for (var c = 1; c <= 36; c++)
                        parameters[c] = new MySqlParameter("@f" + c.ToString("00"), grid[id, c] ?? "");
                    db.ExecuteNonQuery(sql, parameters);
                }
            }
        }

        private static string[,] GridFromTable(DataTable dt)
        {
            var grid = new string[37, 37];
            if (dt == null) return grid;
            foreach (DataRow row in dt.Rows)
            {
                if (!dt.Columns.Contains("id")) continue;
                var id = Convert.ToInt32(row["id"]);
                if (id < 1 || id > 36) continue;
                for (var col = 1; col <= 36; col++)
                {
                    var name = "field_" + col.ToString("00");
                    if (!row.Table.Columns.Contains(name)) continue;
                    var v = row[name];
                    grid[id, col] = v == null || v == DBNull.Value ? "" : Convert.ToString(v);
                }
            }
            return grid;
        }

        private static string[,] TryLoadSeedFile()
        {
            var path = FindSeedFile();
            if (!string.IsNullOrEmpty(path))
            {
                var fromFile = ParseSeedLines(File.ReadLines(path));
                if (MatrixHasData(fromFile)) return fromFile;
            }
            return ParseSeedLines(ReadEmbeddedSeedLines());
        }

        private static List<string> ReadEmbeddedSeedLines()
        {
            var lines = new List<string>();
            var asm = typeof(MatchDetRepository).Assembly;
            var stream = asm.GetManifestResourceStream("NirmalaAstrology_Web.tbl_match_det_seed.sql");
            if (stream == null)
            {
                var names = asm.GetManifestResourceNames();
                for (var i = 0; i < names.Length; i++)
                {
                    if (names[i].EndsWith("tbl_match_det_seed.sql", StringComparison.OrdinalIgnoreCase))
                    {
                        stream = asm.GetManifestResourceStream(names[i]);
                        break;
                    }
                }
            }
            if (stream == null) return lines;
            using (stream)
            using (var reader = new StreamReader(stream))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                    lines.Add(line);
            }
            return lines;
        }

        private static string FindSeedFile()
        {
            var roots = new List<string>();
            try
            {
                var mapped = HostingEnvironment.MapPath("~/App_Data");
                if (!string.IsNullOrEmpty(mapped)) roots.Add(mapped);
            }
            catch
            {
                // non-web host
            }

            var baseDir = AppDomain.CurrentDomain.BaseDirectory ?? "";
            roots.Add(Path.Combine(baseDir, "App_Data"));
            roots.Add(Path.GetFullPath(Path.Combine(baseDir, "..", "App_Data")));
            roots.Add(Path.GetFullPath(Path.Combine(baseDir, "..", "..", "App_Data")));

            var names = new[] { "tbl_match_det_seed.sql", Path.Combine("migration", "load_core.sql"), Path.Combine("bigrock", "02_match_and_natives.sql") };
            foreach (var root in roots)
            {
                if (string.IsNullOrEmpty(root)) continue;
                foreach (var name in names)
                {
                    var path = Path.Combine(root, name);
                    if (File.Exists(path)) return path;
                }
            }
            return null;
        }

        private static string[,] ParseSeedLines(IEnumerable<string> rawLines)
        {
            var grid = new string[37, 37];
            if (rawLines == null) return grid;
            foreach (var raw in rawLines)
            {
                var line = raw.Trim();
                if (line.IndexOf("tbl_match_det", StringComparison.OrdinalIgnoreCase) < 0)
                    continue;
                if (!line.StartsWith("INSERT", StringComparison.OrdinalIgnoreCase))
                    continue;
                var open = line.IndexOf('(');
                var close = line.LastIndexOf(')');
                if (open < 0 || close <= open) continue;
                var parts = SplitSqlValues(line.Substring(open + 1, close - open - 1));
                if (parts.Length < 37) continue;
                int id;
                if (!int.TryParse(parts[0], out id) || id < 1 || id > 36) continue;
                for (var c = 1; c <= 36; c++)
                    grid[id, c] = Unquote(parts[c]);
            }
            return grid;
        }

        private static string[] SplitSqlValues(string body)
        {
            var list = new List<string>();
            var cur = new StringBuilder();
            var inQuote = false;
            for (var i = 0; i < body.Length; i++)
            {
                var ch = body[i];
                if (ch == '\'')
                {
                    inQuote = !inQuote;
                    cur.Append(ch);
                    continue;
                }
                if (ch == ',' && !inQuote)
                {
                    list.Add(cur.ToString().Trim());
                    cur.Clear();
                    continue;
                }
                cur.Append(ch);
            }
            if (cur.Length > 0) list.Add(cur.ToString().Trim());
            return list.ToArray();
        }

        private static string Unquote(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            if (value.Length >= 2 && value[0] == '\'' && value[value.Length - 1] == '\'')
                return value.Substring(1, value.Length - 2);
            return value;
        }

        private static bool MatrixHasData(string[,] grid)
        {
            if (grid == null) return false;
            for (var id = 1; id <= 36; id++)
            {
                if (string.IsNullOrEmpty(grid[id, 1]) || string.IsNullOrEmpty(grid[id, 36]))
                    return false;
            }
            return true;
        }
    }
}
