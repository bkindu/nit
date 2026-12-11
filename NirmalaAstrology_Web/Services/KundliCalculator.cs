using System;

namespace NirmalaAstrology_Web.Services
{
    /// <summary>
    /// Kundli facade — planetary positions from PanchangCore (JPL DE + Lahiri).
    /// Public signatures preserved for MatchMaking, workflow, Gochar, Varsh, Lal Kitab, etc.
    /// Timezone is atlas HH.MM packed (5.30 = 5h30m) or decimal hours (5.5).
    /// Sample: CalculateKundli(8, 2, 1981, 7, 47, 76.3869, 30.3398, 5.30)
    /// </summary>
    public class KundliCalculator
    {
        /// <summary>
        /// Birth kundli at local civil time. Longitude/latitude accept packed atlas or decimal degrees.
        /// </summary>
        public KundliResult CalculateKundli(
            int day, int month, int year, int hour, int minute,
            double longitude, double latitude, double timezoneOffset = 5.30)
        {
            double localHours = hour + minute / 60.0;
            return PanchangCoreKundliMapper.Calculate(day, month, year, localHours, longitude, latitude, timezoneOffset);
        }

        /// <summary>Legacy alias of <see cref="CalculateKundli"/>.</summary>
        public KundliResult Basic_Astronomy_Calc(
            int day, int month, int year, int hour, int minute,
            double longitude, double latitude, double timezoneOffset = 5.30)
        {
            return CalculateKundli(day, month, year, hour, minute, longitude, latitude, timezoneOffset);
        }

        /// <summary>Planets at an exact local clock (fractional hours).</summary>
        public KundliResult CalculateAtLocalHours(
            int day, int month, int year, double localHours,
            double longitude, double latitude, double timezoneOffset = 5.30)
        {
            return PanchangCoreKundliMapper.Calculate(day, month, year, localHours, longitude, latitude, timezoneOffset);
        }
    }
}
