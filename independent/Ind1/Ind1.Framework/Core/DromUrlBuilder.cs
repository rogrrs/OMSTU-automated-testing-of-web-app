using System;
using System.Text;

namespace Ind1.Framework.Core
{
    /// <summary>
    /// Builds drom.ru catalog URLs. The formats follow the real site:
    ///   https://auto.drom.ru/{city}/{brand}/{model}/year-2019/?minprice=..&amp;maxprice=..&amp;transmission=2
    ///   - region slug goes first (https://auto.drom.ru/moscow/toyota/camry/),
    ///   - the exact year is a path segment (https://auto.drom.ru/toyota/camry/year-2008/),
    ///   - price range and gearbox are query parameters (?minprice=1000000&amp;maxprice=2000000,
    ///     ?transmission=1|2|3 - manual, automatic, cvt).
    /// </summary>
    public static class DromUrlBuilder
    {
        public const string BaseUrl = "https://auto.drom.ru";

        public static string BuildSearchUrl(SearchQuery query)
        {
            if (query == null)
            {
                throw new ArgumentNullException("query");
            }

            query.Normalize();

            if (query.Brand == null)
            {
                return BaseUrl + "/"; // the whole car catalog
            }

            var url = new StringBuilder(BaseUrl);
            if (query.City != null)
            {
                url.Append('/').Append(Slug(query.City));
            }
            url.Append('/').Append(Slug(query.Brand));
            if (query.Model != null)
            {
                url.Append('/').Append(Slug(query.Model));
            }
            if (query.Year != null)
            {
                url.Append("/year-").Append(query.Year.Value);
            }
            url.Append('/');

            var parameters = new StringBuilder();
            AppendParameter(parameters, "minprice", query.PriceFrom);
            AppendParameter(parameters, "maxprice", query.PriceTo);
            AppendParameter(parameters, "transmission",
                query.Transmission == null ? (int?)null : (int)query.Transmission.Value);
            if (parameters.Length > 0)
            {
                url.Append('?').Append(parameters);
            }
            return url.ToString();
        }

        /// <summary>drom.ru style slug: lower case, spaces become underscores.</summary>
        public static string Slug(string value)
        {
            return value.Trim().ToLowerInvariant().Replace(' ', '_');
        }

        private static void AppendParameter(StringBuilder parameters, string name, int? value)
        {
            if (value == null)
            {
                return;
            }
            if (parameters.Length > 0)
            {
                parameters.Append('&');
            }
            parameters.Append(name).Append('=').Append(value.Value);
        }
    }
}
