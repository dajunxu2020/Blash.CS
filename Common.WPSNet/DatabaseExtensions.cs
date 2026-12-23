using System.Data;
using System.Diagnostics;

namespace WPSNET.Common
{
    public static class DatabaseExtensions
    {
        public static T Value<T>(this DataRow row, string columnName, T defaultValue)
        {
            if (row == null) return defaultValue;

            if (row.IsNull(columnName)) return defaultValue;

            T? retVal = defaultValue;

            if (typeof(T).IsEnum)
            {
                try
                {

                    int val = Convert.ToInt32(row[columnName]);
                    retVal = (T)Enum.ToObject(typeof(T), val);
                }
                catch (Exception e)
                {
                    Debug.Print($"{e.Message}");
                }
            }
            else
            {
                retVal = row.Field<T>(columnName);
            }

            if (retVal == null)
            {
                return defaultValue;
            }
            else
            {
                return retVal;
            }
        }

        public static string GetString(this DataRow row, string columnName)
        {
            if (row == null) return string.Empty;
            string? value = row.Field<string>(columnName);
            return value ?? string.Empty;
        }

        public static int GetInt(this DataRow row, string columnName)
        {
            if (row == null) return 0;
            if (row.IsNull(columnName)) { return 0; }
            int val = Convert.ToInt32(row[columnName]);
            return val;
        }

        public static bool GetBool(this DataRow row, string columnName)
        {
            if (row == null) return false;
            bool val = Convert.ToBoolean(row[columnName]);
            return val;
        }

        public static decimal GetDecimal(this DataRow row, string columnName)
        {
            if (row == null || row[columnName] == DBNull.Value) return 0;
            return Convert.ToDecimal(row[columnName]);
        }

        public static float GetFloat(this DataRow row, string columnName)
        {
            if (row == null || row[columnName] == DBNull.Value) return 0;
            return Convert.ToSingle(row[columnName]);
        }

        public static double GetDouble(this DataRow row, string columnName)
        {
            if (row == null || row[columnName] == DBNull.Value) return 0;
            return Convert.ToDouble(row[columnName]);
        }

        public static DateTime GetDate(this DataRow row, string columnName)
        {
            if (row == null || row[columnName] == DBNull.Value) return default(DateTime);
            return Convert.ToDateTime(row[columnName]);
        }

        public static DateTime GetTime(this DataRow row, string columnName)
        {
            if (row == null || row[columnName] == DBNull.Value) return DateTime.Now;
            return Convert.ToDateTime(row[columnName]);
        }
    }
}