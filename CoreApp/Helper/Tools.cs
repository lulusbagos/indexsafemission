using System.Globalization;

namespace CoreApp.Helper
{
    public class Tools
    {
        public static string CapitalizeWords(string input)
        {
            // Menggunakan CultureInfo untuk mengkapitalisasi kata dengan benar
            TextInfo textInfo = new CultureInfo("id-ID", false).TextInfo;
            return textInfo.ToTitleCase(input.ToLower());
        }

        public static DateTime GetFirstDateOfMonth(int? year = null, int? month = null)
        {
            var now = DateTime.Now;
            int y = year ?? now.Year;
            int m = month ?? now.Month;
            return new DateTime(y, m, 1);
        }

        public static DateTime GetLastDateOfMonth(int? year = null, int? month = null)
        {
            var firstDay = GetFirstDateOfMonth(year, month);
            return firstDay.AddMonths(1).AddDays(-1);
        }
    }
}
