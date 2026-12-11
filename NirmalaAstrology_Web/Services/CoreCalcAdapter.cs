using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using Core.Calculations;
using NirmalaAstrology_Web.Models;
using NirmalaAstrology_Web.Repositories;

namespace NirmalaAstrology_Web.Services
{
    /// <summary>
    /// Bridges ASP.NET MVC 5 / MySQL (NirmalaAstrology_Web) cleanly to Core.Calculations (.NET Standard 2.0).
    /// Handles packed VB6 atlas DD.MM / HH.MM (e.g., 5.30 = 5h30m, 30.20 = 30°20') AND decimal coordinates (e.g., 5.5, 28.6139).
    /// </summary>
    public static class CoreCalcAdapter
    {
        private static readonly object ProvidersLock = new object();
        private static AstroProviders _cachedProviders;

        public static double NormalizeCoordinateToDecimal(double value, bool forceDecimal = false)
        {
            if (forceDecimal) return value;
            double abs = Math.Abs(value);
            double frac = abs - Math.Floor(abs);
            double hundredths = Math.Round(frac * 100.0, 4);
            bool hasMoreThanTwoDecimals = Math.Abs(hundredths - Math.Round(hundredths)) > 0.01;
            if (hasMoreThanTwoDecimals || frac >= 0.60)
                return value;

            int sign = value < 0 ? -1 : 1;
            double whole = Math.Floor(abs);
            double mins = Math.Round(frac * 100.0);
            return sign * (whole + mins / 60.0);
        }

        public static double ParseTimeZoneToDecimal(string rawTz, double fallbackDecimal = 5.5)
        {
            if (string.IsNullOrWhiteSpace(rawTz)) return fallbackDecimal;
            string s = rawTz.Trim().Replace("UTC", "").Replace("GMT", "").Replace("IST", "5.5").Trim();
            if (s.Contains(":"))
            {
                string[] parts = s.Split(':');
                double hh, mm;
                if (parts.Length >= 2 &&
                    double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out hh) &&
                    double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out mm))
                {
                    int sign = hh < 0 || s.StartsWith("-") ? -1 : 1;
                    return sign * (Math.Abs(hh) + Math.Abs(mm) / 60.0);
                }
            }
            double val;
            if (!double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out val))
                return fallbackDecimal;

            return NormalizeTimeZoneToDecimal(val);
        }

        public static double NormalizeTimeZoneToDecimal(double tz)
        {
            double abs = Math.Abs(tz);
            double frac = Math.Round(abs - Math.Floor(abs), 4);
            if (Math.Abs(frac - 0.5) < 0.001 || Math.Abs(frac - 0.75) < 0.001 || Math.Abs(frac - 0.25) < 0.001)
                return tz;
            if (frac >= 0.60)
                return tz;
            int sign = tz < 0 ? -1 : 1;
            double whole = Math.Floor(abs);
            double mins = Math.Round(frac * 100.0);
            return sign * (whole + mins / 60.0);
        }

        public static double DecimalToPacked(double dec)
        {
            int sign = dec < 0 ? -1 : 1;
            double abs = Math.Abs(dec);
            int whole = (int)Math.Floor(abs);
            int mins = (int)Math.Round((abs - whole) * 60.0);
            if (mins >= 60) { whole++; mins -= 60; }
            return sign * (whole + mins / 100.0);
        }

        public static AstroProviders GetProviders()
        {
            if (_cachedProviders != null) return _cachedProviders;
            lock (ProvidersLock)
            {
                if (_cachedProviders != null) return _cachedProviders;
                string appData = LocateAppDataDir();

                var udayPath = Path.Combine(appData, "Uday_Astha.csv");
                var uday = new CsvUdayAsthaProvider(udayPath);
                if (uday.GetAllOrdered() == null || uday.GetAllOrdered().Count == 0)
                {
                    System.Diagnostics.Trace.WriteLine(
                        "[CoreCalcAdapter] Uday_Astha.csv missing/empty at " + udayPath
                        + " — Mars etc. default to Uday and desktop % will drift.");
                }

                var providers = new AstroProviders
                {
                    UdayAstha = uday,
                    LalKitabDigits = new JsonLalKitabProvider(Path.Combine(appData, "lal_kitab_digits.json")),
                    PalmIndex = new FilePalmIndexProvider(Path.Combine(appData, "PalmIndex.txt")),
                    RecordNatives = new MySqlRecordNativesProvider()
                };
                _cachedProviders = providers;
                return _cachedProviders;
            }
        }

        /// <summary>
        /// Prefer ~/App_Data (IIS), then BaseDirectory/App_Data, then walk parents.
        /// Missing Uday_Astha.csv defaults all tara-graha to Uday and shifts MGL/H3/H10 by +10%.
        /// </summary>
        public static string LocateAppDataDir()
        {
            try
            {
                if (HttpContext.Current != null && HttpContext.Current.Server != null)
                {
                    string mapped = HttpContext.Current.Server.MapPath("~/App_Data");
                    if (!string.IsNullOrEmpty(mapped)
                        && File.Exists(Path.Combine(mapped, "Uday_Astha.csv")))
                        return mapped;
                }
            }
            catch { }

            string baseDir = AppDomain.CurrentDomain.BaseDirectory ?? "";
            string cand = Path.Combine(baseDir, "App_Data");
            if (File.Exists(Path.Combine(cand, "Uday_Astha.csv"))) return cand;

            // bin\ → site root App_Data
            cand = Path.Combine(baseDir, "..", "App_Data");
            try
            {
                cand = Path.GetFullPath(cand);
                if (File.Exists(Path.Combine(cand, "Uday_Astha.csv"))) return cand;
            }
            catch { }

            var dir = new DirectoryInfo(baseDir);
            while (dir != null)
            {
                cand = Path.Combine(dir.FullName, "App_Data");
                if (File.Exists(Path.Combine(cand, "Uday_Astha.csv"))) return cand;
                cand = Path.Combine(dir.FullName, "NirmalaAstrology_Web", "App_Data");
                if (File.Exists(Path.Combine(cand, "Uday_Astha.csv"))) return cand;
                dir = dir.Parent;
            }

            return Path.Combine(baseDir, "App_Data");
        }

        public static AstroContext CreateContext(
            string name,
            string gender,
            DateTime birthDate,
            int hour,
            int minute,
            string placeName,
            string country,
            double latitude,
            double longitude,
            double timeZone,
            string summerTime = "N",
            bool coordsAreDecimal = false)
        {
            double latDec = NormalizeCoordinateToDecimal(latitude, coordsAreDecimal);
            double lonDec = NormalizeCoordinateToDecimal(longitude, coordsAreDecimal);
            double tzDec = NormalizeTimeZoneToDecimal(timeZone);

            var ctx = new AstroContext { Providers = GetProviders() };
            ctx.ApplyBirthInput(new BirthInput
            {
                Name = string.IsNullOrWhiteSpace(name) ? "Native" : name.Trim(),
                Gender = string.IsNullOrWhiteSpace(gender) ? "Male" : gender.Trim(),
                BirthDate = birthDate.Date,
                BirthTimePackedOrHours = hour + (minute / 60.0),
                BirthTimeIsDecimalHours = true,
                PlaceName = string.IsNullOrWhiteSpace(placeName) ? "New Delhi" : placeName.Trim(),
                Country = string.IsNullOrWhiteSpace(country) ? "India" : country.Trim(),
                Latitude = latDec,
                Longitude = lonDec,
                TimeZone = tzDec,
                CoordinatesAreDecimal = true,
                TimeZoneIsDecimalHours = true,
                SummerTime = string.IsNullOrWhiteSpace(summerTime) ? "N" : summerTime.Trim()
            });
            return ctx;
        }

        public static AstroContext CreateContextFromSession(BirthDataSessionModel b)
        {
            if (b == null) throw new ArgumentNullException("b");
            var dt = new DateTime(
                Math.Max(1900, Math.Min(2100, b.Year > 0 ? b.Year : DateTime.Today.Year)),
                Math.Max(1, Math.Min(12, b.Month > 0 ? b.Month : DateTime.Today.Month)),
                Math.Max(1, Math.Min(28, b.Day > 0 ? b.Day : DateTime.Today.Day)));
            try { dt = new DateTime(b.Year, b.Month, b.Day); } catch { }

            return CreateContext(
                b.Name,
                b.Gender,
                dt,
                b.Hours,
                b.Minutes,
                b.Place,
                b.Country,
                b.Latitude != 0 ? b.Latitude : 28.6139,
                b.Longitude != 0 ? b.Longitude : 77.2090,
                b.Timezone != 0 ? b.Timezone : 5.5);
        }

        /// <summary>
        /// Desktop DETAILED page life/planet % from oYogasWithGrammar
        /// (iHsBalPerc / iGBPerc) — not Shadbala rupas%.
        /// </summary>
        public sealed class YogaBalPercents
        {
            /// <summary>Indices 1..12.</summary>
            public int[] HousePercent { get; set; }
            /// <summary>Indices 2..8 = Sun..Saturn.</summary>
            public int[] PlanetPercent { get; set; }
        }

        public static YogaBalPercents ComputeYogaBalPercents(KundliWorkflowRequest request)
        {
            if (request == null) throw new ArgumentNullException("request");
            var ctx = CreateContext(
                "Native",
                "Male",
                new DateTime(request.Year, request.Month, request.Day),
                request.Hour,
                request.Minute,
                "Place",
                "India",
                request.Latitude,
                request.Longitude,
                request.TimezoneOffset == 0 ? 5.5 : request.TimezoneOffset);

            // Desktop DETAILED order (oYogas %): Basic → Graha_Bala (recomputes iVM) → Astrology_Math.
            // Seed planetary longitudes from PanchangCore so yoga-bal uses the same engine as Kundli.
            AstronomyFunctions.Basic_Astronomy_Calc(ctx);
            try
            {
                var chart = new KundliCalculator().CalculateKundli(
                    request.Day, request.Month, request.Year, request.Hour, request.Minute,
                    request.Longitude, request.Latitude,
                    request.TimezoneOffset == 0 ? 5.5 : request.TimezoneOffset);
                PanchangCoreKundliMapper.ApplyToAstroContext(ctx, chart);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("[ComputeYogaBalPercents] PanchangCore seed: " + ex.Message);
            }
            try
            {
                GrahBalaModule.Graha_Bala_Calc_Printing(ctx);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("[ComputeYogaBalPercents] GrahBala: " + ex.Message);
            }
            YogasGrammarModule.Astrology_Math(ctx);

            var houses = new int[13];
            var planets = new int[9];
            for (int h = 1; h <= 12; h++) houses[h] = ctx.iHsBalPerc[h];
            for (int p = 2; p <= 8; p++) planets[p] = ctx.iGBPerc[p];
            return new YogaBalPercents { HousePercent = houses, PlanetPercent = planets };
        }

        public static PlaceModel ResolvePlaceOrDefault(int? placeId, double? lat = null, double? lon = null, string placeName = null, double? tz = null)
        {
            if (placeId.HasValue && placeId.Value > 0)
            {
                try
                {
                    var repo = new PlaceRepository();
                    var p = repo.GetPlaceById(placeId.Value);
                    if (p != null) return p;
                }
                catch { }
            }

            if (lat.HasValue && lon.HasValue)
            {
                return new PlaceModel
                {
                    PlaceID = placeId ?? 0,
                    PlaceName = string.IsNullOrWhiteSpace(placeName) ? "Custom Location" : placeName.Trim(),
                    CountryName = "India",
                    Latitude = (decimal)lat.Value,
                    Longitude = (decimal)lon.Value,
                    TimeZone = (tz ?? 5.5).ToString(CultureInfo.InvariantCulture),
                    SMTCorr = "N"
                };
            }

            return new PlaceModel
            {
                PlaceID = 0,
                PlaceName = "New Delhi",
                CountryName = "India",
                Latitude = 28.6139m,
                Longitude = 77.2090m,
                TimeZone = "5.5",
                SMTCorr = "N"
            };
        }

        public static FullDailyPanchang ComputePanchangForPlace(DateTime day, PlaceModel place)
        {
            var p = place ?? ResolvePlaceOrDefault(null);
            double latDec = NormalizeCoordinateToDecimal((double)p.Latitude);
            double lonDec = NormalizeCoordinateToDecimal((double)p.Longitude);
            double tzDec = ParseTimeZoneToDecimal(p.TimeZone, 5.5);
            string smt = string.IsNullOrWhiteSpace(p.SMTCorr) ? "N" : p.SMTCorr.Trim();

            return PanchangaModule.ComputeFullDailyPanchang(
                day.Date,
                p.PlaceName,
                p.CountryName,
                latDec,
                lonDec,
                tzDec,
                smt,
                coordinatesAreDecimal: true,
                timeZoneIsDecimal: true,
                providers: GetProviders());
        }

        private sealed class CsvUdayAsthaProvider : IUdayAsthaProvider
        {
            private readonly List<UdayAsthaRow> _rows = new List<UdayAsthaRow>();

            public CsvUdayAsthaProvider(string csvPath)
            {
                try
                {
                    if (!File.Exists(csvPath)) return;
                    int idx = 1;
                    foreach (var line in File.ReadAllLines(csvPath).Skip(1))
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;
                        var c = line.Split(',');
                        if (c.Length < 10) continue;
                        double d;
                        var row = new UdayAsthaRow { RowId = idx++ };
                        if (double.TryParse(c[0].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out d)) row.JdfMar = d;
                        row.MarUa = c[1].Trim();
                        if (double.TryParse(c[2].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out d)) row.JdfMer = d;
                        row.MerUa = c[3].Trim();
                        if (double.TryParse(c[4].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out d)) row.JdfJup = d;
                        row.JupUa = c[5].Trim();
                        if (double.TryParse(c[6].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out d)) row.JdfVen = d;
                        row.VenUa = c[7].Trim();
                        if (double.TryParse(c[8].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out d)) row.JdfSat = d;
                        row.SatUa = c[9].Trim();
                        _rows.Add(row);
                    }
                }
                catch { }
            }

            public IReadOnlyList<UdayAsthaRow> GetAllOrdered() { return _rows; }
        }

        private sealed class JsonLalKitabProvider : ILalKitabDigitsProvider
        {
            private readonly Dictionary<int, int[]> _map = new Dictionary<int, int[]>();

            public JsonLalKitabProvider(string jsonPath)
            {
                try
                {
                    if (!File.Exists(jsonPath)) return;
                    var raw = File.ReadAllText(jsonPath);
                    var dict = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, int[]>>(raw);
                    if (dict != null)
                    {
                        foreach (var kv in dict)
                        {
                            int k;
                            if (int.TryParse(kv.Key, out k) && kv.Value != null)
                            {
                                var arr = new int[13];
                                for (int i = 0; i < Math.Min(12, kv.Value.Length); i++)
                                    arr[i + 1] = kv.Value[i];
                                _map[k] = arr;
                            }
                        }
                    }
                }
                catch { }
            }

            public int[] GetHousesForAgeYear(int ageYear)
            {
                int[] arr;
                return _map.TryGetValue(ageYear, out arr) ? arr : null;
            }
        }

        private sealed class FilePalmIndexProvider : IPalmIndexProvider
        {
            private readonly string _indexPath;
            private readonly List<PalmTopicEntry> _topics = new List<PalmTopicEntry>();

            public FilePalmIndexProvider(string indexPath)
            {
                _indexPath = indexPath;
                try
                {
                    if (!File.Exists(indexPath)) return;
                    string section = "General";
                    foreach (var line in File.ReadAllLines(indexPath))
                    {
                        var trimmed = (line ?? "").Trim();
                        if (string.IsNullOrEmpty(trimmed)) continue;
                        if (trimmed.StartsWith("[") && trimmed.EndsWith("]"))
                        {
                            section = trimmed.Trim('[', ']');
                            continue;
                        }
                        var parts = trimmed.Split('|');
                        _topics.Add(new PalmTopicEntry
                        {
                            Section = section,
                            Title = parts[0].Trim(),
                            FilePath = parts.Length > 1 ? parts[1].Trim() : string.Empty,
                            Body = parts.Length > 2 ? parts[2].Trim() : string.Empty
                        });
                    }
                }
                catch { }
            }

            public IReadOnlyList<PalmTopicEntry> GetTopics() { return _topics; }

            public string ReadText(string relativeOrFullPath)
            {
                if (string.IsNullOrWhiteSpace(relativeOrFullPath)) return string.Empty;
                try
                {
                    string path = Path.IsPathRooted(relativeOrFullPath)
                        ? relativeOrFullPath
                        : Path.Combine(Path.GetDirectoryName(_indexPath) ?? "", relativeOrFullPath);
                    return File.Exists(path) ? File.ReadAllText(path) : string.Empty;
                }
                catch { return string.Empty; }
            }
        }

        private sealed class MySqlRecordNativesProvider : IRecordNativesProvider
        {
            public IReadOnlyList<NativeResearchRecord> GetAll()
            {
                var list = new List<NativeResearchRecord>();
                try
                {
                    using (var db = new DAL.DatabaseHelper())
                    {
                        var dt = db.ExecuteDataTable(@"SELECT * FROM tbl_native ORDER BY native_id DESC LIMIT 1000");
                        foreach (System.Data.DataRow r in dt.Rows)
                        {
                            var rec = new NativeResearchRecord
                            {
                                SerialNo = SafeInt(r, "serial_no", SafeInt(r, "native_id", 0)),
                                NativeName = SafeStr(r, "native_name"),
                                Gender = SafeStr(r, "gender"),
                                BirthDateText = SafeStr(r, "birth_date_text"),
                                BirthTimeText = SafeStr(r, "birth_time_text"),
                                BirthPlace = SafeStr(r, "birth_place"),
                                Country = SafeStr(r, "country_name"),
                                Address = SafeStr(r, "address_text"),
                                Remarks = SafeStr(r, "remarks"),
                                LifeSpheres = SafeStr(r, "life_spheres"),
                                TempRecord = SafeInt(r, "temp_record", 0) != 0,
                                Asc = SafeInt(r, "asc_sign", SafeInt(r, "house_lagna", 1))
                            };
                            rec.PlanetHouses[2] = SafeInt(r, "house_sun", 1);
                            rec.PlanetHouses[3] = SafeInt(r, "house_moon", 1);
                            rec.PlanetHouses[4] = SafeInt(r, "house_mars", 1);
                            rec.PlanetHouses[5] = SafeInt(r, "house_mercury", 1);
                            rec.PlanetHouses[6] = SafeInt(r, "house_jupiter", 1);
                            rec.PlanetHouses[7] = SafeInt(r, "house_venus", 1);
                            rec.PlanetHouses[8] = SafeInt(r, "house_saturn", 1);
                            rec.PlanetHouses[9] = SafeInt(r, "house_rahu", 1);
                            rec.PlanetHouses[10] = SafeInt(r, "house_ketu", 1);
                            list.Add(rec);
                        }
                    }
                }
                catch { }
                return list;
            }

            private static string SafeStr(System.Data.DataRow r, string col)
            {
                return r.Table.Columns.Contains(col) && r[col] != DBNull.Value ? Convert.ToString(r[col]) : "";
            }

            private static int SafeInt(System.Data.DataRow r, string col, int fallback)
            {
                if (!r.Table.Columns.Contains(col) || r[col] == DBNull.Value) return fallback;
                int v;
                return int.TryParse(Convert.ToString(r[col]), out v) ? v : fallback;
            }
        }
    }
}
