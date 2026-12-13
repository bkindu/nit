using System;
using System.Collections.Generic;
using System.IO;

namespace VedicEphem
{
    /// <summary>
    /// Minimal reader for NASA/JPL SPK kernels (DAF/SPK, segment type 2 = Chebyshev position only),
    /// e.g. de421.bsp. Positions are in km, velocities in km/s, time = TDB seconds past J2000.
    /// </summary>
    internal sealed class SpkKernel
    {
        private const int RecLen = 1024;

        private sealed class Segment
        {
            public int Target, Center, DataByte, RSize, N, NCoef;
            public double Start, End, Init, IntLen;
        }

        private readonly byte[] _b;
        private readonly List<Segment> _segs = new List<Segment>();

        public double MinEt { get; private set; }
        public double MaxEt { get; private set; }

        public SpkKernel(string path)
        {
            if (!BitConverter.IsLittleEndian)
                throw new NotSupportedException("Big-endian machines are not supported.");
            _b = File.ReadAllBytes(path);
            Parse();
        }

        private double D(int off) { return BitConverter.ToDouble(_b, off); }
        private int I(int off) { return BitConverter.ToInt32(_b, off); }

        private void Parse()
        {
            if (_b.Length < RecLen * 2)
                throw new InvalidDataException("File too small to be an SPK kernel.");

            string id = System.Text.Encoding.ASCII.GetString(_b, 0, 7);
            if (id != "DAF/SPK")
                throw new InvalidDataException("Not a DAF/SPK file (e.g. de421.bsp).");

            string fmt = System.Text.Encoding.ASCII.GetString(_b, 88, 8);
            if (!fmt.StartsWith("LTL-IEEE"))
                throw new NotSupportedException("Only little-endian IEEE kernels are supported.");

            int nd = I(8);
            int ni = I(12);
            int fward = I(76);
            int summarySize = nd + (ni + 1) / 2; // in doubles

            double minEt = double.MinValue, maxEt = double.MaxValue;

            int rec = fward;
            while (rec != 0)
            {
                int off = (rec - 1) * RecLen;
                int next = (int)D(off);
                int nsum = (int)D(off + 16);
                for (int i = 0; i < nsum; i++)
                {
                    int so = off + 24 + i * summarySize * 8;
                    double st = D(so);
                    double en = D(so + 8);
                    int ip = so + nd * 8;
                    int target = I(ip);
                    int center = I(ip + 4);
                    int type = I(ip + 12);
                    int sa = I(ip + 16);
                    int ea = I(ip + 20);
                    if (type != 2) continue;

                    Segment s = new Segment();
                    s.Target = target;
                    s.Center = center;
                    s.Start = st;
                    s.End = en;
                    int tail = (ea - 4) * 8;
                    s.Init = D(tail);
                    s.IntLen = D(tail + 8);
                    s.RSize = (int)D(tail + 16);
                    s.N = (int)D(tail + 24);
                    s.NCoef = (s.RSize - 2) / 3;
                    s.DataByte = (sa - 1) * 8;
                    _segs.Add(s);

                    if (st > minEt) minEt = st;
                    if (en < maxEt) maxEt = en;
                }
                rec = next;
            }

            if (_segs.Count == 0)
                throw new InvalidDataException("No type-2 segments found in kernel.");
            MinEt = minEt;
            MaxEt = maxEt;
        }

        private Segment Find(int target, double et)
        {
            for (int i = 0; i < _segs.Count; i++)
            {
                Segment s = _segs[i];
                if (s.Target == target && et >= s.Start && et <= s.End) return s;
            }
            throw new ArgumentOutOfRangeException("et", "Body " + target + " has no data for the requested date (de421 covers 1899-07-29 .. 2053-10-09).");
        }

        private void Eval(Segment s, double et, bool wantVel, double[] pos, double[] vel)
        {
            int idx = (int)Math.Floor((et - s.Init) / s.IntLen);
            if (idx < 0) idx = 0;
            if (idx >= s.N) idx = s.N - 1;
            int ro = s.DataByte + idx * s.RSize * 8;
            double mid = D(ro);
            double rad = D(ro + 8);
            double x = (et - mid) / rad;

            int nc = s.NCoef;
            double[] T = new double[nc];
            double[] dT = new double[nc];
            T[0] = 1.0; dT[0] = 0.0;
            if (nc > 1) { T[1] = x; dT[1] = 1.0; }
            for (int k = 2; k < nc; k++)
            {
                T[k] = 2.0 * x * T[k - 1] - T[k - 2];
                dT[k] = 2.0 * T[k - 1] + 2.0 * x * dT[k - 1] - dT[k - 2];
            }

            for (int c = 0; c < 3; c++)
            {
                int co = ro + 16 + c * nc * 8;
                double p = 0.0, v = 0.0;
                for (int k = nc - 1; k >= 0; k--)
                {
                    double coef = D(co + k * 8);
                    p += coef * T[k];
                    if (wantVel) v += coef * dT[k];
                }
                pos[c] = p;
                if (wantVel) vel[c] = v / rad;
            }
        }

        /// <summary>State of a body relative to the Solar System Barycenter (NAIF id, e.g. 399 Earth, 301 Moon, 10 Sun).</summary>
        public void State(int body, double et, bool wantVel, double[] pos, double[] vel)
        {
            pos[0] = pos[1] = pos[2] = 0.0;
            if (wantVel) vel[0] = vel[1] = vel[2] = 0.0;

            double[] p = new double[3];
            double[] v = new double[3];
            int cur = body;
            int guard = 0;
            while (cur != 0 && guard++ < 8)
            {
                Segment s = Find(cur, et);
                Eval(s, et, wantVel, p, v);
                for (int c = 0; c < 3; c++)
                {
                    pos[c] += p[c];
                    if (wantVel) vel[c] += v[c];
                }
                cur = s.Center;
            }
        }
    }
}
