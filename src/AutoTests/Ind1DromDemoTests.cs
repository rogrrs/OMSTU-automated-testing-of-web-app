using System;
using NUnit.Framework;
using OpenQA.Selenium;
using Ind1.Framework.Core;
using Ind1.Framework.Pages;

namespace AutoTests
{
    /// <summary>
    /// Ind1 (variant 9, drom.ru): five browser scenarios against the live site.
    /// The five independent unit tests run without a browser in Ind1.Tests.
    /// </summary>
    [TestFixture]
    public class Ind1DromDemoTests : BaseTest
    {
        // Give viewers one second to see each page; no delay in headless mode.
        private static void PauseForViewing(int milliseconds = 1000)
        {
            if (Environment.GetEnvironmentVariable("AUTO_TESTS_HEADLESS") != "1")
                System.Threading.Thread.Sleep(milliseconds);
        }

        private void ShowFirstAdvert()
        {
            if (Environment.GetEnvironmentVariable("AUTO_TESTS_HEADLESS") == "1") return;
            IWebElement card = WaitVisible(By.CssSelector("[data-ftid='bulls-list_bull']"));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", card);
            PauseForViewing(2000);
        }

        // Demo 1. DromUrlBuilder + SearchResultsPage + AdvertParser:
        // the built URL opens the real catalog and the first card is parsed.
        [Test]
        public void Demo1_SearchUrlOpensRealCatalog()
        {
            var query = new SearchQuery { Brand = "Toyota", Model = "Camry" };
            string url = DromUrlBuilder.BuildSearchUrl(query);
            Assert.AreEqual("https://auto.drom.ru/toyota/camry/", url);

            driver.Navigate().GoToUrl(url);
            PauseForViewing();
            IWebElement h1 = WaitVisible(By.TagName("h1"));
            StringAssert.Contains("Toyota Camry", h1.Text);

            var results = new SearchResultsPage(driver);
            var adverts = results.GetAdverts();
            Assert.Greater(adverts.Count, 0, "the catalog must show advert cards");

            CarAdvert first = adverts[0];
            Assert.AreEqual("Toyota", first.Brand);
            StringAssert.Contains("Camry", first.Model);
            Assert.IsNotNull(first.Year, "the card must contain the year");
            Assert.IsNotNull(first.Price, "the card must contain the price");
            Assert.Greater(first.Price.Value, 0);
        }

        // Demo 2. Open the first card and compare it with the advert page.
        [Test]
        public void Demo2_AdvertPageShowsCarData()
        {
            var query = new SearchQuery { Brand = "Toyota", Model = "Camry" };
            driver.Navigate().GoToUrl(DromUrlBuilder.BuildSearchUrl(query));
            PauseForViewing();

            var results = new SearchResultsPage(driver);
            var adverts = results.GetAdverts();
            Assert.Greater(adverts.Count, 0, "the catalog must show advert cards");
            CarAdvert card = adverts[0];
            Assert.IsNotNull(card.Year, "the card must contain the year");
            Assert.IsNotNull(card.Price, "the card must contain the price");

            results.OpenFirstAdvert();
            PauseForViewing();
            CarAdvert car = new AdvertPage(driver).GetCar();
            Assert.AreEqual(card.Brand, car.Brand, "the brand should match the card");
            Assert.AreEqual(card.Model, car.Model, "the model should match the card");
            Assert.AreEqual(card.Year, car.Year, "the year should match the card");
            Assert.AreEqual(card.Price, car.Price, "the price should match the card");
        }

        // Demo 3. A year-filtered catalog contains adverts from the requested year.
        [Test]
        public void Demo3_YearFilterReturnsMatchingCars()
        {
            var query = new SearchQuery { Brand = "Toyota", Model = "Camry", Year = 2019 };
            string url = DromUrlBuilder.BuildSearchUrl(query);
            StringAssert.Contains("/year-2019/", url);
            driver.Navigate().GoToUrl(url);
            PauseForViewing();

            var results = new SearchResultsPage(driver).GetAdverts();
            Assert.Greater(results.Count, 0, "the year-filtered catalog must contain adverts");
            for (int i = 0; i < Math.Min(results.Count, 5); i++)
            {
                Assert.AreEqual("Toyota", results[i].Brand, "unexpected brand in card " + (i + 1));
                StringAssert.Contains("Camry", results[i].Model);
                Assert.AreEqual(2019, results[i].Year, "unexpected year in card " + (i + 1));
            }
        }

        // Demo 4. A price-filtered catalog returns prices within the requested range.
        [Test]
        public void Demo4_PriceFilterReturnsMatchingCars()
        {
            const int minimum = 500000;
            const int maximum = 6000000;
            var query = new SearchQuery { Brand = "Toyota", Model = "Camry", PriceFrom = minimum, PriceTo = maximum };
            string url = DromUrlBuilder.BuildSearchUrl(query);
            StringAssert.Contains("minprice=500000", url);
            StringAssert.Contains("maxprice=6000000", url);
            driver.Navigate().GoToUrl(url);
            PauseForViewing();

            var results = new SearchResultsPage(driver).GetAdverts();
            Assert.Greater(results.Count, 0, "the price-filtered catalog must contain adverts");
            for (int i = 0; i < Math.Min(results.Count, 5); i++)
            {
                Assert.IsNotNull(results[i].Price, "missing price in card " + (i + 1));
                Assert.That(results[i].Price.Value, Is.InRange(minimum, maximum), "unexpected price in card " + (i + 1));
            }
        }

        // Demo 5. Open page two and return to the original catalog with browser Back.
        [Test]
        public void Demo5_SecondPageShowsDifferentAdvert()
        {
            var query = new SearchQuery { Brand = "Toyota", Model = "Camry" };
            driver.Navigate().GoToUrl(DromUrlBuilder.BuildSearchUrl(query));
            PauseForViewing();

            var results = new SearchResultsPage(driver);
            string firstPageUrl = driver.Url;
            string firstPageAdvert = results.GetFirstAdvertUrl();
            Assert.IsNotEmpty(firstPageAdvert);
            ShowFirstAdvert();
            results.GoToPage(2);
            PauseForViewing();
            StringAssert.Contains("/page2/", driver.Url);
            string secondPageAdvert = results.GetFirstAdvertUrl();
            Assert.IsNotEmpty(secondPageAdvert);
            Assert.AreNotEqual(firstPageAdvert, secondPageAdvert, "pagination must change the first advert");
            ShowFirstAdvert();

            driver.Navigate().Back();
            PauseForViewing();
            Assert.AreEqual(firstPageUrl, driver.Url, "Back should return to the original catalog");
            Assert.Greater(results.GetAdverts().Count, 0, "the original catalog must show adverts");
            ShowFirstAdvert();
        }
    }
}
