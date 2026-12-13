using System;

namespace NirmalaAstrology_Web.Services
{
    /// <summary>
    /// Compatibility shim. Kundli astronomy now comes from <see cref="EphemerisService"/> (VedicEphem).
    /// Callers that still reference this type keep compiling; Calculate delegates to EphemerisService.
    /// </summary>
    public static class PanchangCoreKundliMapper
    {
        public static KundliResult Calculate(
            int day, int month, int year,
            double localHours,
            double longitude, double latitude,
            double timezoneOffset)
        {
            return EphemerisService.CalculateAtLocalHours(day, month, year, localHours, longitude, latitude, timezoneOffset);
        }

        /// <summary>Copy longitudes into Core.Calculations AstroContext (Portal / yoga-bal path).</summary>
        public static void ApplyToAstroContext(Core.Calculations.AstroContext ctx, KundliResult r)
        {
            EphemerisService.ApplyToAstroContext(ctx, r);
        }
    }
}
