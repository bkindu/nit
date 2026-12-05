using System;

namespace NirmalaAstrology_Web.Helpers
{
    /// <summary>VB6 oYogasWithGrammar.Percent2Word — display labels only.</summary>
    public static class DesktopPercentHelper
    {
        public static string Percent2Word(double percent)
        {
            // VB6 Select Case order: >=50 "Good" wins before unreachable >=75 "V.Good".
            if (percent < 33) return "Not Good";
            if (percent < 50) return "Average";
            return "Good";
        }

        public static string BarCssClass(double percent)
        {
            if (percent < 33) return "pct-bad";
            if (percent < 50) return "pct-avg";
            return "pct-good";
        }

        public static readonly string[] LifeAreaLabels =
        {
            "1. Self, Health, Body, Nature, Personality…",
            "2. Money, Family (KUTUMB), Speech (VANI), Food (KHAN-PAN)",
            "3. Brother-sister, Courage, Communication, Throat/Lungs/Ear…",
            "4. Home, Property, Mother, Comfort, Vehicle, Education, Heart/Chest",
            "5. Children, Intelligence, hobby/Creativity, Love, Stomach",
            "6. Enemy, Debt, Disease, NANAKE, NAUKAR, GULAMI, Court-case",
            "7. Married life, Partners, Kidney…",
            "8. Legacy, Pension, Insurance, KLANK/KHOON-KHARABA/MRITYU-TULYA KASHT",
            "9. Luck, Beliefs/Religion/GURU-KRIPA, VIDESH-YATRA…",
            "10. Career, Father, Social-Status, Fame…",
            "11. Gains (LABH), Friends, Desires/Ambitions…",
            "12. Expenditure, Losses, DADAKE, GUPT-SHATRU/CHINTA, Jail, Eye…"
        };

        public static string LifeLabel(int house)
        {
            if (house < 1 || house > 12) return "House " + house;
            return LifeAreaLabels[house - 1];
        }

        /// <summary>Short house titles for compact cards (full text remains in LifeLabel / tooltip).</summary>
        public static string LifeShortTitle(int house)
        {
            switch (house)
            {
                case 1: return "Self / Health";
                case 2: return "Money / Family";
                case 3: return "Siblings / Courage";
                case 4: return "Home / Mother";
                case 5: return "Children / Creativity";
                case 6: return "Enemy / Debt";
                case 7: return "Marriage / Partner";
                case 8: return "Legacy / Longevity";
                case 9: return "Luck / Dharma";
                case 10: return "Career / Status";
                case 11: return "Gains / Friends";
                case 12: return "Losses / Expense";
                default: return "House " + house;
            }
        }
    }
}
