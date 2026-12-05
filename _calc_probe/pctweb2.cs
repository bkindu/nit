using System;
using System.Reflection;
using NirmalaAstrology_Web.Services;
class P {
  static int[] DH = {0,55,15,60,60,40,40,50,45,60,40,15,75};
  static int[] DP = {0,0,55,45,60,55,15,60,55};
  static string[] PN = {"","", "SUR","CHA","MGL","BUD","GUR","SUK","SAN"};
  static void Main() {
    Console.WriteLine("BaseDirectory="+AppDomain.CurrentDomain.BaseDirectory);
    Console.WriteLine("Uday csv exists="+System.IO.File.Exists(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"App_Data","Uday_Astha.csv")));

    // Reset cached providers via reflection
    var f = typeof(CoreCalcAdapter).GetField("_cachedProviders", BindingFlags.NonPublic|BindingFlags.Static);
    if (f!=null) { f.SetValue(null, null); Console.WriteLine("cleared provider cache"); }

    var y = CoreCalcAdapter.ComputeYogaBalPercents(new KundliWorkflowRequest {
      Day=8,Month=2,Year=1981,Hour=7,Minute=47,Latitude=30.19,Longitude=76.25,TimezoneOffset=5.5
    });
    Console.Write("H:"); for(int i=1;i<=12;i++) Console.Write(" "+y.HousePercent[i]); Console.WriteLine();
    Console.Write("P:"); for(int i=2;i<=8;i++) Console.Write(" "+PN[i]+"="+y.PlanetPercent[i]); Console.WriteLine();
    var g=new System.Collections.Generic.List<string>();
    for(int i=1;i<=12;i++) if(y.HousePercent[i]!=DH[i]) g.Add("H"+i+":"+y.HousePercent[i]+"!="+DH[i]);
    for(int i=2;i<=8;i++) if(y.PlanetPercent[i]!=DP[i]) g.Add(PN[i]+":"+y.PlanetPercent[i]+"!="+DP[i]);
    Console.WriteLine(g.Count==0?"EXACT MATCH":"GAPS "+string.Join(", ",g));
  }
}
