using System.Collections.Generic;
using OpenQA.Selenium;
using Ind1.Framework.Core;

namespace Ind1.Framework.Pages
{
    /// <summary>
    /// Search results page (auto.drom.ru catalog). Listing cards are found by the
    /// real drom.ru data-ftid markup (bulls-list_bull, bull_title,
    /// component_inline-bull-description, bull_price) and parsed into CarAdvert
    /// objects by AdvertParser.
    /// </summary>
    public class SearchResultsPage : BasePage
    {
        private static readonly By AdvertCard = By.CssSelector("[data-ftid='bulls-list_bull']");
        private static readonly By AdvertTitle = By.CssSelector("[data-ftid='bull_title']");
        private static readonly By AdvertDetails = By.CssSelector("[data-ftid='component_inline-bull-description']");
        private static readonly By AdvertPrice = By.CssSelector("[data-ftid='bull_price']");

        public SearchResultsPage(IWebDriver driver) : base(driver)
        {
        }

        public override string Url
        {
            get { return DromUrlBuilder.BaseUrl + "/"; }
        }

        /// <summary>Parses all advert cards of the current page.</summary>
        public IReadOnlyList<CarAdvert> GetAdverts()
        {
            WaitVisible(AdvertCard);
            var result = new List<CarAdvert>();
            foreach (IWebElement card in driver.FindElements(AdvertCard))
            {
                result.Add(AdvertParser.Parse(
                    FindIn(card, AdvertTitle),
                    FindIn(card, AdvertDetails),
                    FindIn(card, AdvertPrice)));
            }
            return result;
        }

        /// <summary>URL of the first advert card of the page.</summary>
        public string GetFirstAdvertUrl()
        {
            IWebElement title = WaitVisible(AdvertCard).FindElement(AdvertTitle);
            return title.GetAttribute("href");
        }

        /// <summary>Clicks the first advert and switches to its tab if the site opens one.</summary>
        public void OpenFirstAdvert()
        {
            string originalWindow = driver.CurrentWindowHandle;
            string originalUrl = driver.Url;
            int windowCount = driver.WindowHandles.Count;
            WaitVisible(AdvertCard).FindElement(AdvertTitle).Click();
            wait.Until(d => d.WindowHandles.Count > windowCount || d.Url != originalUrl);
            if (driver.WindowHandles.Count > windowCount)
            {
                foreach (string handle in driver.WindowHandles)
                {
                    if (handle != originalWindow)
                    {
                        driver.SwitchTo().Window(handle);
                        break;
                    }
                }
            }
        }

        /// <summary>Opens the N-th page of the same search (drom.ru: /pageN/).</summary>
        public void GoToPage(int pageNumber)
        {
            string url = driver.Url.TrimEnd('/');
            if (url.Contains("/page"))
            {
                url = url.Substring(0, url.IndexOf("/page"));
            }
            driver.Navigate().GoToUrl(url + "/page" + pageNumber + "/");
            WaitVisible(AdvertCard);
        }

        private static string FindIn(IWebElement card, By by)
        {
            IWebElement element = card.FindElement(by);
            return element.Text;
        }
    }
}
