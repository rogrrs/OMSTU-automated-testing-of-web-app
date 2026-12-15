using OpenQA.Selenium;
using Ind1.Framework.Core;

namespace Ind1.Framework.Pages
{
    /// <summary>
    /// Single advert page of drom.ru. The title goes to the h1 with the
    /// data-ftid="page-title" markup ("Продажа Toyota Camry, 2026 год в Москве"),
    /// the price - to data-ftid="bulletin-price".
    /// </summary>
    public class AdvertPage : BasePage
    {
        private static readonly By Title = By.CssSelector("[data-ftid='page-title']");
        private static readonly By Price = By.CssSelector("[data-ftid='bulletin-price']");

        public AdvertPage(IWebDriver driver) : base(driver)
        {
        }

        public override string Url
        {
            get { return DromUrlBuilder.BaseUrl + "/"; }
        }

        /// <summary>Price in roubles, or null when the site shows no price.</summary>
        public int? GetPrice()
        {
            return PriceParser.Parse(GetText(Price));
        }

        /// <summary>Parsed car parameters of the advert (title + price).</summary>
        public CarAdvert GetCar()
        {
            return AdvertParser.Parse(GetText(Title), string.Empty, GetText(Price));
        }
    }
}
