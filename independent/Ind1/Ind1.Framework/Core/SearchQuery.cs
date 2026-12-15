using System;

namespace Ind1.Framework.Core
{
    /// <summary>Gearbox codes used by drom.ru in search URLs (?transmission=N).</summary>
    public enum Transmission
    {
        Manual = 1,
        Auto = 2,
        Cvt = 3
    }

    /// <summary>
    /// Search parameters for the drom.ru car catalog (auto.drom.ru).
    /// City is the URL slug of the region (for example "moscow", "novosibirsk").
    /// </summary>
    public class SearchQuery
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public string City { get; set; }
        public int? Year { get; set; }
        public int? PriceFrom { get; set; }
        public int? PriceTo { get; set; }
        public Transmission? Transmission { get; set; }

        /// <summary>
        /// Normalizes the query: empty names become null, an inverted price range
        /// is swapped, negative prices and years outside 1900..2100 are rejected.
        /// </summary>
        public void Normalize()
        {
            Brand = TrimToNull(Brand);
            Model = TrimToNull(Model);
            City = TrimToNull(City);

            if (PriceFrom != null && PriceFrom < 0)
            {
                throw new ArgumentOutOfRangeException("PriceFrom", "Price cannot be negative.");
            }
            if (PriceTo != null && PriceTo < 0)
            {
                throw new ArgumentOutOfRangeException("PriceTo", "Price cannot be negative.");
            }
            if (PriceFrom != null && PriceTo != null && PriceFrom > PriceTo)
            {
                int? tmp = PriceFrom;
                PriceFrom = PriceTo;
                PriceTo = tmp;
            }

            if (Year != null && (Year < 1900 || Year > 2100))
            {
                throw new ArgumentOutOfRangeException("Year", "Year must be between 1900 and 2100.");
            }
        }

        private static string TrimToNull(string value)
        {
            if (value == null)
            {
                return null;
            }
            string trimmed = value.Trim();
            return trimmed.Length == 0 ? null : trimmed;
        }
    }
}
