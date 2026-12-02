using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Core.Calculations
{
    // =========================================================================
    // Provider Interfaces (Decouples Core.Calculations from Access / MySQL / FS)
    // =========================================================================

    public sealed class UdayAsthaRow
    {
        public int RowId { get; set; }
        public double JdfMar { get; set; }
        public string MarUa { get; set; }
        public double JdfMer { get; set; }
        public string MerUa { get; set; }
        public double JdfJup { get; set; }
        public string JupUa { get; set; }
        public double JdfVen { get; set; }
        public string VenUa { get; set; }
        public double JdfSat { get; set; }
        public string SatUa { get; set; }
    }

    public interface IUdayAsthaProvider
    {
        IReadOnlyList<UdayAsthaRow> GetAllOrdered();
    }

    public interface IMatchDetProvider
    {
        /// <summary>Returns the raw MatchDet string for 1-based row id (1..36) and 1-based field index (1..36).</summary>
        string GetCell(int rowId, int fieldIndex);
    }

    public interface ILalKitabDigitsProvider
    {
        /// <summary>Returns 12 1-based house mappings (length 13, indices 1..12) for 1-based age year (1..110), or null if not found.</summary>
        int[] GetHousesForAgeYear(int ageYear);
    }

    public sealed class VivahMuhurtaDateRow
    {
        public int Id { get; set; }
        public IReadOnlyList<DateTime?> Dates { get; set; }
    }

    public sealed class VivahLagnaSlot
    {
        public int LagnaNo { get; set; }
        public string Remark { get; set; }
    }

    public sealed class VivahMuhurtaPujaRow
    {
        public DateTime MuhurtaDate { get; set; }
        public IReadOnlyList<VivahLagnaSlot> Slots { get; set; }
    }

    public interface IVivahMuhurtaProvider
    {
        VivahMuhurtaDateRow GetMuhurtaDatesById(int id);
        VivahMuhurtaPujaRow GetPujaByDate(DateTime dt);
    }

    public interface IYearlyMuhuratDataProvider
    {
        string GetChandraMasa(DateTime dt);
        string GetManualDoshas(DateTime dt);
        string GetSpecialMuhurta(DateTime dt, string optionName);
    }

    public sealed class RasPrvesEntry
    {
        public int PlanetIndex { get; set; } // 2..9
        public string PlanetCode { get; set; }
        public int SignNo { get; set; } // 1..12
        public DateTime Date { get; set; }
        public string DateText { get; set; }
    }

    public interface IRasPrvesProvider
    {
        /// <summary>Returns transit/sign ingress entries between birth and end date, or all for planet/sign.</summary>
        IReadOnlyList<RasPrvesEntry> GetIngresses(int? planetIndex = null, DateTime? from = null, DateTime? to = null);
    }

    public interface IPhalitDataProvider
    {
        string GetSignReading(int signNo, string lang = "E");
        string GetBrgReading(int brgId, string lang = "E");
        string GetHouseReading(int houseNo, string lang = "E");
        string GetPlanetInHouseReading(int planetIndex, int houseNo, string lang = "E");
        string GetLordInHouseReading(int houseNo, int placedHouseNo, string lang = "E");
        string GetDashaReading(string planetKey, string lang = "E");
        string GetNumerologyReading(string category, int number, string lang = "E");
        string GetUpayReading(string key, string lang = "E");
        string GetMiscReading(string key, string lang = "E");
        string GetNak27Reading(int nakNo, string lang = "E");
        string GetPlanetInSignReading(int planetIndex, int signNo, string lang = "E");
        string GetYogaReading(string yogaKey, string lang = "E");
        string GetGocharPhalReading(int planetIndex, int houseFromMoon, string lang = "E");
        string GetGocharMoonReading(int houseFromMoon, string lang = "E");
        string GetSadeSatiReading(string phaseKey, string lang = "E");

        // Batch B extended lookups (VarshPhal, LalKitab, Palmistry, Text_Phalit)
        string GetVarshGocharReading(int planetIndex, int houseNo, string lang = "E");
        string GetLalKitabReading(string pltHsKeyOrId, string lang = "E");
        string GetPalmReading(string palmId, string lang = "E");
        string GetBrgReadingByName(string brgName, string lang = "E", bool granthSoftWeb = false);
        string GetSignReadingByCol(int signNo, string columnOrMode, string lang = "E");
        string GetHouseReadingByType(string houseTypeKey, string lang = "E");
        string GetPlanetInHouseReadingByKey(string pltHsKey, string mode = "Birth", string lang = "E");
        string GetLordInHouseReadingByKey(string lrdInHsKey, string lang = "E", bool granthSoftWeb = false);
        string GetDashaReadingByIdOrKey(int? id, string dasaLordKey, string lang = "E");
        string GetNumerologyReadingByCol(int num, string column);
        string GetNak27ByNameOrId(int? id, string nakName, string column);
        (string YogaName, string Reading) GetYogaById(int id, string lang = "H");
        string GetPastBirthFileText(int nakNo, int pada);
    }

    public sealed class NativeResearchRecord
    {
        public int SerialNo { get; set; }
        public string NativeName { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string BirthDateText { get; set; } = string.Empty;
        public string BirthTimeText { get; set; } = string.Empty;
        public string BirthPlace { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Remarks { get; set; } = string.Empty;
        public string LifeSpheres { get; set; } = string.Empty;
        public bool TempRecord { get; set; }
        public int Asc { get; set; }
        public int[] PlanetHouses { get; } = new int[11]; // 2..10
        public int[] VM { get; } = new int[9]; // 4..8
        public int[] UA { get; } = new int[9]; // 4..8
    }

    public interface IRecordNativesProvider
    {
        IReadOnlyList<NativeResearchRecord> GetAll();
    }

    public sealed class PalmTopicEntry
    {
        public string Section { get; set; }
        public string Title { get; set; }
        public string FilePath { get; set; }
        public string Body { get; set; }
    }

    public interface IPalmIndexProvider
    {
        IReadOnlyList<PalmTopicEntry> GetTopics();
        string ReadText(string relativeOrFullPath);
    }

    public sealed class AstroProviders
    {
        public IUdayAsthaProvider UdayAstha { get; set; }
        public IMatchDetProvider MatchDet { get; set; }
        public ILalKitabDigitsProvider LalKitabDigits { get; set; }
        public IVivahMuhurtaProvider VivahMuhurta { get; set; }
        public IYearlyMuhuratDataProvider YearlyMuhurat { get; set; }
        public IRasPrvesProvider RasPrves { get; set; }
        public IPhalitDataProvider Phalit { get; set; }
        public IPalmIndexProvider PalmIndex { get; set; }
        public IRecordNativesProvider RecordNatives { get; set; }
    }

    // =========================================================================
    // Thread-Safe Per-Calculation Context (Replaces VB6 zVariables globals)
    // =========================================================================

    public sealed class AstroContext
    {
        public AstroContext() { }

        public AstroContext(AstroProviders providers)
        {
            Providers = providers ?? new AstroProviders();
        }

        public const double dRCN = 57.2957795;
        public const double dCorr = 0.00000001;
        public const double dCorr1 = 0.00000000000001;

        public AstroProviders Providers { get; set; } = new AstroProviders();
        public Func<DateTime> NowProvider { get; set; } = () => DateTime.Now;
        public Func<DateTime> TodayProvider { get; set; } = () => DateTime.Today;

        public DateTime Now => NowProvider();
        public DateTime Today => TodayProvider();

        // Module internal state preserved per context
        internal double dNutationObliquity;
        internal int iSign;

        // Public / shared state matching zVariables.vb
        public string sSqlQuery { get; set; } = string.Empty;
        public string sSqlQuery1 { get; set; } = string.Empty;
        public string sCol { get; set; } = string.Empty;
        public string sRow { get; set; } = string.Empty;

        public bool bCalcSunMonOnly { get; set; }
        public bool bNow { get; set; }
        public bool PrashanKundli { get; set; }

        public double dX { get; set; }
        public double dY { get; set; }
        public double[] dData { get; } = new double[31];
        public double[] dAry { get; } = new double[21];

        public int[] iAry { get; } = new int[21];
        public int iLen { get; set; }
        public int iTb { get; set; }
        public int iX { get; set; }
        public int iY { get; set; }
        public int iZ { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public int Z { get; set; }

        public string Txt { get; set; } = string.Empty;
        public string Txt1 { get; set; } = string.Empty;
        public string Txt2 { get; set; } = string.Empty;
        public string Txt3 { get; set; } = string.Empty;
        public string sTxt { get; set; } = string.Empty;
        public string sTxt1 { get; set; } = string.Empty;
        public string sTxt2 { get; set; } = string.Empty;
        public string sX { get; set; } = string.Empty;
        public string sY { get; set; } = string.Empty;
        public string sZ { get; set; } = string.Empty;

        private readonly StringBuilder _tx = new StringBuilder(16384);
        public string Tx
        {
            get => _tx.ToString();
            set
            {
                _tx.Clear();
                if (!string.IsNullOrEmpty(value))
                    _tx.Append(value);
            }
        }

        public string sResult { get; set; } = string.Empty;
        public string[] sData { get; set; }
        public string[] sAry { get; } = new string[21];
        public string sCompanyName { get; set; } = string.Empty;

        public string sFault { get; set; } = string.Empty;
        public string sFilePath { get; set; } = string.Empty;
        public string sFileName { get; set; } = string.Empty;
        public string sDirectory { get; set; } = string.Empty;
        public string sChoice { get; set; } = string.Empty;
        public string sDisplayMode { get; set; } = "SCREEN";

        public string sFontName { get; set; } = "Courier New";
        public int ibkNewPage { get; set; }
        public int iLM { get; set; } = 10;
        public int iDescM { get; set; } = 12;
        public int iLnl { get; set; } = 80;
        public int iSp { get; set; } = 10;
        public int iSp1 { get; set; }
        public int iSp2 { get; set; }
        public int iSp3 { get; set; }
        public int iSp4 { get; set; }

        public DateTime dtDate { get; set; }
        public DateTime dtBirth { get; set; }
        public double dBirthTime { get; set; }
        public double dTimeZone { get; set; }
        public double dLong { get; set; }
        public double dLatt { get; set; }
        public double dSummerTime { get; set; }
        public string sNativeName { get; set; } = string.Empty;
        public string sGender { get; set; } = string.Empty;
        public string sNickName { get; set; } = string.Empty;
        public string sFatherName { get; set; } = string.Empty;
        public string sBirthDt { get; set; } = string.Empty;
        public string sPresentDate { get; set; } = string.Empty;
        public string sBirthTime { get; set; } = string.Empty;
        public string sBirthPlace { get; set; } = string.Empty;
        public string sCountry { get; set; } = string.Empty;
        public string sSummerTime { get; set; } = string.Empty;
        public string sWarTimeCorr { get; set; } = string.Empty;

        public int iRasiNum_M { get; set; }
        public int iRasiNum_F { get; set; }
        public string sNativeName_M { get; set; } = string.Empty;
        public string sNativeName_F { get; set; } = string.Empty;
        public string sBirthTime24Hr { get; set; } = string.Empty;
        public string sRef { get; set; } = string.Empty;
        public string sEngDayOfWeek { get; set; } = string.Empty;

        public double dJD { get; set; }
        public double dJDF { get; set; }
        public double dJDsr { get; set; }
        public double dSiderealTime { get; set; }
        public double dDinmaan { get; set; }
        public double dBirthIstKalGp { get; set; }
        public double[] dPlt { get; } = new double[13];
        public double[] dPltS { get; } = new double[13];
        public double dAyanamsa { get; set; }
        public double dRahuTrue { get; set; }
        public double[] dGati { get; } = new double[11];
        public double[] dMeanPlanet { get; } = new double[10];
        public double[] dShighroch { get; } = new double[9];
        public int[] iVM { get; } = new int[12];
        public int[] iUA { get; } = new int[11];
        public int Pages_Reqd { get; set; }
        public string[] sPltNam { get; } = new string[13];
        public string[] sPltNamFulHin { get; } = new string[13];
        public string[] sVakMar { get; } = new string[12];
        public string[] sUdayAsta { get; } = new string[12];
        public string sSunRiseTime { get; set; } = string.Empty;
        public string sSunSetTime { get; set; } = string.Empty;
        public double dSunRiseTime { get; set; }
        public double dSunSetTime { get; set; }
        public double dJDFsr { get; set; }
        public double dJDFss { get; set; }

        public int[] iRasi { get; } = new int[11];
        public int[] iRsi { get; } = new int[11];
        public int iSodasV { get; set; }
        public int[,] iSodsVrg { get; } = new int[17, 11];
        public double[] dBhavSpasta { get; } = new double[28];
        public double[] dDCL { get; } = new double[11];
        public double[] dLTP { get; } = new double[11];
        public int[] iHsBalPerc { get; } = new int[13];
        public int[] iGBPerc { get; } = new int[9];
        public int[] iHsOfPlt { get; } = new int[11];
        public double[] dShadbalaVirupas { get; } = new double[9];
        public double[] dShadbalaRupa { get; } = new double[9];
        public double[] dShadbalaPercent { get; } = new double[9];
        public double[] dIshtaBala { get; } = new double[9];
        public double[] dKashtaBala { get; } = new double[9];
        public double[] dBhavaBalaTotal { get; } = new double[13];
        public int[] HL { get; } = new int[13];
        public string[,] sPanchMatri { get; } = new string[9, 9];
        public string[] sSodsVrgNam { get; } = new string[17];

        public int iBirthNakNum { get; set; }
        public int iBirthNakCharan { get; set; }
        public int iVaarAnkHindu { get; set; }
        public int iBirthTitNum { get; set; }
        public string sRashiNameFrom { get; set; } = string.Empty;
        public string sNameLetter { get; set; } = string.Empty;
        public string sBirthNakNam { get; set; } = string.Empty;
        public string sPayaNam { get; set; } = string.Empty;
        public string sAyanNam { get; set; } = string.Empty;
        public string sGolaName { get; set; } = string.Empty;
        public string sRituName { get; set; } = string.Empty;
        public string sPakshName { get; set; } = string.Empty;
        public string sVaarHindu { get; set; } = string.Empty;
        public string sYoni { get; set; } = string.Empty;
        public string sGana { get; set; } = string.Empty;
        public string sNadi { get; set; } = string.Empty;
        public string sYunja { get; set; } = string.Empty;
        public string sVrn { get; set; } = string.Empty;
        public string sVsy { get; set; } = string.Empty;
        public string sHnsk { get; set; } = string.Empty;
        public string sVrgNam { get; set; } = string.Empty;
        public string sBirthYogNam { get; set; } = string.Empty;
        public string sBirthTitNam { get; set; } = string.Empty;
        public string sBirthKrnNam { get; set; } = string.Empty;
        public string sSaurMonthName { get; set; } = string.Empty;
        public int iBirthYogNum { get; set; }

        public string sRashiName { get; set; } = string.Empty;
        public string sSunSignName { get; set; } = string.Empty;
        public string[] sUchhadi_Avstha { get; } = new string[11];
        public string[,] sDashaString { get; } = new string[10, 10];
        public int iPrabhavadiSamvatsarNum { get; set; }
        public string sPrabhavadiSamvatsarNam { get; set; } = string.Empty;
        public string sBrg { get; set; } = string.Empty;
        public string[] sYog_Forms { get; } = new string[1000];

        public double dBhavLgn { get; set; }
        public double dHoraLgn { get; set; }
        public double dGhatiLgn { get; set; }
        public double dVrndLgn { get; set; }
        public double dPranPadIshat { get; set; }
        public double dPranPadLgn { get; set; }
        public int iKundaliTabSetting { get; set; }

        public int Lag { get; set; }
        public int Sun { get; set; }
        public int Mon { get; set; }
        public int Mar { get; set; }
        public int Mer { get; set; }
        public int Jup { get; set; }
        public int Ven { get; set; }
        public int Sat { get; set; }
        public int Rah { get; set; }
        public int Ket { get; set; }

        public int Lag1 { get; set; }
        public int Sun1 { get; set; }
        public int Mon1 { get; set; }
        public int Mar1 { get; set; }
        public int Mer1 { get; set; }
        public int Jup1 { get; set; }
        public int Ven1 { get; set; }
        public int Sat1 { get; set; }
        public int Rah1 { get; set; }
        public int Ket1 { get; set; }

        public double dNakshatarDecimal { get; set; }
        public int[] NakNumber { get; } = new int[11];
        public int[] NakCharan { get; } = new int[11];
        public string sAge { get; set; } = string.Empty;

        public string sLastPanel { get; set; } = string.Empty;
        public string sSectionFault { get; set; } = string.Empty;

        // Extra state captured for Panchanga/UI projection
        public PanchangSnapshot LastSunrisePanchang { get; set; }
        public HoroscopeBoardData LastHoroscopeBoard { get; set; }

        public void tt(string txt)
        {
            _tx.Append('\r');
            if (txt != null) _tx.Append(txt);
        }

        public void AppendRaw(string txt)
        {
            if (txt != null) _tx.Append(txt);
        }

        public void InitializePlaceFromLine(string placeLine)
        {
            if (string.IsNullOrWhiteSpace(placeLine)) return;
            if (placeLine.IndexOf(',') >= 0)
            {
                GenAndPrintFunctions.String_Builder(this, placeLine, ",");
                if (sData != null)
                {
                    if (sData.Length > 1) sBirthPlace = sData[1] ?? string.Empty;
                    if (sData.Length > 2) sCountry = sData[2] ?? string.Empty;
                    if (sData.Length > 3) dLatt = AstronomyFunctions.FNDG(this, VbCompat.VbVal(sData[3]));
                    if (sData.Length > 4) dLong = AstronomyFunctions.FNDG(this, VbCompat.VbVal(sData[4]));
                    if (sData.Length > 5) dTimeZone = AstronomyFunctions.FNDG(this, VbCompat.VbVal(sData[5]));
                    if (sData.Length > 6) sSummerTime = sData[6] ?? string.Empty;
                }
                return;
            }

            // Fallback for desktop fixed-width place rows: "<PLACE>   <COUNTRY>   <LAT>   <LON>   <TZ> <DST>"
            string[] tokens = placeLine.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length >= 6)
            {
                int n = tokens.Length;
                sSummerTime = tokens[n - 1];
                dTimeZone = AstronomyFunctions.FNDG(this, VbCompat.VbVal(tokens[n - 2]));
                dLong = AstronomyFunctions.FNDG(this, VbCompat.VbVal(tokens[n - 3]));
                dLatt = AstronomyFunctions.FNDG(this, VbCompat.VbVal(tokens[n - 4]));
                sCountry = tokens[n - 5];
                sBirthPlace = string.Join(" ", tokens, 0, n - 5);
            }
        }

        public void ApplyBirthInput(BirthInput input)
        {
            if (input == null) throw new ArgumentNullException(nameof(input));
            sNativeName = input.Name ?? string.Empty;
            sNickName = input.NickName ?? string.Empty;
            sGender = string.IsNullOrWhiteSpace(input.Gender) ? "Male" : input.Gender.Trim();
            sFatherName = input.FatherName ?? string.Empty;
            dtBirth = input.BirthDate.Date;
            sBirthDt = dtBirth.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);

            dLatt = input.CoordinatesAreDecimal ? input.Latitude : AstronomyFunctions.FNDG(this, input.Latitude);
            dLong = input.CoordinatesAreDecimal ? input.Longitude : AstronomyFunctions.FNDG(this, input.Longitude);
            dTimeZone = input.TimeZoneIsDecimalHours ? input.TimeZone : AstronomyFunctions.FNDG(this, input.TimeZone);
            dBirthTime = input.BirthTimeIsDecimalHours ? input.BirthTimePackedOrHours : AstronomyFunctions.FNDG(this, input.BirthTimePackedOrHours);

            double packed24 = AstronomyFunctions.FNDM(this, dBirthTime);
            int hh24 = (int)Math.Truncate(packed24);
            int mm24 = (int)Math.Round((packed24 - hh24) * 100.0, MidpointRounding.AwayFromZero);
            if (mm24 >= 60) { hh24 += mm24 / 60; mm24 %= 60; }
            if (string.IsNullOrWhiteSpace(input.BirthTime24Hr))
                sBirthTime24Hr = string.Format(CultureInfo.InvariantCulture, "{0:00}.{1:00}", hh24, mm24);
            else
                sBirthTime24Hr = input.BirthTime24Hr.Trim();

            if (string.IsNullOrWhiteSpace(input.BirthTimeDisplay))
            {
                string ampm = hh24 >= 12 ? "PM" : "AM";
                int hh12 = hh24 % 12;
                if (hh12 == 0) hh12 = 12;
                sBirthTime = string.Format(CultureInfo.InvariantCulture, "{0:00}.{1:00} {2}", hh12, mm24, ampm);
            }
            else
            {
                sBirthTime = input.BirthTimeDisplay.Trim();
            }

            sBirthPlace = input.PlaceName ?? string.Empty;
            sCountry = input.Country ?? string.Empty;
            sSummerTime = string.IsNullOrWhiteSpace(input.SummerTime) ? "N" : input.SummerTime.Trim();
            sWarTimeCorr = input.WarTimeCorr ?? string.Empty;
            sCompanyName = input.CompanyName ?? string.Empty;
            sRef = input.Reference ?? string.Empty;
            PrashanKundli = input.PrashanKundli;
        }

        public static string NormalizeChoice(string choice)
        {
            if (string.IsNullOrWhiteSpace(choice)) return "DETAILED";
            var c = choice.Trim().ToUpperInvariant();
            if (c == "KUNDLI") return "KUNDALI";
            if (c == "VARSHPHAL") return "VARSH";
            return c;
        }
    }

    // =========================================================================
    // Clean Application / Web DTOs
    // =========================================================================

    public sealed class BirthInput
    {
        public string Name { get; set; } = "NATIVE";
        public string NickName { get; set; } = string.Empty;
        public string Gender { get; set; } = "Male";
        public string FatherName { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        /// <summary>Packed VB6 HH.MM (e.g. 7.47 for 07:47 AM, 21.05 for 21:05) unless BirthTimeIsDecimalHours is true.</summary>
        public double BirthTimePackedOrHours { get; set; }
        public bool BirthTimeIsDecimalHours { get; set; }
        public string BirthTimeDisplay { get; set; } = string.Empty;
        public string BirthTime24Hr { get; set; } = string.Empty;
        public string PlaceName { get; set; } = "PATIALA";
        public string Country { get; set; } = "INDIA";
        /// <summary>Packed DD.MM by default (e.g. 30.19, 76.25), unless CoordinatesAreDecimal is true.</summary>
        public double Latitude { get; set; } = 30.19;
        public double Longitude { get; set; } = 76.25;
        public bool CoordinatesAreDecimal { get; set; }
        /// <summary>Packed HH.MM by default (e.g. 5.3 for +5h30m IST), unless TimeZoneIsDecimalHours is true.</summary>
        public double TimeZone { get; set; } = 5.3;
        public bool TimeZoneIsDecimalHours { get; set; }
        public string SummerTime { get; set; } = "N";
        public string WarTimeCorr { get; set; } = string.Empty;
        public string CompanyName { get; set; } = "NIRMALA ASTROLOGY, 58-A/3, SIDHU COL, BHADSON RD, PTA, Ph:2361787, 9855110123";
        public string Reference { get; set; } = string.Empty;
        public bool PrashanKundli { get; set; }
    }

    public sealed class BoardPair
    {
        public string Label { get; set; }
        public string Value { get; set; }
    }

    public sealed class HoroscopeBoardData
    {
        public string Title { get; set; } = "Kundli";
        public string Kind { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public List<string[]> Graha { get; } = new List<string[]>();
        public List<string> HouseSigns { get; } = new List<string>();
        public List<string> HouseLabels { get; } = new List<string>();
        public List<string[]> Life { get; } = new List<string[]>();
        public List<string[]> Strength { get; } = new List<string[]>();
        public List<BoardPair> Birth { get; } = new List<BoardPair>();
        public List<BoardPair> Calendar { get; } = new List<BoardPair>();
        public List<BoardPair> Sunrise { get; } = new List<BoardPair>();
        public List<BoardPair> Current { get; } = new List<BoardPair>();
        public List<BoardPair> Hora { get; } = new List<BoardPair>();
        public List<BoardPair> Ghat { get; } = new List<BoardPair>();
        public List<BoardPair> Mapping { get; } = new List<BoardPair>();
        public List<BoardPair> Misc { get; } = new List<BoardPair>();
        public string Footer { get; set; } = string.Empty;
    }

    public sealed class PanchangPart
    {
        public string Name { get; set; }
        public string Effect { get; set; }
        public string Clock { get; set; }
    }

    public sealed class PanchangSnapshot
    {
        public DateTime Date { get; set; }
        public string PlaceLine { get; set; }
        public string PlaceKey { get; set; }
        public string Error { get; set; }
        public int Vaar { get; set; }
        public string Tithi { get; set; }
        public string Nakshatra { get; set; }
        public string Yoga { get; set; }
        public string Karan { get; set; }
        public string Paksha { get; set; }
        public string Rashi { get; set; }
        public string SaurMaas { get; set; }
        public string Gola { get; set; }
        public string Ayan { get; set; }
        public string Ritu { get; set; }
        public string Samvat { get; set; }
        public string Saka { get; set; }
        public double SunriseValue { get; set; }
        public double SunsetValue { get; set; }
        public string Sunrise { get; set; }
        public string Sunset { get; set; }
        public string TithiEnd { get; set; }
        public string KaranEnd { get; set; }
        public string YogaEnd { get; set; }
        public string NakshatraEnd { get; set; }
        public string Dinman { get; set; }
        public string Ishatkal { get; set; }
        public string Abhijit { get; set; }
        public string RahuKaal { get; set; }
        public List<PanchangPart> Parts { get; } = new List<PanchangPart>();
    }

    public sealed class PanchangWindow
    {
        public string Name { get; set; } = string.Empty;
        public string NameHi { get; set; } = string.Empty;
        public string Extra { get; set; } = string.Empty;
        public string StartText { get; set; } = string.Empty;
        public string EndText { get; set; } = string.Empty;
        public double StartHour { get; set; }
        public double EndHour { get; set; }
        public bool IsAuspicious { get; set; }
    }

    public sealed class ChoghadiyaSlot
    {
        public int Index { get; set; }
        public bool IsDay { get; set; }
        public string Name { get; set; } = string.Empty;
        public string NameHi { get; set; } = string.Empty;
        public string Effect { get; set; } = string.Empty;
        public string Quality { get; set; } = string.Empty; // Good, Neutral, Inauspicious
        public string StartText { get; set; } = string.Empty;
        public string EndText { get; set; } = string.Empty;
        public double StartHour { get; set; }
        public double EndHour { get; set; }
    }

    public sealed class FullDailyPanchang
    {
        public DateTime Date { get; set; }
        public string DateText { get; set; } = string.Empty;
        public string PlaceName { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public double LatitudeDecimal { get; set; }
        public double LongitudeDecimal { get; set; }
        public double TimeZoneDecimal { get; set; }

        public int VaarNumber { get; set; }
        public string VaarName { get; set; } = string.Empty;
        public string VaarNameHi { get; set; } = string.Empty;
        public string VaarLord { get; set; } = string.Empty;
        public string VaarLordHi { get; set; } = string.Empty;

        public string Paksha { get; set; } = string.Empty;
        public string PakshaHi { get; set; } = string.Empty;
        public int TithiNumber { get; set; }
        public PanchangWindow Tithi { get; set; } = new PanchangWindow();
        public PanchangWindow NextTithi { get; set; }

        public int NakshatraNumber { get; set; }
        public int NakshatraPada { get; set; }
        public string NakshatraLord { get; set; } = string.Empty;
        public PanchangWindow Nakshatra { get; set; } = new PanchangWindow();
        public PanchangWindow NextNakshatra { get; set; }

        public int YogaNumber { get; set; }
        public PanchangWindow Yoga { get; set; } = new PanchangWindow();
        public PanchangWindow NextYoga { get; set; }

        public List<PanchangWindow> Karanas { get; } = new List<PanchangWindow>();

        public string Sunrise { get; set; } = string.Empty;
        public string Sunset { get; set; } = string.Empty;
        public double SunriseHour { get; set; }
        public double SunsetHour { get; set; }
        public string Moonrise { get; set; } = string.Empty;
        public string Moonset { get; set; } = string.Empty;
        public double? MoonriseHour { get; set; }
        public double? MoonsetHour { get; set; }

        public PanchangWindow RahuKaal { get; set; } = new PanchangWindow();
        public PanchangWindow GulikaKaal { get; set; } = new PanchangWindow();
        public PanchangWindow Yamaganda { get; set; } = new PanchangWindow();
        public PanchangWindow AbhijitMuhurta { get; set; } = new PanchangWindow();

        public List<ChoghadiyaSlot> DayChoghadiya { get; } = new List<ChoghadiyaSlot>();
        public List<ChoghadiyaSlot> NightChoghadiya { get; } = new List<ChoghadiyaSlot>();

        public string AmantaMaas { get; set; } = string.Empty;
        public string PurnimantaMaas { get; set; } = string.Empty;
        public string SaurMaas { get; set; } = string.Empty;
        public string VikramSamvat { get; set; } = string.Empty;
        public string ShakaSamvat { get; set; } = string.Empty;
        public string MoonSign { get; set; } = string.Empty;
        public string MoonSignHi { get; set; } = string.Empty;
        public string SunSign { get; set; } = string.Empty;
        public string SunSignHi { get; set; } = string.Empty;
        public string Ayan { get; set; } = string.Empty;
        public string Gola { get; set; } = string.Empty;
        public string Ritu { get; set; } = string.Empty;
        public string Dinman { get; set; } = string.Empty;
        public string Ishatkal { get; set; } = string.Empty;
    }
}
