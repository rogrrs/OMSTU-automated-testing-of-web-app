using System.Globalization;

namespace Ind1.Framework.Core
{
    /// <summary>
    /// Parses prices the way drom.ru shows them: "299 999&#x20BD;", "1 234 000 руб."
    /// (regular and non-breaking spaces), or no price at all ("По запросу").
    /// </summary>
    public static class PriceParser
    {
        /// <summary>Returns the price in roubles, or null when there is no price.</summary>
        public static int? Parse(string priceText)
        {
            if (string.IsNullOrWhiteSpace(priceText))
            {
                return null;
            }

            string digits = priceText
                .Replace("\u00A0", string.Empty) // non-breaking space
                .Replace(" ", string.Empty)
                .Replace("₽", string.Empty)
                .Replace("руб.", string.Empty)
                .Trim();

            if (digits.Length == 0)
            {
                return null;
            }

            int value;
            if (int.TryParse(digits, NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
            {
                return value;
            }
            return null; // "По запросу" and other texts mean "no price"
        }
    }
}
