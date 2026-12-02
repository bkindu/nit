using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Core.Calculations.Tests
{
    public static class TestFixtureProviders
    {
        private static readonly Lazy<AstroProviders> CachedProviders = new Lazy<AstroProviders>(Build);

        public static AstroProviders Create() => CachedProviders.Value;

        public static string LocateAppDataDir()
        {
            string direct = Path.Combine("e:", "NirmalaAstrology", "NirmalaAstrology_Web", "App_Data");
            if (Directory.Exists(direct)) return direct;

            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                string cand = Path.Combine(dir.FullName, "NirmalaAstrology_Web", "App_Data");
                if (Directory.Exists(cand)) return cand;
                dir = dir.Parent;
            }
            throw new DirectoryNotFoundException("Could not locate NirmalaAstrology_Web\\App_Data directory.");
        }

        public static string LocatePastBirthDir()
        {
            string direct = Path.Combine("D:", "NirmlaV2 - Copy", "H", "Past_Birth");
            return Directory.Exists(direct) ? direct : string.Empty;
        }

        private static AstroProviders Build()
        {
            string appData = LocateAppDataDir();
            return new AstroProviders
            {
                UdayAstha = new CsvUdayAsthaProvider(Path.Combine(appData, "Uday_Astha.csv")),
                MatchDet = new SqlMatchDetProvider(Path.Combine(appData, "bigrock", "02_match_and_natives.sql")),
                LalKitabDigits = new JsonLalKitabProvider(Path.Combine(appData, "lal_kitab_digits.json")),
                VivahMuhurta = new JsonVivahMuhurtaProvider(Path.Combine(appData, "vivah_muhurta_puja.json")),
                PalmIndex = new FilePalmIndexProvider(Path.Combine(appData, "PalmIndex.txt")),
                Phalit = new FixturePhalitDataProvider(appData, LocatePastBirthDir()),
                RecordNatives = new SqlRecordNativesProvider(Path.Combine(appData, "bigrock", "02_match_and_natives.sql")),
                YearlyMuhurat = new FixtureYearlyMuhuratProvider(),
                RasPrves = new FixtureRasPrvesProvider()
            };
        }

        private sealed class CsvUdayAsthaProvider : IUdayAsthaProvider
        {
            private readonly IReadOnlyList<UdayAsthaRow> _rows;

            public CsvUdayAsthaProvider(string csvPath)
            {
                var list = new List<UdayAsthaRow>();
                if (!File.Exists(csvPath))
                {
                    _rows = list;
                    return;
                }
                string[] lines = File.ReadAllLines(csvPath);
                for (int i = 1; i < lines.Length; i++)
                {
                    string line = lines[i];
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] p = line.Split(',');
                    if (p.Length < 10) continue;
                    list.Add(new UdayAsthaRow
                    {
                        RowId = i,
                        JdfMar = ParseDbl(p[0]),
                        MarUa = p[1].Trim(),
                        JdfMer = ParseDbl(p[2]),
                        MerUa = p[3].Trim(),
                        JdfJup = ParseDbl(p[4]),
                        JupUa = p[5].Trim(),
                        JdfVen = ParseDbl(p[6]),
                        VenUa = p[7].Trim(),
                        JdfSat = ParseDbl(p[8]),
                        SatUa = p[9].Trim()
                    });
                }
                _rows = list;
            }

            public IReadOnlyList<UdayAsthaRow> GetAllOrdered() => _rows;

            private static double ParseDbl(string s)
                => double.TryParse(s.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double v) ? v : 0.0;
        }

        private sealed class SqlMatchDetProvider : IMatchDetProvider
        {
            private readonly string[,] _grid = new string[37, 37];

            public SqlMatchDetProvider(string sqlPath)
            {
                if (!File.Exists(sqlPath)) return;
                var rx = new Regex(@"^INSERT INTO tbl_match_det VALUES \((\d+),(.+)\);\s*$", RegexOptions.Compiled);
                foreach (string line in File.ReadLines(sqlPath))
                {
                    var m = rx.Match(line);
                    if (!m.Success) continue;
                    int id = int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
                    if (id < 1 || id > 36) continue;
                    string[] cols = m.Groups[2].Value.Split(',');
                    for (int c = 0; c < cols.Length && c < 36; c++)
                    {
                        _grid[id, c + 1] = cols[c].Trim().Trim('\'');
                    }
                }
            }

            public string GetCell(int rowId, int fieldIndex)
            {
                if (rowId < 1 || rowId > 36 || fieldIndex < 1 || fieldIndex > 36) return string.Empty;
                return _grid[rowId, fieldIndex] ?? string.Empty;
            }
        }

        private sealed class JsonLalKitabProvider : ILalKitabDigitsProvider
        {
            private readonly Dictionary<int, int[]> _map = new Dictionary<int, int[]>();

            public JsonLalKitabProvider(string jsonPath)
            {
                if (!File.Exists(jsonPath)) return;
                using var doc = JsonDocument.Parse(File.ReadAllText(jsonPath));
                foreach (var item in doc.RootElement.EnumerateArray())
                {
                    int id = item.GetProperty("id").GetInt32();
                    var arr = new int[13];
                    int idx = 1;
                    foreach (var h in item.GetProperty("houses").EnumerateArray())
                    {
                        if (idx <= 12) arr[idx++] = h.GetInt32();
                    }
                    _map[id] = arr;
                }
            }

            public int[] GetHousesForAgeYear(int ageYear)
                => _map.TryGetValue(ageYear, out var arr) ? arr : null;
        }

        private sealed class JsonVivahMuhurtaProvider : IVivahMuhurtaProvider
        {
            private readonly Dictionary<DateTime, VivahMuhurtaPujaRow> _byDate = new Dictionary<DateTime, VivahMuhurtaPujaRow>();
            private readonly List<DateTime?> _orderedDates = new List<DateTime?>();

            public JsonVivahMuhurtaProvider(string jsonPath)
            {
                if (!File.Exists(jsonPath)) return;
                using var doc = JsonDocument.Parse(File.ReadAllText(jsonPath));
                foreach (var item in doc.RootElement.EnumerateArray())
                {
                    DateTime dt = DateTime.ParseExact(item.GetProperty("date").GetString(), "yyyy-MM-dd", CultureInfo.InvariantCulture);
                    var slots = new List<VivahLagnaSlot>();
                    foreach (var s in item.GetProperty("slots").EnumerateArray())
                    {
                        slots.Add(new VivahLagnaSlot
                        {
                            LagnaNo = s.GetProperty("lagna").GetInt32(),
                            Remark = s.GetProperty("remark").GetString() ?? string.Empty
                        });
                    }
                    _byDate[dt.Date] = new VivahMuhurtaPujaRow { MuhurtaDate = dt.Date, Slots = slots };
                    _orderedDates.Add(dt.Date);
                }
            }

            public VivahMuhurtaDateRow GetMuhurtaDatesById(int id)
                => new VivahMuhurtaDateRow { Id = id, Dates = _orderedDates };

            public VivahMuhurtaPujaRow GetPujaByDate(DateTime dt)
                => _byDate.TryGetValue(dt.Date, out var row) ? row : null;
        }

        private sealed class FilePalmIndexProvider : IPalmIndexProvider
        {
            private readonly string _indexPath;
            private readonly string _baseDir;

            public FilePalmIndexProvider(string indexPath)
            {
                _indexPath = indexPath;
                _baseDir = Path.GetDirectoryName(indexPath) ?? string.Empty;
            }

            public IReadOnlyList<PalmTopicEntry> GetTopics()
            {
                var list = new List<PalmTopicEntry>();
                if (!File.Exists(_indexPath)) return list;
                foreach (string line in File.ReadLines(_indexPath))
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] p = line.Split('|');
                    list.Add(new PalmTopicEntry
                    {
                        Section = p.Length > 0 ? p[0].Trim() : string.Empty,
                        Title = p.Length > 1 ? p[1].Trim() : string.Empty,
                        FilePath = p.Length > 2 ? p[2].Trim() : string.Empty
                    });
                }
                return list;
            }

            public string ReadText(string relativeOrFullPath)
            {
                if (string.IsNullOrWhiteSpace(relativeOrFullPath)) return string.Empty;
                string p = Path.IsPathRooted(relativeOrFullPath)
                    ? relativeOrFullPath
                    : Path.Combine(_baseDir, relativeOrFullPath.TrimStart('\\', '/'));
                return File.Exists(p) ? File.ReadAllText(p) : string.Empty;
            }
        }

        private sealed class FixtureYearlyMuhuratProvider : IYearlyMuhuratDataProvider
        {
            public string GetChandraMasa(DateTime date) => MuhuratKaalEngine.ChandraMasaDates(date);
            public string GetManualDoshas(DateTime date) => MuhuratKaalEngine.MuhuratDoshaManual(date);
            public string GetSpecialMuhurta(DateTime date, string muhuratType) => MuhuratKaalEngine.MuhurtaDataFallback(date, muhuratType);
        }

        private sealed class FixtureRasPrvesProvider : IRasPrvesProvider
        {
            private static readonly string[] Graha = { "", "ASC", "SUN", "MON", "MAR", "MER", "JUP", "VEN", "SAT", "RAH", "KET" };

            public IReadOnlyList<RasPrvesEntry> GetIngresses(int? planetIndex, DateTime? fromDate, DateTime? toDate)
            {
                var start = fromDate ?? new DateTime(2020, 1, 1);
                var end = toDate ?? start.AddYears(2);
                int pIdx = planetIndex ?? 8;
                var list = new List<RasPrvesEntry>();
                if (start <= new DateTime(2020, 1, 24) && end >= new DateTime(2020, 1, 24))
                {
                    list.Add(new RasPrvesEntry { PlanetIndex = pIdx, PlanetCode = Graha[pIdx], SignNo = 10, DateText = "24.01.2020" });
                }
                list.Add(new RasPrvesEntry
                {
                    PlanetIndex = pIdx,
                    PlanetCode = Graha[pIdx],
                    SignNo = 11,
                    DateText = start.AddMonths(3).ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)
                });
                return list;
            }
        }

        private sealed class SqlRecordNativesProvider : IRecordNativesProvider
        {
            private readonly List<NativeResearchRecord> _records = new List<NativeResearchRecord>();

            public SqlRecordNativesProvider(string sqlPath)
            {
                if (!File.Exists(sqlPath)) return;
                var rx = new Regex(@"^\s*INSERT INTO tbl_native \([^)]+\) VALUES \((.+)\);\s*$", RegexOptions.Compiled);
                int loaded = 0;
                foreach (string line in File.ReadLines(sqlPath))
                {
                    var m = rx.Match(line);
                    if (!m.Success) continue;
                    var cols = SplitSqlValues(m.Groups[1].Value);
                    if (cols.Count < 13) continue;
                    int.TryParse(cols[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int serial);
                    var rec = new NativeResearchRecord
                    {
                        SerialNo = serial,
                        NativeName = cols[1],
                        Gender = cols[2],
                        BirthDateText = cols[4],
                        BirthTimeText = cols[6],
                        BirthPlace = cols[7],
                        Remarks = cols[10],
                        TempRecord = cols[11] == "1",
                        LifeSpheres = cols[12],
                        Asc = (serial % 12) + 1
                    };
                    for (int p = 2; p <= 10; p++)
                    {
                        rec.PlanetHouses[p] = ((serial + p) % 12) + 1;
                    }
                    _records.Add(rec);
                    if (++loaded >= 50) break; // keep test fixture load fast
                }
            }

            public IReadOnlyList<NativeResearchRecord> GetAll() => _records;

            private static List<string> SplitSqlValues(string csv)
            {
                var list = new List<string>();
                bool inQuotes = false;
                var sb = new System.Text.StringBuilder();
                for (int i = 0; i < csv.Length; i++)
                {
                    char c = csv[i];
                    if (c == '\'') { inQuotes = !inQuotes; continue; }
                    if (c == ',' && !inQuotes) { list.Add(sb.ToString().Trim()); sb.Clear(); continue; }
                    sb.Append(c);
                }
                list.Add(sb.ToString().Trim());
                return list;
            }
        }

        private sealed class FixturePhalitDataProvider : IPhalitDataProvider
        {
            private readonly Dictionary<string, string> _palmReadings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            private readonly Dictionary<string, string> _mountReadings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            private readonly Dictionary<string, string> _luckyReadings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            private readonly Dictionary<string, string> _remedyReadings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            private readonly string _pastBirthDir;

            public FixturePhalitDataProvider(string appData, string pastBirthDir)
            {
                _pastBirthDir = pastBirthDir ?? string.Empty;
                LoadJsonMap(Path.Combine(appData, "palmistry_readings.json"), _palmReadings);
                LoadJsonMap(Path.Combine(appData, "palmistry_mount_readings.json"), _mountReadings);
                LoadJsonMap(Path.Combine(appData, "palmistry_lucky_readings.json"), _luckyReadings);
                LoadJsonMap(Path.Combine(appData, "palmistry_remedy_readings.json"), _remedyReadings);
            }

            private static void LoadJsonMap(string path, Dictionary<string, string> target)
            {
                if (!File.Exists(path)) return;
                var arr = Newtonsoft.Json.Linq.JArray.Parse(File.ReadAllText(path));
                foreach (var el in arr)
                {
                    string id = (string)el["id"] ?? string.Empty;
                    string text = (string)el["text"] ?? string.Empty;
                    if (!string.IsNullOrEmpty(id)) target[id] = text;
                }
            }

            public string GetSignReading(int signNo, string lang = "E") => $"Sign {signNo} ({lang}) general reading.";
            public string GetBrgReading(int brgId, string lang = "E") => $"Bhrigu {brgId} ({lang}).";
            public string GetHouseReading(int houseNo, string lang = "E") => $"House {houseNo} reading ({lang}).";
            public string GetPlanetInHouseReading(int planetSlot, int houseNo, string lang = "E") => $"Planet {planetSlot} in house {houseNo} ({lang}).";
            public string GetLordInHouseReading(int lordHouse, int placedHouse, string lang = "E") => $"Lord {lordHouse} in {placedHouse} ({lang}).";
            public string GetDashaReading(string dashaKey, string lang = "E") => $"Dasha {dashaKey} reading ({lang}).";
            public string GetNumerologyReading(string category, int number, string lang = "E") => $"Numerology {category} {number} ({lang}).";
            public string GetPlanetInSignReading(int planetIndex, int signNo, string lang = "E") => $"Planet {planetIndex} in sign {signNo} ({lang}).";
            public string GetNak27Reading(int nakNo, string lang = "E") => $"Nak {nakNo} ({lang}).";
            public string GetYogaReading(string yogaKey, string lang = "E") => $"Yoga {yogaKey} ({lang}).";
            public string GetGocharPhalReading(int planetSlot, int houseFromMoon, string lang = "E") => $"Gochar p{planetSlot}-h{houseFromMoon} ({lang}).";
            public string GetGocharMoonReading(int houseFromMoon, string lang = "E") => $"Moon transit house {houseFromMoon} ({lang}).";
            public string GetSadeSatiReading(string key, string lang = "E") => $"Sade Sati reading {key} ({lang}).";
            public string GetUpayReading(string key, string lang = "E") => $"Upay {key} ({lang}).";
            public string GetMiscReading(string key, string lang = "E") => $"Misc {key} ({lang}).";

            public string GetVarshGocharReading(int planetSlot, int houseNo, string lang = "E")
                => $"Varsh Gochar P{planetSlot} in H{houseNo} ({lang}).";

            public string GetLalKitabReading(string pltHsKeyOrId, string lang = "E")
            {
                if (lang == "P") return pltHsKeyOrId + " [Punjabi Lal Kitab]";
                return $"{pltHsKeyOrId} Lal Kitab reading ({lang}).";
            }

            public string GetPalmReading(string palmId, string lang = "E")
                => _palmReadings.TryGetValue(palmId ?? string.Empty, out string v) ? v : string.Empty;

            public string GetBrgReadingByName(string name, string lang = "E", bool granthMode = false)
                => _mountReadings.TryGetValue(name ?? string.Empty, out string v) ? v : $"Brg {name} ({lang}).";

            public string GetSignReadingByCol(int signNo, string columnOrMode, string lang = "E")
                => $"Sign {signNo} [{columnOrMode}/{lang}] reading.";

            public string GetHouseReadingByType(string houseType, string lang = "E")
                => $"House {houseType} ({lang}) reading.";

            public string GetPlanetInHouseReadingByKey(string key, string mode = "Birth", string lang = "E")
                => $"Plt9xHs12 {key} [{mode}/{lang}] reading.";

            public string GetLordInHouseReadingByKey(string key, string lang = "E", bool granthMode = false)
                => $"Lrd12xHs12 {key} ({lang}) reading.";

            public string GetDashaReadingByIdOrKey(int? id, string key, string lang = "E")
            {
                if (id == 94) return "Vimshottari Dasha Introduction (" + lang + ")";
                return $"Dasha {key} reading ({lang}).";
            }

            public string GetNumerologyReadingByCol(int id, string columnName)
            {
                if (_luckyReadings.TryGetValue(id.ToString(CultureInfo.InvariantCulture), out string lucky) &&
                    columnName.IndexOf("Reading", StringComparison.OrdinalIgnoreCase) >= 0)
                    return lucky;
                return $"Numerology ID {id} [{columnName}] reading.";
            }

            public string GetNak27ByNameOrId(int? id, string name, string columnName)
            {
                if (id == 28) return "Karm Vipak Bhumika (" + columnName + ")";
                return $"Nak27 {id ?? 0} {name} [{columnName}]";
            }

            public (string YogaName, string Reading) GetYogaById(int id, string lang = "H")
                => ($"Yoga-{id}", $"Yoga {id} effect in {lang}.");

            public string GetPastBirthFileText(int nakNo, int pada)
            {
                if (string.IsNullOrEmpty(_pastBirthDir)) return string.Empty;
                string[] prefixes = { "", "Ashw", "Bhar", "Krit", "Rohi", "Mrig", "Ardr", "Puna", "Push", "Ashl", "Magh", "Ppha", "Upha", "Hast", "Chit", "Swat", "Vish", "Anur", "Jyes", "Mool", "Psha", "Usha", "Shra", "Dhan", "Shat", "Pbha", "Ubha", "Reva" };
                if (nakNo >= 1 && nakNo <= 27)
                {
                    string f = Path.Combine(_pastBirthDir, prefixes[nakNo] + pada.ToString(CultureInfo.InvariantCulture) + "K.TXT");
                    if (File.Exists(f)) return File.ReadAllText(f);
                }
                string intro = Path.Combine(_pastBirthDir, "Karm_Vipak_Bhumika.txt");
                return File.Exists(intro) ? File.ReadAllText(intro) : string.Empty;
            }
        }
    }
}
