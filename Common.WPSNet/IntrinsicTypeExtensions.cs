namespace WPSNET.Common
{
    public static class IntrinsicTypeExtensions
    {

        private static string signedFmt<T>(T number, string fmt) where T : struct, IFormattable => number.ToString($"+{fmt};-{fmt}", null);

        public static string SignedFormat(this int number, string format) => signedFmt<int>(number, format);
        public static string SignedFormat(this float number, string format) => signedFmt<float>(number, format);
        public static string SignedFormat(this double number, string format) => signedFmt<double>(number, format);
        public static string SignedFormat(this decimal number, string format) => signedFmt<decimal>(number, format);

        public static string QuoteFormat(this decimal quote)
        {
            if (quote == 0m) return string.Empty;
            string s = quote.ToString("0.00");
            return s.Length < 5 ? s.PadLeft(5) : s;
        }

    }
}
