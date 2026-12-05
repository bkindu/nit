using System;
using Core.Calculations;
using Core.Calculations.Tests;

class P {
  static int[] DesktopH = {0,55,15,60,60,40,40,50,45,60,40,15,75};
  static int[] DesktopP = {0,0,55,45,60,55,15,60,55};
  static string[] PN = {"","", "SUR","CHA","MGL","BUD","GUR","SUK","SAN"};
  static void Main() {
    // Mirror fixed adapter: Basic + GrahBala + Astrology_Math with tz 5.5 decimal + packed lat
    var input = new BirthInput {
      Name="NATIVE", Gender="Male", BirthDate=new DateTime(1981,2,8),
      BirthTimePackedOrHours = 7 + 47.0/60.0, BirthTimeIsDecimalHours = true,
      PlaceName="PATIALA", Country="INDIA",
      Latitude=30.19, Longitude=76.25, TimeZone=5.5,
      CoordinatesAreDecimal=false, TimeZoneIsDecimalHours=true, SummerTime="N"
    };
    var ctx = new AstroContext(TestFixtureProviders.Create());
    ctx.ApplyBirthInput(input);
    AstronomyFunctions.Basic_Astronomy_Calc(ctx);
    GrahBalaModule.Graha_Bala_Calc_Printing(ctx);
    YogasGrammarModule.Astrology_Math(ctx);
    Console.Write("FIXED H:"); for(int i=1;i<=12;i++) Console.Write(" "+ctx.iHsBalPerc[i]); Console.WriteLine();
    Console.Write("FIXED P:"); for(int i=2;i<=8;i++) Console.Write(" "+PN[i]+"="+ctx.iGBPerc[i]); Console.WriteLine();
    var g=new System.Collections.Generic.List<string>();
    for (int i=1;i<=12;i++) if (ctx.iHsBalPerc[i]!=DesktopH[i]) g.Add("H"+i+":"+ctx.iHsBalPerc[i]+"!="+DesktopH[i]);
    for (int i=2;i<=8;i++) if (ctx.iGBPerc[i]!=DesktopP[i]) g.Add(PN[i]+":"+ctx.iGBPerc[i]+"!="+DesktopP[i]);
    Console.WriteLine("gaps: "+(g.Count==0?"NONE — exact desktop match":string.Join(", ", g)));
    Console.WriteLine("BUD iVM="+ctx.iVM[5]+" (expect 0 Margi)");
  }
}
