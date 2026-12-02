using System;
using System.Collections.Generic;
using System.Linq;

namespace Core.Calculations
{
    public sealed class VastuRoomInput
    {
        public string RoomType { get; set; } = string.Empty; // Entrance, Kitchen, MasterBedroom, Pooja, Living, Study, Toilet, WaterTank, Staircase
        public string Direction { get; set; } = string.Empty; // N, NE, E, SE, S, SW, W, NW, Center
    }

    public sealed class VastuRoomEvaluation
    {
        public string RoomType { get; set; } = string.Empty;
        public string RoomLabel { get; set; } = string.Empty;
        public string Direction { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty; // Excellent, Good, Average, Defect
        public int Score { get; set; } // 0..100
        public string IdealDirections { get; set; } = string.Empty;
        public string BriefAdvice { get; set; } = string.Empty;
        public string DetailedRemedy { get; set; } = string.Empty; // Premium field
    }

    public sealed class VastuReport
    {
        public string PlotFacing { get; set; } = string.Empty;
        public string PlotShape { get; set; } = string.Empty;
        public int OverallScore { get; set; }
        public string Verdict { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public List<VastuRoomEvaluation> Evaluations { get; } = new List<VastuRoomEvaluation>();
    }

    /// <summary>
    /// Classical Vedic Vastu Shastra room-direction checker and compass guidance engine.
    /// </summary>
    public static class VastuEngine
    {
        private sealed class Rule
        {
            public string Label;
            public string[] Ideal;
            public string[] Acceptable;
            public string BriefOk;
            public string BriefBad;
            public string Remedy;
        }

        private static readonly Dictionary<string, Rule> Rules = new Dictionary<string, Rule>(StringComparer.OrdinalIgnoreCase)
        {
            ["Entrance"] = new Rule
            {
                Label = "Main Entrance (Mukhya Dwar)",
                Ideal = new[] { "NE", "N", "E" },
                Acceptable = new[] { "NW", "W" },
                BriefOk = "Main entrance receives auspicious morning solar & Ishanya energy.",
                BriefBad = "Entrance faces a heavier directional quadrant; balance threshold energy.",
                Remedy = "Install a copper Swastik & Panchdhatu Vastu pyramid above the doorframe, keep threshold well-lit, and place Toran of mango/ashoka leaves."
            },
            ["Kitchen"] = new Rule
            {
                Label = "Kitchen (Agni Kon)",
                Ideal = new[] { "SE" },
                Acceptable = new[] { "NW", "E" },
                BriefOk = "Kitchen aligns with Agni (fire) element for health and digestive vitality.",
                BriefBad = "Kitchen clashes with water/earth zones; adjust cooking direction.",
                Remedy = "Cook facing East, keep gas stove in the SE corner of the kitchen, separate sink from stove, and place a yellow Jaisalmer stone beneath the burner."
            },
            ["MasterBedroom"] = new Rule
            {
                Label = "Master Bedroom (Nairutya)",
                Ideal = new[] { "SW" },
                Acceptable = new[] { "S", "W" },
                BriefOk = "Master bedroom in Nairutya supports stability, authority, and restful sleep.",
                BriefBad = "Master bedroom lacks earth-element grounding; adjust bed placement.",
                Remedy = "Sleep with head towards South or East, keep heavy wardrobe along the SW wall, avoid mirrors directly facing the bed, and use earthy cream/warm tones."
            },
            ["Pooja"] = new Rule
            {
                Label = "Pooja / Temple Room (Ishanya)",
                Ideal = new[] { "NE" },
                Acceptable = new[] { "E", "N" },
                BriefOk = "Pooja room in Ishanya amplifies clarity, devotion, and spiritual harmony.",
                BriefBad = "Pooja zone should ideally sit in the quiet North-East quadrant.",
                Remedy = "Face East or North while praying, keep idols 1 inch away from the wall on a wooden/marble pedestal, light a ghee diya daily, and avoid storing clutter below."
            },
            ["Living"] = new Rule
            {
                Label = "Living / Drawing Room",
                Ideal = new[] { "N", "E", "NE", "NW" },
                Acceptable = new[] { "W" },
                BriefOk = "Living area invites positive social flow and welcoming hospitality.",
                BriefBad = "Living zone is heavier; lighten décor and open North/East light.",
                Remedy = "Place heavy sofas along South/West walls, keep North-East clutter-free, and add a gentle water painting or indoor money plant in North."
            },
            ["Study"] = new Rule
            {
                Label = "Study / Home Office",
                Ideal = new[] { "NE", "E", "N", "W" },
                Acceptable = new[] { "NW" },
                BriefOk = "Study zone supports focus, Mercury intellect, and career momentum.",
                BriefBad = "Optimize desk orientation for sharper concentration.",
                Remedy = "Sit facing North or East with a solid wall behind your back, keep a crystal globe or Saraswati yantra on the NE desk corner, and use bright warm-white lighting."
            },
            ["Toilet"] = new Rule
            {
                Label = "Bathroom / Toilet",
                Ideal = new[] { "NW", "W" },
                Acceptable = new[] { "S", "SE" },
                BriefOk = "Disposal zone sits in Vayu/Varuna quadrant without disturbing Ishanya.",
                BriefBad = "Toilet in NE/SW/Center causes major Vastu energy drain.",
                Remedy = "Keep toilet door closed at all times, place a bowl of sea salt (replace weekly), use Vastu copper strip around doorframe, and maximize exhaust ventilation."
            },
            ["WaterTank"] = new Rule
            {
                Label = "Underground Water / Borewell",
                Ideal = new[] { "NE", "N", "E" },
                Acceptable = new[] { "NW" },
                BriefOk = "Water source aligns with Jal Tattva in the North-East sector.",
                BriefBad = "Underground water in South/SW/SE creates financial or health friction.",
                Remedy = "Shift drinking water storage to North-East kitchen corner, keep overhead tanks in South-West, and balance South-West with heavy earth elements."
            },
            ["Staircase"] = new Rule
            {
                Label = "Staircase",
                Ideal = new[] { "SW", "S", "W" },
                Acceptable = new[] { "NW", "SE" },
                BriefOk = "Staircase adds stabilizing weight to the South/West zones.",
                BriefBad = "Staircase in Center or North-East blocks light and energy flow.",
                Remedy = "Ensure clockwise ascent, odd number of steps, avoid placing Pooja or cash locker under stairs, and paint stairwell in light neutral hues."
            }
        };

        public static IReadOnlyList<string> AllDirections() => new[] { "N", "NE", "E", "SE", "S", "SW", "W", "NW", "Center" };

        public static IReadOnlyDictionary<string, string> RoomTypes()
            => Rules.ToDictionary(k => k.Key, v => v.Value.Label);

        public static VastuReport Evaluate(string plotFacing, string plotShape, IEnumerable<VastuRoomInput> rooms)
        {
            var report = new VastuReport
            {
                PlotFacing = string.IsNullOrWhiteSpace(plotFacing) ? "E" : plotFacing.Trim().ToUpperInvariant(),
                PlotShape = string.IsNullOrWhiteSpace(plotShape) ? "Rectangular" : plotShape.Trim()
            };

            var list = (rooms ?? Enumerable.Empty<VastuRoomInput>()).ToList();
            if (list.Count == 0)
            {
                list.Add(new VastuRoomInput { RoomType = "Entrance", Direction = report.PlotFacing });
            }

            foreach (var item in list)
            {
                if (item == null || string.IsNullOrWhiteSpace(item.RoomType)) continue;
                string dir = (item.Direction ?? "E").Trim().ToUpperInvariant();
                if (!Rules.TryGetValue(item.RoomType.Trim(), out Rule rule))
                    continue;

                bool isIdeal = rule.Ideal.Any(d => string.Equals(d, dir, StringComparison.OrdinalIgnoreCase));
                bool isAcceptable = rule.Acceptable.Any(d => string.Equals(d, dir, StringComparison.OrdinalIgnoreCase));

                int score = isIdeal ? 95 : (isAcceptable ? 72 : 35);
                string status = isIdeal ? "Excellent" : (isAcceptable ? "Good" : "Defect");

                report.Evaluations.Add(new VastuRoomEvaluation
                {
                    RoomType = item.RoomType,
                    RoomLabel = rule.Label,
                    Direction = dir,
                    Status = status,
                    Score = score,
                    IdealDirections = string.Join(", ", rule.Ideal),
                    BriefAdvice = isIdeal || isAcceptable ? rule.BriefOk : rule.BriefBad,
                    DetailedRemedy = rule.Remedy
                });
            }

            // Plot shape & facing adjustment
            int shapeBonus = string.Equals(report.PlotShape, "Square", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(report.PlotShape, "Rectangular", StringComparison.OrdinalIgnoreCase) ? 5 : -8;
            int avg = report.Evaluations.Count > 0 ? (int)Math.Round(report.Evaluations.Average(e => e.Score)) : 70;
            report.OverallScore = Math.Max(0, Math.Min(100, avg + shapeBonus));
            report.Verdict = report.OverallScore >= 80 ? "Highly Auspicious"
                : (report.OverallScore >= 60 ? "Balanced (Minor Remedies Advised)" : "Needs Vastu Corrections");
            report.Summary = $"{report.PlotFacing}-facing {report.PlotShape} plot scored {report.OverallScore}/100 ({report.Verdict}).";
            return report;
        }
    }
}
