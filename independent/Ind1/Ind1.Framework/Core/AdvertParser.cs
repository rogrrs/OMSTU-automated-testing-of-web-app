using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Globalization;

namespace Ind1.Framework.Core
{
    /// <summary>
    /// Parses the three text blocks of a drom.ru listing card:
    ///   title   - "Toyota Camry, 2019"
    ///   details - "2.5 л (181 л.с.),бензин,АКПП,передний,150 000 км"
    ///   price   - "299 999₽"
    /// </summary>
    public static class AdvertParser
    {
        private static readonly Regex TitleRegex = new Regex(
            @"^(?<brand>\S+)\s+(?<model>.+),\s*(?<year>\d{4})\s*$",
            RegexOptions.Compiled);

        private static readonly Regex AdvertPageTitleRegex = new Regex(
            @"^Продажа\s+(?<brand>\S+)\s+(?<model>.+?),\s*(?<year>\d{4})\s+год",
            RegexOptions.Compiled);

        private static readonly Regex VolumeRegex = new Regex(
            @"^(?<volume>[\d.]+)\s*л",
            RegexOptions.Compiled);

        private static readonly Regex PowerRegex = new Regex(
            @"\((?<power>\d+)\s*л\.с\.\)",
            RegexOptions.Compiled);

        private static readonly Regex MileageRegex = new Regex(
            @"^(?<number>[\d\s\u00A0]+)(?<thousands>тыс\.)?\s*км$",
            RegexOptions.Compiled);

        /// <summary>Builds a CarAdvert from the three card texts.</summary>
        public static CarAdvert Parse(string titleLine, string detailsLine, string priceLine)
        {
            var advert = new CarAdvert
            {
                Price = PriceParser.Parse(priceLine)
            };
            ParseTitle(advert, titleLine);
            ParseDetails(advert, detailsLine);
            return advert;
        }

        private static void ParseTitle(CarAdvert advert, string titleLine)
        {
            if (string.IsNullOrWhiteSpace(titleLine))
            {
                return;
            }
            string title = titleLine.Trim();
            if (title.StartsWith("Продажа"))
            {
                Match pageMatch = AdvertPageTitleRegex.Match(title);
                if (pageMatch.Success)
                {
                    advert.Brand = pageMatch.Groups["brand"].Value;
                    advert.Model = pageMatch.Groups["model"].Value.Trim();
                    advert.Year = int.Parse(pageMatch.Groups["year"].Value, CultureInfo.InvariantCulture);
                    return;
                }
            }
            Match match = TitleRegex.Match(title);
            if (!match.Success)
            {
                return;
            }
            advert.Brand = match.Groups["brand"].Value;
            advert.Model = match.Groups["model"].Value.Trim();
            advert.Year = int.Parse(match.Groups["year"].Value, CultureInfo.InvariantCulture);
        }

        private static void ParseDetails(CarAdvert advert, string detailsLine)
        {
            if (string.IsNullOrWhiteSpace(detailsLine))
            {
                return;
            }

            Match volume = VolumeRegex.Match(detailsLine);
            if (volume.Success)
            {
                advert.EngineVolume = double.Parse(
                    volume.Groups["volume"].Value, CultureInfo.InvariantCulture);
            }

            Match power = PowerRegex.Match(detailsLine);
            if (power.Success)
            {
                advert.Power = int.Parse(power.Groups["power"].Value, CultureInfo.InvariantCulture);
            }

            // The details line is comma separated: "2.5 л (181 л.с.),бензин,АКПП,передний,150 000 км"
            string[] parts = detailsLine.Split(',');
            if (parts.Length >= 2)
            {
                advert.Fuel = parts[1].Trim();
            }
            if (parts.Length >= 3)
            {
                advert.Gearbox = parts[2].Trim();
            }
            if (parts.Length >= 4)
            {
                advert.Drive = parts[3].Trim();
            }
            if (parts.Length >= 5)
            {
                advert.MileageKm = ParseMileage(parts[4].Trim());
            }
        }

        /// <summary>Parses "230 000 км" and "150 тыс. км" into kilometres.</summary>
        public static int? ParseMileage(string mileageText)
        {
            if (string.IsNullOrWhiteSpace(mileageText))
            {
                return null;
            }
            Match match = MileageRegex.Match(mileageText.Trim());
            if (!match.Success)
            {
                return null;
            }
            string number = match.Groups["number"].Value
                .Replace("\u00A0", string.Empty)
                .Replace(" ", string.Empty);
            int value = int.Parse(number, CultureInfo.InvariantCulture);
            return match.Groups["thousands"].Success ? value * 1000 : value;
        }
    }
}
