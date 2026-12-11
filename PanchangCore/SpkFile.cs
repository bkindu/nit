using System;
using System.Collections.Generic;
using System.IO;

namespace PanchangCore
{
    /// <summary>
    /// Minimal reader for NASA/NAIF SPK kernels (DAF container, Type 2 Chebyshev segments)
    /// such as de421.bsp, de440s.bsp, de440.bsp. Little-endian files only (all NAIF downloads are).
    /// The whole file is kept in memory and is read-only, so one instance is thread-safe.
    /// </summary>
    internal sealed class SpkFile
    {
        internal sealed class Segment
        {
            public int Target, Center, DataType;
            public double StartEt, EndEt;
            public int StartAddr, EndAddr;
            public double Init, IntLen;
            public int RecSize, RecCount;
        }

        private readonly byte[] _d;
        private readonly List<Segment> _segments = new List<Segment>();

        public SpkFile(string path)
        {
            if (!BitConverter.IsLittleEndian) throw new PlatformNotSupportedException("Little-endian CPU required.");
            _d = File.ReadAllBytes(path);
            string id = System.Text.Encoding.ASCII.GetString(_d, 0, 7);
            if (id != "DAF/SPK") throw new InvalidDataException("Not a DAF/SPK file: " + path);
            string fmt = System.Text.Encoding.ASCII.GetString(_d, 88, 8);
            if (fmt != "LTL-IEEE") throw new InvalidDataException("Unsupported binary format " + fmt + " (need LTL-IEEE).");

            int nd = BitConverter.ToInt32(_d, 8);
            int ni = BitConverter.ToInt32(_d, 12);
            int fward = BitConverter.ToInt32(_d, 76);
            int summarySize = nd + (ni + 1) / 2;       // doubles per summary
            int rec = fward;
            while (rec != 0)
            {
                int off = (rec - 1) * 1024;
                int next = (int)BitConverter.ToDouble(_d, off);
                int nsum = (int)BitConverter.ToDouble(_d, off + 16);
                for (int i = 0; i < nsum; i++)
                {
                    int so = off + 24 + i * summarySize * 8;
                    var s = new Segment();
                    s.StartEt = BitConverter.ToDouble(_d, so);
                    s.EndEt = BitConverter.ToDouble(_d, so + 8);
                    s.Target = BitConverter.ToInt32(_d, so + 16);
                    s.Center = BitConverter.ToInt32(_d, so + 20);
                    s.DataType = BitConverter.ToInt32(_d, so + 28);
                    s.StartAddr = BitConverter.ToInt32(_d, so + 32);
                    s.EndAddr = BitConverter.ToInt32(_d, so + 36);
                    if (s.DataType == 2)
                    {
                        int tail = (s.EndAddr - 4) * 8;
                        s.Init = BitConverter.ToDouble(_d, tail);
                        s.IntLen = BitConverter.ToDouble(_d, tail + 8);
                        s.RecSize = (int)BitConverter.ToDouble(_d, tail + 16);
                        s.RecCount = (int)BitConverter.ToDouble(_d, tail + 24);
                    }
                    _segments.Add(s);
                }
                rec = next;
            }
        }

        public Segment TryFind(int center, int target)
        {
            foreach (var s in _segments)
                if (s.Center == center && s.Target == target && s.DataType == 2) return s;
            return null;
        }

        public Segment Find(int center, int target)
        {
            foreach (var s in _segments)
                if (s.Center == center && s.Target == target && s.DataType == 2) return s;
            throw new InvalidDataException("SPK segment " + center + " -> " + target + " not found in kernel.");
        }

        /// <summary>Position (km) and velocity (km/s) of segment target relative to its center, ICRF axes.</summary>
        public void Evaluate(Segment s, double et, out Vec3 pos, out Vec3 vel)
        {
            if (et < s.StartEt || et > s.EndEt)
                throw new ArgumentOutOfRangeException("date", "Date is outside the ephemeris file's coverage.");
            int idx = (int)Math.Floor((et - s.Init) / s.IntLen);
            if (idx < 0) idx = 0;
            if (idx >= s.RecCount) idx = s.RecCount - 1;
            int off = (s.StartAddr - 1 + idx * s.RecSize) * 8;
            double mid = BitConverter.ToDouble(_d, off);
            double rad = BitConverter.ToDouble(_d, off + 8);
            double tau = (et - mid) / rad;
            int n = (s.RecSize - 2) / 3;

            double[] t = new double[n];
            double[] dt = new double[n];
            t[0] = 1; dt[0] = 0;
            if (n > 1) { t[1] = tau; dt[1] = 1; }
            for (int k = 2; k < n; k++)
            {
                t[k] = 2 * tau * t[k - 1] - t[k - 2];
                dt[k] = 2 * t[k - 1] + 2 * tau * dt[k - 1] - dt[k - 2];
            }
            double[] p = new double[3];
            double[] v = new double[3];
            int cbase = off + 16;
            for (int c = 0; c < 3; c++)
            {
                double sp = 0, sv = 0;
                int co = cbase + c * n * 8;
                for (int k = n - 1; k >= 0; k--)
                {
                    double coef = BitConverter.ToDouble(_d, co + k * 8);
                    sp += coef * t[k];
                    sv += coef * dt[k];
                }
                p[c] = sp;
                v[c] = sv / rad;
            }
            pos = new Vec3(p[0], p[1], p[2]);
            vel = new Vec3(v[0], v[1], v[2]);
        }
    }
}
