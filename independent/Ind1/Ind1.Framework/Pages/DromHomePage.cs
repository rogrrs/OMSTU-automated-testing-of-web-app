using OpenQA.Selenium;
using Ind1.Framework.Core;

namespace Ind1.Framework.Pages
{
    /// <summary>Home page of drom.ru: search and navigation to the car catalog.</summary>
    public class DromHomePage : BasePage
    {
        private static readonly By SearchInput = By.CssSelector("input[name='query']");
        private static readonly By SearchButton = By.CssSelector("button[type='submit']");

        public DromHomePage(IWebDriver driver) : base(driver)
        {
        }

        public override string Url
        {
            get { return "https://www.drom.ru/"; }
        }

        /// <summary>Opens the catalog page built from the search query (framework style).</summary>
        public void OpenCatalog(SearchQuery query)
        {
            driver.Navigate().GoToUrl(DromUrlBuilder.BuildSearchUrl(query));
            WaitVisible(By.TagName("h1"));
        }

        /// <summary>Types the text into the site search and presses Enter.</summary>
        public void Search(string text)
        {
            Type(SearchInput, text);
            SearchInput_Enter();
        }

        private void SearchInput_Enter()
        {
            driver.FindElement(SearchInput).SendKeys(Keys.Enter);
        }
    }
}
