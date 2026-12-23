namespace WPSNET.Common
{
    public static class DateTimeExtensions
    {
        public static DateTime WBMGoodDate = new DateTime(1936, 12, 31);

        public static string ISO8601(this DateTime dt) =>
            dt < WBMGoodDate ? string.Empty : dt.ToString("yyyy-MM-dd");

        public static string ISO8601Ext(this DateTime dt) =>
            dt < WBMGoodDate ? string.Empty : dt.ToString("yyyy-MM-dd HH:mm:ss");

        public static string WBMDate(this DateTime dt) =>
            dt < WBMGoodDate ? string.Empty : dt.ToString("MMM d/yyyy");

        public static string Format(this DateTime dt, string? format = null) =>
            dt < WBMGoodDate ? string.Empty : dt.ToString(format ?? "MM/dd/yyyy");


        public static bool IsValid(this DateTime dt)
        {
            return dt > WBMGoodDate;
        }

        public static string SQLDateTime(this DateTime dt)
        {
            return dt.ToString("yyyy-MM-dd HH:mm:ss.fff");
        }

    }
}
