using System;
using NUnit.Framework;
using OpenQA.Selenium;
using Ind1.Framework.Core;
using Ind1.Framework.Pages;

namespace AutoTests
{
    /// <summary>
    /// Ind1 (variant 9, drom.ru): browser demonstration of the framework fragment
    /// from Ind1.Framework working against the real site. These tests are a demo
    /// of the framework; the 5 required module (unit) tests live in
    /// independent/Ind1/Ind1.Tests/Ind1UnitTests.cs and run without a browser.
    /// </summary>
    [TestFixture]
    public class Ind1DromDemoTests : BaseTest
    {
        // Demo 1. DromUrlBuilder + SearchResultsPage + AdvertParser:
        // the built URL opens the real catalog and the first card is parsed.
        [Test]
        public void Demo1_SearchUrlOpensRealCatalog()
        {
            var query = new SearchQuery { Brand = "Toyota", Model = "Camry" };
            string url = DromUrlBuilder.BuildSearchUrl(query);
            Assert.AreEqual("https://auto.drom.ru/toyota/camry/", url);

            driver.Navigate().GoToUrl(url);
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

        // Demo 2. AdvertPage: the advert opens and its data is parsed.
        [Test]
        public void Demo2_AdvertPageShowsCarData()
        {
            var query = new SearchQuery { Brand = "Toyota", Model = "Camry" };
            driver.Navigate().GoToUrl(DromUrlBuilder.BuildSearchUrl(query));

            var results = new SearchResultsPage(driver);
            string advertUrl = results.GetFirstAdvertUrl();
            StringAssert.Contains(".html", advertUrl);

            driver.Navigate().GoToUrl(advertUrl);
            var advertPage = new AdvertPage(driver);
            CarAdvert car = advertPage.GetCar();
            Assert.AreEqual("Toyota", car.Brand);
            StringAssert.Contains("Camry", car.Model);
            Assert.IsNotNull(car.Year, "the advert must contain the year");
            Assert.IsNotNull(car.Price, "the advert must contain the price");
            Assert.Greater(car.Price.Value, 0);
        }
    }
}
