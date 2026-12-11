using System;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Web;
using System.Web.Hosting;
using PanchangCore;
using PcKundliCalc = PanchangCore.KundliCalculator;
using PcKundliOpts = PanchangCore.KundliOptions;

namespace NirmalaAstrology_Web.Services
{
    /// <summary>
    /// Shared PanchangCore calculators (JPL DE ephemeris). Create once, reuse.
    /// </summary>
    public static class PanchangCoreHost
    {
        private static readonly object Gate = new object();
        private static PanchangCalculator _daily;
        private static PlanetCalculator _planets;
        private static PcKundliCalc _kundli;
        private static Ephemeris _eph;
        private static string _resolvedPath;
        private static Exception _lastError;
        private static bool _initAttempted;

        public static bool IsAvailable
        {
            get
            {
                try
                {
                    EnsureInit();
                    return _daily != null;
                }
                catch (Exception ex)
                {
                    _lastError = ex;
                    WriteStatus("FAIL IsAvailable: " + ex);
                    return false;
                }
            }
        }

        public static string LastError
        {
            get
            {
                if (_lastError != null)
                {
                    return _lastError.ToString();
                }
                return null;
            }
        }

        public static string EphemerisPath
        {
            get
            {
                try
                {
                    EnsureInit();
                }
                catch
                {
                }
                return _resolvedPath;
            }
        }

        public static PanchangCalculator Daily
        {
            get
            {
                EnsureInit();
                return _daily;
            }
        }

        public static PlanetCalculator Planets
        {
            get
            {
                EnsureInit();
                return _planets;
            }
        }

        public static PcKundliCalc Kundli
        {
            get
            {
                EnsureInit();
                return _kundli;
            }
        }

        public static Ephemeris Ephemeris
        {
            get
            {
                EnsureInit();
                return _eph;
            }
        }

        /// <summary>Call from Application_Start so first page hit is not cold-loading 16 MB .bsp.</summary>
        public static bool WarmUp()
        {
            try
            {
                EnsureInit();
                WriteStatus("OK path=" + _resolvedPath);
                return _daily != null;
            }
            catch (Exception ex)
            {
                _lastError = ex;
                WriteStatus("FAIL WarmUp: " + ex);
                Trace.WriteLine("[PanchangCoreHost] WarmUp failed: " + ex);
                return false;
            }
        }

        public static PanchangOptions CreatePanchangOptions()
        {
            var o = new PanchangOptions();
            o.Horizon = HorizonMode.UpperLimbWithRefraction;
            string mode = ConfigurationManager.AppSettings["Horizon"];
            if (string.Equals(mode, "DiscCenter", StringComparison.OrdinalIgnoreCase))
            {
                o.Horizon = HorizonMode.DiscCenterNoRefraction;
            }
            return o;
        }

        public static PcKundliOpts CreateKundliOptions()
        {
            string preset = ConfigurationManager.AppSettings["KundliPreset"];
            if (string.Equals(preset, "JHora", StringComparison.OrdinalIgnoreCase))
            {
                return PcKundliOpts.JHora();
            }
            return PcKundliOpts.Swiss();
        }

        private static void EnsureInit()
        {
            if (_daily != null)
            {
                return;
            }
            lock (Gate)
            {
                if (_daily != null)
                {
                    return;
                }
                _initAttempted = true;
                string path = ResolveEphePath();
                _resolvedPath = path;
                if (string.IsNullOrEmpty(path) || !File.Exists(path))
                {
                    string msg = "JPL ephemeris not found. Tried EphePath + App_Data/ephe/de421.bsp. Resolved=" + (path ?? "(null)")
                        + " | BaseDirectory=" + AppDomain.CurrentDomain.BaseDirectory
                        + " | AppDomainAppPath=" + (HttpRuntime.AppDomainAppPath ?? "(null)");
                    throw new FileNotFoundException(msg, path ?? "(null)");
                }
                Trace.WriteLine("[PanchangCoreHost] Opening " + path);
                _eph = Ephemeris.Open(path);
                _planets = new PlanetCalculator(_eph);
                _daily = new PanchangCalculator(_eph);
                _kundli = new PcKundliCalc(_eph);
                _lastError = null;
                Trace.WriteLine("[PanchangCoreHost] Ready");
            }
        }

        private static string ResolveEphePath()
        {
            string virt = ConfigurationManager.AppSettings["EphePath"] ?? "~/App_Data/ephe/de421.bsp";
            if (!string.IsNullOrWhiteSpace(virt))
            {
                virt = virt.Trim();
            }

            // Absolute path in config
            if (!string.IsNullOrEmpty(virt) && Path.IsPathRooted(virt) && File.Exists(virt))
            {
                return Path.GetFullPath(virt);
            }

            // ~/ virtual path via HostingEnvironment / Server / AppDomainAppPath
            if (!string.IsNullOrEmpty(virt) && (virt.StartsWith("~/") || virt.StartsWith("~\\")))
            {
                string mapped = TryMapVirtual(virt);
                if (!string.IsNullOrEmpty(mapped) && File.Exists(mapped))
                {
                    return Path.GetFullPath(mapped);
                }
            }

            // Relative to site root / bin
            string appRoot = HttpRuntime.AppDomainAppPath;
            if (string.IsNullOrEmpty(appRoot))
            {
                appRoot = AppDomain.CurrentDomain.BaseDirectory;
            }
            string binDir = AppDomain.CurrentDomain.BaseDirectory;

            string[] candidates =
            {
                Path.Combine(appRoot, "App_Data", "ephe", "de421.bsp"),
                Path.Combine(appRoot, "App_Data", "ephe", "de440s.bsp"),
                Path.Combine(binDir, "App_Data", "ephe", "de421.bsp"),
                Path.Combine(binDir, "ephe", "de421.bsp"),
                Path.Combine(binDir, "..", "App_Data", "ephe", "de421.bsp"),
                string.IsNullOrEmpty(virt) ? null : Path.GetFullPath(Path.Combine(appRoot, virt.Replace("~/", "").Replace("~\\", "").Replace('/', Path.DirectorySeparatorChar)))
            };

            foreach (string c in candidates)
            {
                if (string.IsNullOrEmpty(c))
                {
                    continue;
                }
                try
                {
                    string full = Path.GetFullPath(c);
                    if (File.Exists(full))
                    {
                        return full;
                    }
                }
                catch
                {
                }
            }

            return Path.GetFullPath(Path.Combine(appRoot ?? binDir, "App_Data", "ephe", "de421.bsp"));
        }

        private static string TryMapVirtual(string virt)
        {
            try
            {
                if (HostingEnvironment.IsHosted)
                {
                    string mapped = HostingEnvironment.MapPath(virt);
                    if (!string.IsNullOrEmpty(mapped))
                    {
                        return mapped;
                    }
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine("[PanchangCoreHost] MapPath HostingEnvironment: " + ex.Message);
            }

            try
            {
                if (HttpContext.Current != null && HttpContext.Current.Server != null)
                {
                    string mapped = HttpContext.Current.Server.MapPath(virt);
                    if (!string.IsNullOrEmpty(mapped))
                    {
                        return mapped;
                    }
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine("[PanchangCoreHost] MapPath Server: " + ex.Message);
            }

            try
            {
                string root = HttpRuntime.AppDomainAppPath ?? AppDomain.CurrentDomain.BaseDirectory;
                return Path.Combine(root, virt.Replace("~/", "").Replace("~\\", "").Replace('/', Path.DirectorySeparatorChar));
            }
            catch
            {
                return null;
            }
        }

        private static void WriteStatus(string line)
        {
            try
            {
                string root = HttpRuntime.AppDomainAppPath ?? AppDomain.CurrentDomain.BaseDirectory;
                string dir = Path.Combine(root, "App_Data");
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
                File.WriteAllText(Path.Combine(dir, "panchangcore-status.txt"),
                    DateTime.Now.ToString("s") + " initAttempted=" + _initAttempted + Environment.NewLine + line);
            }
            catch
            {
            }
        }
    }
}
