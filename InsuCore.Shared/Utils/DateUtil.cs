using System.Globalization;

namespace InsuCore.Shared.Utils
{
    public class DateUtil
    {


        public static string GetMonthName(DateTime date) {
            CultureInfo portuguese = new CultureInfo("pt-PT");

            string monthName = date.ToString("MMMM", portuguese);
            return monthName;

        }
        public static string FormatDateToPortuguese(DateTime date)
        {
            return date.ToString("dd 'de' MMMM 'de' yyyy", new CultureInfo("pt-PT"));
        }
    }
}
