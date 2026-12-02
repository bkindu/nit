using System;
using System.Globalization;
using System.Text;

namespace Core.Calculations
{
    /// <summary>
    /// Deterministic, culture-invariant VB6 / VB.NET semantic helpers so every ported
    /// calculation reproduces D:\Projects\NirmalaAstro\Nirmala bit-for-bit without
    /// depending on Microsoft.VisualBasic runtime quirks or OS locale.
    /// </summary>
    public static class VbCompat
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        // -----------------------------------------------------------------
        // Arithmetic operators (\, Mod, ^)
        // -----------------------------------------------------------------

        /// <summary>VB integer division operator (\): Banker-rounds operands to Int64, then truncates toward zero.</summary>
        public static long IntDiv(double a, double b)
        {
            long la = VbCLng(a);
            long lb = VbCLng(b);
            return la / lb;
        }

        public static long IntDiv(long a, long b) => a / b;

        public static int IntDiv(int a, int b) => a / b;

        /// <summary>VB floating-point Mod: remainder after truncated division (same sign as dividend).</summary>
        public static double DblMod(double a, double b) => a % b;

        public static long IntMod(long a, long b) => a % b;

        public static int IntMod(int a, int b) => a % b;

        /// <summary>VB exponentiation operator (^).</summary>
        public static double Pow(double a, double b) => Math.Pow(a, b);

        // -----------------------------------------------------------------
        // Rounding & conversions (Int, Fix, Round, CInt, CLng, Val, Str)
        // -----------------------------------------------------------------

        /// <summary>VB Int(x): floor toward -infinity.</summary>
        public static double VbInt(double x) => Math.Floor(x);

        /// <summary>VB Fix(x): truncate toward zero.</summary>
        public static double VbFix(double x) => Math.Truncate(x);

        /// <summary>VB Math.Round(x, digits): Banker's rounding (MidpointRounding.ToEven).</summary>
        public static double VbRound(double x, int digits = 0)
            => Math.Round(x, digits, MidpointRounding.ToEven);

        /// <summary>VB CInt(x): Banker's rounding to Int32.</summary>
        public static int VbCInt(double x)
            => Convert.ToInt32(Math.Round(x, MidpointRounding.ToEven));

        public static int VbCInt(string s)
            => VbCInt(VbCDbl(s));

        /// <summary>VB CLng(x): Banker's rounding to Int64.</summary>
        public static long VbCLng(double x)
            => Convert.ToInt64(Math.Round(x, MidpointRounding.ToEven));

        public static double VbCDbl(double d) => d;
        public static double VbCDbl(int i) => i;
        public static double VbCDbl(long l) => l;

        public static double VbCDbl(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return 0.0;
            if (double.TryParse(s.Trim(), NumberStyles.Float | NumberStyles.AllowThousands, Inv, out double v))
                return v;
            return VbVal(s);
        }

        public static string VbCStr(string s) => s ?? string.Empty;
        public static string VbCStr(double x) => x.ToString(Inv);
        public static string VbCStr(int x) => x.ToString(Inv);
        public static string VbCStr(long x) => x.ToString(Inv);
        public static string VbCStr(bool x) => x ? "True" : "False";

        /// <summary>
        /// VB Conversion.Str(n): invariant string with a leading space for non-negative numbers
        /// and '-' for negative numbers. Preserves VB omission of leading '0' for 0 &lt; |n| &lt; 1
        /// (e.g. Str(0.5) = " .5", Str(-0.5) = "-.5") which Format_RA/RAK/Kla rely on.
        /// </summary>
        public static string VbStr(double n)
        {
            if (double.IsNaN(n)) return "NaN";
            if (double.IsInfinity(n)) return n > 0 ? "Infinity" : "-Infinity";
            if (n == 0.0) return " 0";

            bool neg = n < 0;
            double abs = Math.Abs(n);
            string raw = abs.ToString("G15", Inv);
            if (abs < 1.0 && raw.StartsWith("0.", StringComparison.Ordinal))
            {
                raw = raw.Substring(1); // ".5"
            }
            return (neg ? "-" : " ") + raw;
        }

        public static string VbStr(int n)
            => (n >= 0 ? " " : "") + n.ToString(Inv);

        public static string VbStr(long n)
            => (n >= 0 ? " " : "") + n.ToString(Inv);

        /// <summary>
        /// VB Conversion.Val(s): parses numeric prefix ignoring internal whitespace, stopping at
        /// the first invalid character (supports +, -, ., E/e/D/d exponent). Returns 0 on empty/non-numeric.
        /// </summary>
        public static double VbVal(string s)
        {
            if (string.IsNullOrEmpty(s)) return 0.0;

            var sb = new StringBuilder(s.Length);
            bool seenSign = false;
            bool seenDigit = false;
            bool seenDot = false;
            bool seenExp = false;
            bool seenExpSign = false;
            bool seenExpDigit = false;

            for (int i = 0; i < s.Length; i++)
            {
                char ch = s[i];
                if (ch == ' ' || ch == '\t' || ch == '\r' || ch == '\n')
                    continue;

                if (!seenExp)
                {
                    if ((ch == '+' || ch == '-') && !seenSign && !seenDigit && !seenDot)
                    {
                        seenSign = true;
                        sb.Append(ch);
                        continue;
                    }
                    if (ch >= '0' && ch <= '9')
                    {
                        seenDigit = true;
                        sb.Append(ch);
                        continue;
                    }
                    if (ch == '.' && !seenDot)
                    {
                        seenDot = true;
                        sb.Append('.');
                        continue;
                    }
                    if ((ch == 'e' || ch == 'E' || ch == 'd' || ch == 'D') && seenDigit)
                    {
                        seenExp = true;
                        sb.Append('E');
                        continue;
                    }
                    break;
                }
                else
                {
                    if ((ch == '+' || ch == '-') && !seenExpSign && !seenExpDigit)
                    {
                        seenExpSign = true;
                        sb.Append(ch);
                        continue;
                    }
                    if (ch >= '0' && ch <= '9')
                    {
                        seenExpDigit = true;
                        sb.Append(ch);
                        continue;
                    }
                    break;
                }
            }

            if (!seenDigit) return 0.0;

            string token = sb.ToString();
            if (seenExp && !seenExpDigit)
            {
                int expPos = token.IndexOf('E');
                if (expPos > 0) token = token.Substring(0, expPos);
            }

            return double.TryParse(token, NumberStyles.Float, Inv, out double result) ? result : 0.0;
        }

        // -----------------------------------------------------------------
        // 1-based String helpers (Mid, Left, Right, InStr, Len, Space, StrDup)
        // -----------------------------------------------------------------

        public static int Len(string s) => s?.Length ?? 0;

        public static string Mid(string s, int start1)
        {
            if (string.IsNullOrEmpty(s) || start1 <= 0)
            {
                if (start1 <= 0) throw new ArgumentOutOfRangeException(nameof(start1));
                return string.Empty;
            }
            if (start1 > s.Length) return string.Empty;
            return s.Substring(start1 - 1);
        }

        public static string Mid(string s, int start1, int length)
        {
            if (start1 <= 0) throw new ArgumentOutOfRangeException(nameof(start1));
            if (length < 0) throw new ArgumentOutOfRangeException(nameof(length));
            if (string.IsNullOrEmpty(s) || length == 0 || start1 > s.Length) return string.Empty;
            int idx = start1 - 1;
            int count = Math.Min(length, s.Length - idx);
            return s.Substring(idx, count);
        }

        public static string Left(string s, int length)
        {
            if (length < 0) throw new ArgumentOutOfRangeException(nameof(length));
            if (string.IsNullOrEmpty(s) || length == 0) return string.Empty;
            return length >= s.Length ? s : s.Substring(0, length);
        }

        public static string Right(string s, int length)
        {
            if (length < 0) throw new ArgumentOutOfRangeException(nameof(length));
            if (string.IsNullOrEmpty(s) || length == 0) return string.Empty;
            return length >= s.Length ? s : s.Substring(s.Length - length, length);
        }

        public static int InStr(string text, string find)
            => InStr(1, text, find, StringComparison.Ordinal);

        public static int InStr(int start1, string text, string find, StringComparison comparison = StringComparison.Ordinal)
        {
            if (start1 <= 0) throw new ArgumentOutOfRangeException(nameof(start1));
            if (string.IsNullOrEmpty(text) || start1 > text.Length) return 0;
            if (string.IsNullOrEmpty(find)) return start1;
            int idx = text.IndexOf(find, start1 - 1, comparison);
            return idx < 0 ? 0 : idx + 1;
        }

        public static string Trim(string s) => (s ?? string.Empty).Trim();
        public static string LTrim(string s) => (s ?? string.Empty).TrimStart();
        public static string RTrim(string s) => (s ?? string.Empty).TrimEnd();
        public static string UCase(string s) => (s ?? string.Empty).ToUpperInvariant();
        public static string LCase(string s) => (s ?? string.Empty).ToLowerInvariant();
        public static string Space(int count) => count <= 0 ? string.Empty : new string(' ', count);
        public static string StrDup(int count, char ch) => count <= 0 ? string.Empty : new string(ch, count);

        public static string StrDup(int count, string s)
        {
            if (count <= 0 || string.IsNullOrEmpty(s)) return string.Empty;
            return new string(s[0], count);
        }

        public static string VbReplace(string expression, string find, string replaceWith, int start1 = 1, int count = -1)
        {
            if (string.IsNullOrEmpty(expression)) return string.Empty;
            if (string.IsNullOrEmpty(find)) return start1 <= 1 ? expression : Mid(expression, start1);
            if (start1 < 1) start1 = 1;
            if (start1 > expression.Length) return string.Empty;

            string sub = expression.Substring(start1 - 1);
            if (count < 0)
                return sub.Replace(find, replaceWith ?? string.Empty);

            var sb = new StringBuilder(sub.Length);
            int pos = 0;
            int done = 0;
            while (done < count)
            {
                int found = sub.IndexOf(find, pos, StringComparison.Ordinal);
                if (found < 0) break;
                sb.Append(sub, pos, found - pos);
                sb.Append(replaceWith ?? string.Empty);
                pos = found + find.Length;
                done++;
            }
            sb.Append(sub, pos, sub.Length - pos);
            return sb.ToString();
        }

        public static string Chr(int charCode) => ((char)charCode).ToString();

        public static int Asc(string s) => string.IsNullOrEmpty(s) ? 0 : (int)s[0];

        // -----------------------------------------------------------------
        // Choose, Format, Dates
        // -----------------------------------------------------------------

        /// <summary>1-based VB Choose selector. Returns default(T) if index is out of 1..choices.Length.</summary>
        public static T Choose<T>(int index, params T[] choices)
        {
            if (choices == null || index < 1 || index > choices.Length) return default;
            return choices[index - 1];
        }

        public static T Choose<T>(double index, params T[] choices)
            => Choose(VbCInt(index), choices);

        public static string Format(double value, string pattern)
            => value.ToString(pattern, Inv);

        public static string Format(int value, string pattern)
            => value.ToString(pattern, Inv);

        /// <summary>VB DateSerial: supports out-of-range months/days (e.g. month 13, day 0).</summary>
        public static DateTime DateSerial(int year, int month, int day)
            => new DateTime(year, 1, 1).AddMonths(month - 1).AddDays(day - 1);

        /// <summary>VB DateDiff("d", d1, d2): positive if d2 is later than d1.</summary>
        public static long DateDiffDays(DateTime d1, DateTime d2)
            => (long)(d2.Date - d1.Date).TotalDays;

        /// <summary>VB Weekday(dt): Sunday = 1 .. Saturday = 7.</summary>
        public static int Weekday(DateTime dt) => (int)dt.DayOfWeek + 1;
    }
}
