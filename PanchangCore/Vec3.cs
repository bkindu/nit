using System;

namespace PanchangCore
{
    internal struct Vec3
    {
        public double X, Y, Z;
        public Vec3(double x, double y, double z) { X = x; Y = y; Z = z; }
        public static Vec3 operator +(Vec3 a, Vec3 b) => new Vec3(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        public static Vec3 operator -(Vec3 a, Vec3 b) => new Vec3(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        public static Vec3 operator *(Vec3 a, double k) => new Vec3(a.X * k, a.Y * k, a.Z * k);
        public double Dot(Vec3 b) => X * b.X + Y * b.Y + Z * b.Z;
        public double Norm => Math.Sqrt(X * X + Y * Y + Z * Z);
    }

    /// <summary>3x3 matrix, row-major, used with column vectors (v' = M * v).</summary>
    internal struct Mat3
    {
        public double M00, M01, M02, M10, M11, M12, M20, M21, M22;

        public static Mat3 Identity => new Mat3 { M00 = 1, M11 = 1, M22 = 1 };

        /// <summary>Frame rotation about X (same convention as SOFA/ERFA Rx).</summary>
        public static Mat3 Rx(double a)
        {
            double c = Math.Cos(a), s = Math.Sin(a);
            return new Mat3 { M00 = 1, M11 = c, M12 = s, M21 = -s, M22 = c };
        }

        /// <summary>Frame rotation about Z (same convention as SOFA/ERFA Rz).</summary>
        public static Mat3 Rz(double a)
        {
            double c = Math.Cos(a), s = Math.Sin(a);
            return new Mat3 { M00 = c, M01 = s, M10 = -s, M11 = c, M22 = 1 };
        }

        public static Mat3 operator *(Mat3 a, Mat3 b)
        {
            return new Mat3
            {
                M00 = a.M00 * b.M00 + a.M01 * b.M10 + a.M02 * b.M20,
                M01 = a.M00 * b.M01 + a.M01 * b.M11 + a.M02 * b.M21,
                M02 = a.M00 * b.M02 + a.M01 * b.M12 + a.M02 * b.M22,
                M10 = a.M10 * b.M00 + a.M11 * b.M10 + a.M12 * b.M20,
                M11 = a.M10 * b.M01 + a.M11 * b.M11 + a.M12 * b.M21,
                M12 = a.M10 * b.M02 + a.M11 * b.M12 + a.M12 * b.M22,
                M20 = a.M20 * b.M00 + a.M21 * b.M10 + a.M22 * b.M20,
                M21 = a.M20 * b.M01 + a.M21 * b.M11 + a.M22 * b.M21,
                M22 = a.M20 * b.M02 + a.M21 * b.M12 + a.M22 * b.M22
            };
        }

        public static Vec3 operator *(Mat3 m, Vec3 v)
        {
            return new Vec3(
                m.M00 * v.X + m.M01 * v.Y + m.M02 * v.Z,
                m.M10 * v.X + m.M11 * v.Y + m.M12 * v.Z,
                m.M20 * v.X + m.M21 * v.Y + m.M22 * v.Z);
        }
    }
}
