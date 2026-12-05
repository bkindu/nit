using System;
using NirmalaAstrology_Web.Services;
using NirmalaAstrology_Web.Models;

class P {
  static string RAKV(double lon) {
    lon = ((lon % 360) + 360) % 360;
    int s0 = (int)Math.Floor(lon / 30.0);
    double rem = lon - s0 * 30.0;
    int deg = (int)Math.Floor(rem + 1e-10);
    double mf = (rem - deg) * 60.0;
    int min = (int)Math.Floor(mf + 1e-10);
    int sec = (int)Math.Round((mf - min) * 60.0);
    if (sec >= 60) { sec -= 60; min++; }
    if (min >= 60) { min -= 60; deg++; }
    if (deg >= 30) { deg -= 30; s0 = (s0 + 1) % 12; }
    return string.Format("{0:00}:{1:00}:{2:00}:{3:00}", s0, deg, min, sec);
  }
  static int Rashi1(double lon) {
    lon = ((lon % 360) + 360) % 360;
    return (int)Math.Floor(lon / 30.0) + 1;
  }
  static void Dump(string label, KundliResult r) {
    Console.WriteLine("=== " + label + " ===");
    Console.WriteLine("Ayan=" + r.Ayanamsa.ToString("F6") + "  JD=" + r.JulianDayFraction.ToString("F8"));
    Console.WriteLine(string.Format("Lagna {0} r{1}", RAKV(r.Lagna), Rashi1(r.Lagna)));
    Console.WriteLine(string.Format("Sun   {0} r{1}", RAKV(r.Sun), Rashi1(r.Sun)));
    Console.WriteLine(string.Format("Moon  {0} r{1}", RAKV(r.Moon), Rashi1(r.Moon)));
    Console.WriteLine(string.Format("Mars  {0} r{1}", RAKV(r.Mars), Rashi1(r.Mars)));
    Console.WriteLine(string.Format("Merc  {0} r{1}", RAKV(r.Mercury), Rashi1(r.Mercury)));
    Console.WriteLine(string.Format("Jup   {0} r{1}", RAKV(r.Jupiter), Rashi1(r.Jupiter)));
    Console.WriteLine(string.Format("Ven   {0} r{1}", RAKV(r.Venus), Rashi1(r.Venus)));
    Console.WriteLine(string.Format("Sat   {0} r{1}", RAKV(r.Saturn), Rashi1(r.Saturn)));
    Console.WriteLine(string.Format("Rahu  {0} r{1}", RAKV(r.Rahu), Rashi1(r.Rahu)));
    Console.WriteLine(string.Format("Ketu  {0} r{1}", RAKV(r.Ketu), Rashi1(r.Ketu)));
    Console.WriteLine();
  }
  static void Main() {
    Console.WriteLine("DESKTOP: Lagna 10:06:13:46 Sun 09:25:39:28 Moon 11:07:09:35 Mars 10:07:18:35 Merc 10:11:18:33");
    Console.WriteLine("         Jup 05:16:28:11 Ven 09:11:13:15 Sat 05:15:49:60 Rahu 03:16:54:35 Ketu 09:16:54:35");
    Console.WriteLine();
    var c = new KundliCalculator();
    Dump("A BirthData: packed lat/lon, tz=5.5 decimal", c.CalculateKundli(8,2,1981,7,47,76.25,30.19,5.5));
    Dump("B Correct: packed lat/lon, tz=5.30 packed", c.CalculateKundli(8,2,1981,7,47,76.25,30.19,5.30));
    double latD = 30 + 19.0/60.0, lonD = 76 + 25.0/60.0;
    Dump("C decimal deg + tz 5.5", c.CalculateKundli(8,2,1981,7,47,lonD,latD,5.5));
    Dump("D decimal deg + tz 5.30", c.CalculateKundli(8,2,1981,7,47,lonD,latD,5.30));
  }
}
