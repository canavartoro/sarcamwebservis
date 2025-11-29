using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace SarcamWebService.Helpers
{
    public class StringUtil
    {
        public const string DECIMAL_STRING_FORMAT = "0.#####";

        public static decimal ToDecimal(object value)
        {
            if (value == null) return 0M;

            if (value == DBNull.Value) return 0M;

            return ToDecimal(value.ToString());
        }

        public static decimal ToDecimal(string value)
        {
            if (string.IsNullOrEmpty(value)) return 0M;

            value = value.Replace(",", ".");

            value = Regex.Replace(value, @"[^0-9.-]", string.Empty, RegexOptions.Compiled);

            return Convert.ToDecimal(value, CultureInfo.GetCultureInfo("en-US"));
        }

        public static int ToInteger(string value)
        {
            if (string.IsNullOrEmpty(value)) return 0;

            value = Regex.Replace(value, @"[^0-9-]", string.Empty, RegexOptions.Compiled);

            return Convert.ToInt32(value, CultureInfo.GetCultureInfo("en-US"));
        }

        public static int ToInteger(object value)
        {
            if (value == null) return 0;

            if (value == DBNull.Value) return 0;

            return ToInteger(value.ToString());
        }

        public static DateTime ToDatetime(string value)
        {
            if (string.IsNullOrEmpty(value)) return DateTime.MinValue;

            try
            {
                return Convert.ToDateTime(value, CultureInfo.GetCultureInfo("tr-TR"));
            }
            catch (Exception exc)
            {
                Logger.E(exc);
            }

            return DateTime.MinValue;
        }

        public static string DecimalToString(decimal value)
        {
            return value.ToString().Replace(".", ",");
        }

        //public static decimal ToDecimal(object value)
        //{
        //    if (value == null) return 0M;

        //    if (value == DBNull.Value) return 0M;

        //    return ToDecimal(value.ToString());
        //}

        //public static decimal ToDecimal(string value)
        //{
        //    if (string.IsNullOrEmpty(value)) return 0M;

        //    value = value.Replace(",", ".");

        //    value = Regex.Replace(value, @"[^0-9.-]", string.Empty, RegexOptions.Compiled);

        //    return Convert.ToDecimal(value, CultureInfo.GetCultureInfo("en-US"));
        //}

        //public static int ToInteger(string value)
        //{
        //    if (string.IsNullOrEmpty(value)) return 0;

        //    value = Regex.Replace(value, @"[^0-9-]", string.Empty, RegexOptions.Compiled);

        //    return Convert.ToInt32(value, CultureInfo.GetCultureInfo("en-US"));
        //}
    }
}