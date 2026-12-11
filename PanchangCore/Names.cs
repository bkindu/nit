namespace PanchangCore
{
    /// <summary>Edit these arrays if your page uses different spellings.</summary>
    public static class Names
    {
        public static readonly string[] Tithi =
        {
            "Pratipada","Dwitiya","Tritiya","Chaturthi","Panchami","Shashthi","Saptami","Ashtami","Navami","Dashami",
            "Ekadashi","Dwadashi","Trayodashi","Chaturdashi","Purnima"
        };

        public static string TithiName(int n) // 1..30
        {
            if (n == 30) return "Amavasya";
            if (n == 15) return "Purnima";
            return Tithi[(n - 1) % 15];
        }

        public static readonly string[] Nakshatra =
        {
            "Ashwini","Bharani","Krittika","Rohini","Mrigashira","Ardra","Punarvasu","Pushya","Ashlesha",
            "Magha","P.Phalguni","U.Phalguni","Hasta","Chitra","Swati","Vishakha","Anuradha","Jyeshtha",
            "Mula","P.Ashadha","U.Ashadha","Shravana","Dhanishta","Shatabhisha","P.Bhadrapada","U.Bhadrapada","Revati"
        };

        public static readonly string[] NakshatraLord =
        {
            "Ketu","Venus","Sun","Moon","Mars","Rahu","Jupiter","Saturn","Mercury",
            "Ketu","Venus","Sun","Moon","Mars","Rahu","Jupiter","Saturn","Mercury",
            "Ketu","Venus","Sun","Moon","Mars","Rahu","Jupiter","Saturn","Mercury"
        };

        public static readonly string[] Yoga =
        {
            "Vishkambha","Priti","Ayushman","Saubhagya","Shobhana","Atiganda","Sukarma","Dhriti","Shula","Ganda",
            "Vriddhi","Dhruva","Vyaghata","Harshana","Vajra","Siddhi","Vyatipata","Variyana","Parigha","Shiva",
            "Siddha","Sadhya","Shubha","Shukla","Brahma","Indra","Vaidhriti"
        };

        public static string KaranaName(int k) // 1..60
        {
            if (k == 1) return "Kimstughna";
            if (k == 58) return "Shakuni";
            if (k == 59) return "Chatushpada";
            if (k == 60) return "Naga";
            string[] rep = { "Bava", "Balava", "Kaulava", "Taitila", "Gara", "Vanija", "Vishti" };
            return rep[(k - 2) % 7];
        }

        public static readonly string[] Rashi =
        {
            "Aries (Mesha)","Taurus (Vrishabha)","Gemini (Mithuna)","Cancer (Karka)","Leo (Simha)","Virgo (Kanya)",
            "Libra (Tula)","Scorpio (Vrishchika)","Sagittarius (Dhanu)","Capricorn (Makara)","Aquarius (Kumbha)","Pisces (Meena)"
        };

        // Index = sidereal sign the Sun is in at the END (next new moon) of the Amanta month.
        public static readonly string[] LunarMonth =
        {
            "Chaitra","Vaishakha","Jyeshtha","Ashadha","Shravana","Bhadrapada",
            "Ashwin","Kartika","Margashirsha","Pausha","Magha","Phalguna"
        };

        public static readonly string[] Sankranti =
        {
            "Mesha","Vrishabha","Mithuna","Karka","Simha","Kanya","Tula","Vrishchika","Dhanu","Makara","Kumbha","Meena"
        };

        // Choghadiya cycle order used by the existing page.
        public static readonly string[] Choghadiya = { "Udvega", "Chara", "Labha", "Amrita", "Kaal", "Shubha", "Roga" };
        public static readonly string[] ChoghadiyaNature = { "Inauspicious", "Neutral", "Good", "Good", "Inauspicious", "Good", "Inauspicious" };
    }
}
