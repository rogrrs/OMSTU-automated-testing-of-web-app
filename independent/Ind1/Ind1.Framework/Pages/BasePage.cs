using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace Ind1.Framework.Pages
{
    /// <summary>
    /// Base page of the automation framework fragment: wraps Selenium the way the
    /// course Example2 project does - explicit waits around every operation.
    /// </summary>
    public abstract class BasePage
    {
        protected readonly IWebDriver driver;
        protected readonly WebDriverWait wait;

        protected BasePage(IWebDriver driver, int timeoutSeconds = 15)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
        }

        public abstract string Url { get; }

        public void Open()
        {
            driver.Navigate().GoToUrl(Url);
            wait.Until(ExpectedConditions.ElementIsVisible(By.TagName("body")));
        }

        protected IWebElement WaitVisible(By by)
        {
            return wait.Until(ExpectedConditions.ElementIsVisible(by));
        }

        protected IWebElement WaitClickable(By by)
        {
            return wait.Until(ExpectedConditions.ElementToBeClickable(by));
        }

        protected void Click(By by)
        {
            WaitClickable(by).Click();
        }

        protected void Type(By by, string text)
        {
            IWebElement element = WaitVisible(by);
            element.Clear();
            element.SendKeys(text);
        }

        protected string GetText(By by)
        {
            return WaitVisible(by).Text;
        }

        protected void WaitUrlContains(string fragment)
        {
            wait.Until(d => d.Url.Contains(fragment));
        }
    }
}
