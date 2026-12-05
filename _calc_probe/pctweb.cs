using System;
using NirmalaAstrology_Web.Services;
class P {
  static int[] DH = {0,55,15,60,60,40,40,50,45,60,40,15,75};
  static int[] DP = {0,0,55,45,60,55,15,60,55};
  static string[] PN = {"","", "SUR","CHA","MGL","BUD","GUR","SUK","SAN"};
  static void Main() {
    var y = CoreCalcAdapter.ComputeYogaBalPercents(new KundliWorkflowRequest {
      Day=8,Month=2,Year=1981,Hour=7,Minute=47,Latitude=30.19,Longitude=76.25,TimezoneOffset=5.5
    });
    Console.Write("WEB adapter H:"); for(int i=1;i<=12;i++) Console.Write(" "+y.HousePercent[i]); Console.WriteLine();
    Console.Write("WEB adapter P:"); for(int i=2;i<=8;i++) Console.Write(" "+PN[i]+"="+y.PlanetPercent[i]); Console.WriteLine();
    var g=new System.Collections.Generic.List<string>();
    for(int i=1;i<=12;i++) if(y.HousePercent[i]!=DH[i]) g.Add("H"+i);
    for(int i=2;i<=8;i++) if(y.PlanetPercent[i]!=DP[i]) g.Add(PN[i]);
    Console.WriteLine(g.Count==0 ? "WEB adapter: EXACT match desktop" : "GAPS: "+string.Join(",",g));

    var wf = new KundliWorkflowService().Generate("DETAILED", new KundliWorkflowRequest {
      Day=8,Month=2,Year=1981,Hour=7,Minute=47,Latitude=30.19,Longitude=76.25,TimezoneOffset=5.5
    });
    var gb = wf.Ganit.GrahaBala;
    g.Clear();
    foreach (var h in gb.Bhavas) {
      int expect = DH[h.House];
      int got = (int)Math.Round(h.Percent);
      if (got != expect) g.Add("H"+h.House+":"+got+"!="+expect);
    }
    foreach (var p in gb.Planets) {
      if (p.PlanetIndex < 2 || p.PlanetIndex > 8) continue;
      int expect = DP[p.PlanetIndex];
      int got = (int)Math.Round(p.Percent);
      if (got != expect) g.Add(PN[p.PlanetIndex]+":"+got+"!="+expect);
    }
    Console.WriteLine(g.Count==0 ? "Workflow graphs: EXACT match desktop" : "Workflow GAPS: "+string.Join(", ", g));
  }
}
