using System.Globalization;

namespace InsuCore.Shared.Utils
{
    public static class CurrencyFormatter
    {
        public static string FormatToMznTailSymbol(decimal amount)
        {
            // Use Mozambican Portuguese number formatting
            var culture = new CultureInfo("pt-MZ");

            // Format number as currency without symbol
            string formattedNumber = amount.ToString("N2", culture);

            // Append " MT" (non-breaking space is optional)
            return $"{formattedNumber} MT";
        }
    }
}
