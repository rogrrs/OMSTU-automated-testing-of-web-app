using System;
using NUnit.Framework;
using Ind1.Framework.Core;

namespace Ind1.Tests
{
    /// <summary>
    /// Ind1 (variant 9, drom.ru) - "writing a fragment of an automation framework".
    /// Ind1.Framework is the framework fragment (core logic + page objects), and
    /// these are its 5 module (unit) tests. They check the pure logic of the
    /// framework - price parsing, advert parsing and search URL building - and
    /// run without a browser.
    /// </summary>
    [TestFixture]
    public class Ind1UnitTests
    {
        // Test 1. Price parsing: "299 999₽", "1 234 000 руб.", no price.
        [Test]
        public void Test1_PriceParser_ParsesDromPrices()
        {
            // prices the site shows: regular / non-breaking spaces, ruble sign
            Assert.AreEqual(299999, PriceParser.Parse("299 999₽"));
            Assert.AreEqual(1234000, PriceParser.Parse("1\u00A0234\u00A0000 ₽"));
            Assert.AreEqual(45000, PriceParser.Parse("45 000 руб."));

            // no price - the site shows an empty cell or "По запросу"
            Assert.IsNull(PriceParser.Parse(""));
            Assert.IsNull(PriceParser.Parse("   "));
            Assert.IsNull(PriceParser.Parse("По запросу"));
        }

        // Test 2. Advert details line:
        // "2.5 л (181 л.с.),бензин,АКПП,передний,150 000 км".
        [Test]
        public void Test2_AdvertParser_ParsesDetailsLine()
        {
            CarAdvert car = AdvertParser.Parse(
                "Toyota Camry, 2019",
                "2.5 л (181 л.с.),бензин,АКПП,передний,150 000 км",
                "2 100 000 ₽");

            Assert.AreEqual(2.5, car.EngineVolume.Value);
            Assert.AreEqual(181, car.Power.Value);
            Assert.AreEqual("бензин", car.Fuel);
            Assert.AreEqual("АКПП", car.Gearbox);
            Assert.AreEqual("передний", car.Drive);
            Assert.AreEqual(150000, car.MileageKm.Value);
            Assert.AreEqual(2100000, car.Price.Value);

            // a real card from auto.drom.ru
            CarAdvert real = AdvertParser.Parse(
                "Toyota Camry, 2018",
                "1.8 л (125 л.с.),бензин,АКПП,передний,230 000 км",
                "299 999₽");
            Assert.AreEqual(125, real.Power.Value);
            Assert.AreEqual(230000, real.MileageKm.Value);
            Assert.AreEqual(299999, real.Price.Value);

            // the short mileage form "150 тыс. км" means 150 000 km
            Assert.AreEqual(150000, AdvertParser.ParseMileage("150 тыс. км"));
            Assert.AreEqual(230000, AdvertParser.ParseMileage("230 000 км"));
        }

        // Test 3. Advert title line: brand, model and year.
        [Test]
        public void Test3_AdvertParser_ParsesTitleLine()
        {
            CarAdvert car = AdvertParser.Parse("Toyota Camry, 2019", "", "");
            Assert.AreEqual("Toyota", car.Brand);
            Assert.AreEqual("Camry", car.Model);
            Assert.AreEqual(2019, car.Year.Value);

            // a hyphenated brand
            CarAdvert benz = AdvertParser.Parse("Mercedes-Benz E-Класс, 2015", "", "");
            Assert.AreEqual("Mercedes-Benz", benz.Brand);
            Assert.AreEqual("E-Класс", benz.Model);
            Assert.AreEqual(2015, benz.Year.Value);

            // a model of several words
            CarAdvert prado = AdvertParser.Parse("Toyota Land Cruiser Prado, 2018", "", "");
            Assert.AreEqual("Toyota", prado.Brand);
            Assert.AreEqual("Land Cruiser Prado", prado.Model);
            Assert.AreEqual(2018, prado.Year.Value);
        }

        // Test 4. Search URL of drom.ru for the full query.
        [Test]
        public void Test4_DromUrlBuilder_BuildsFullSearchUrl()
        {
            var query = new SearchQuery
            {
                City = "moscow",
                Brand = "Toyota",
                Model = "Camry",
                Year = 2019,
                PriceFrom = 1000000,
                PriceTo = 2000000,
                Transmission = Transmission.Auto
            };

            // region slug, brand, model, year segment, price range, gearbox code
            Assert.AreEqual(
                "https://auto.drom.ru/moscow/toyota/camry/year-2019/" +
                "?minprice=1000000&maxprice=2000000&transmission=2",
                DromUrlBuilder.BuildSearchUrl(query));
        }

        // Test 5. URL building: normalization of names and ranges.
        [Test]
        public void Test5_DromUrlBuilder_NormalizesRangesAndSlugs()
        {
            // an inverted price range is swapped
            var swapped = new SearchQuery { Brand = "BMW", PriceFrom = 3000000, PriceTo = 1000000 };
            Assert.AreEqual(
                "https://auto.drom.ru/bmw/?minprice=1000000&maxprice=3000000",
                DromUrlBuilder.BuildSearchUrl(swapped));

            // names become drom slugs: lower case, spaces to underscores
            var slug = new SearchQuery { Brand = "Toyota", Model = "Land Cruiser Prado" };
            Assert.AreEqual(
                "https://auto.drom.ru/toyota/land_cruiser_prado/",
                DromUrlBuilder.BuildSearchUrl(slug));

            // invalid values are rejected
            Assert.Throws<ArgumentOutOfRangeException>(delegate
            {
                DromUrlBuilder.BuildSearchUrl(new SearchQuery { Brand = "Toyota", PriceFrom = -1 });
            });
            Assert.Throws<ArgumentOutOfRangeException>(delegate
            {
                DromUrlBuilder.BuildSearchUrl(new SearchQuery { Brand = "Toyota", Year = 1800 });
            });
        }
    }
}
