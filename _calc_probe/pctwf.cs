using System;
using System.Reflection;
using NirmalaAstrology_Web.Services;
class P {
  static int[] DH = {0,55,15,60,60,40,40,50,45,60,40,15,75};
  static int[] DP = {0,0,55,45,60,55,15,60,55};
  static string[] PN = {"","", "SUR","CHA","MGL","BUD","GUR","SUK","SAN"};
  static void Main() {
    typeof(CoreCalcAdapter).GetField("_cachedProviders", BindingFlags.NonPublic|BindingFlags.Static).SetValue(null,null);
    Console.WriteLine("LocateAppData="+CoreCalcAdapter.LocateAppDataDir());
    var wf = new KundliWorkflowService().Generate("DETAILED", new KundliWorkflowRequest {
      Day=8,Month=2,Year=1981,Hour=7,Minute=47,Latitude=30.19,Longitude=76.25,TimezoneOffset=5.5
    });
    var g=new System.Collections.Generic.List<string>();
    foreach (var h in wf.Ganit.GrahaBala.Bhavas) {
      int got=(int)Math.Round(h.Percent); if(got!=DH[h.House]) g.Add("H"+h.House+":"+got);
    }
    foreach (var p in wf.Ganit.GrahaBala.Planets) {
      if(p.PlanetIndex<2||p.PlanetIndex>8) continue;
      int got=(int)Math.Round(p.Percent); if(got!=DP[p.PlanetIndex]) g.Add(PN[p.PlanetIndex]+":"+got);
    }
    Console.WriteLine(g.Count==0?"WORKFLOW EXACT DESKTOP MATCH":"GAPS "+string.Join(", ",g));
  }
}
