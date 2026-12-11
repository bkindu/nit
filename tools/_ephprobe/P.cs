using System;
using System.Configuration;
using System.IO;
using System.Reflection;
class P {
  static void Main() {
    try {
      string bsp = @"e:\NirmalaAstrology\NirmalaAstrology_Web\App_Data\ephe\de421.bsp";
      Console.WriteLine("BSP exists=" + File.Exists(bsp) + " size=" + (File.Exists(bsp)?new FileInfo(bsp).Length:0));
      var asm = Assembly.LoadFrom(@"e:\NirmalaAstrology\NirmalaAstrology_Web\bin\PanchangCore.dll");
      Console.WriteLine("Loaded " + asm.FullName);
      var ephType = asm.GetType("PanchangCore.Ephemeris");
      var open = ephType.GetMethod("Open", BindingFlags.Public|BindingFlags.Static);
      var eph = open.Invoke(null, new object[]{ bsp });
      Console.WriteLine("Ephemeris.Open OK: " + eph);
      var calcType = asm.GetType("PanchangCore.PanchangCalculator");
      var ctor = calcType.GetConstructor(new[]{ ephType });
      var calc = ctor.Invoke(new[]{ eph });
      var calcMethod = calcType.GetMethod("Calculate", new[]{ typeof(DateTime), typeof(double), typeof(double), typeof(double), asm.GetType("PanchangCore.PanchangOptions") });
      var r = calcMethod.Invoke(calc, new object[]{ DateTime.Today, 28.6139, 77.2090, 5.5, null });
      Console.WriteLine("Calculate OK type=" + r.GetType().FullName);
    } catch(Exception ex) {
      Console.WriteLine("ERROR: " + ex);
    }
  }
}
