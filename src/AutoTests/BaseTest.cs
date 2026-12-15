using System;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace AutoTests
{
    /// <summary>
    /// Base class for all lab tests: starts Chrome before each test and closes it after.
    /// Setup/TearDown pattern is taken from the course Example2 project.
    /// Helpers use explicit waits (WebDriverWait + ExpectedConditions) as in README.cs.
    /// </summary>
    public abstract class BaseTest
    {
        protected IWebDriver driver;
        protected WebDriverWait wait;

        [SetUp]
        public void Setup()
        {
            var options = new ChromeOptions();
            options.AddArguments("--start-maximized");
            options.AddArguments("--lang=en-US");

            // Optional: point to a non-standard Chrome binary
            var chromeBin = Environment.GetEnvironmentVariable("AUTO_TESTS_CHROME_BIN");
            if (!string.IsNullOrEmpty(chromeBin))
            {
                options.BinaryLocation = chromeBin;
            }

            // Set AUTO_TESTS_HEADLESS=1 to run without a visible browser window
            // (used for automated checks; you can use it too).
            if (Environment.GetEnvironmentVariable("AUTO_TESTS_HEADLESS") == "1")
            {
                options.AddArguments("--headless=new", "--no-sandbox", "--disable-gpu", "--window-size=1920,1080");
            }

            driver = new ChromeDriver(options);
            driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(45);
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
        }

        [TearDown]
        public void TearDown()
        {
            if (driver != null)
            {
                // Report mode captures the actual last browser state before teardown.
                // A screenshot failure must never change the test result.
                string directory = Environment.GetEnvironmentVariable("AUTO_TESTS_REPORT_SCREENSHOTS");
                if (!string.IsNullOrWhiteSpace(directory) && driver is ITakesScreenshot screenshotDriver)
                {
                    try
                    {
                        System.IO.Directory.CreateDirectory(directory);
                        string name = TestContext.CurrentContext.Test.Name;
                        foreach (char invalid in System.IO.Path.GetInvalidFileNameChars())
                            name = name.Replace(invalid, '_');
                        string path = System.IO.Path.Combine(directory, name + ".png");
                        screenshotDriver.GetScreenshot().SaveAsFile(path);
                        TestContext.AddTestAttachment(path, "Browser state at the end of the test");
                    }
                    catch (Exception ex)
                    {
                        TestContext.Progress.WriteLine("Could not capture screenshot: " + ex.Message);
                    }
                }
                driver.Quit();
                driver = null;
            }
        }

        // ---------------------------------------------------------------- helpers

        protected IWebElement Find(By by)
        {
            return driver.FindElement(by);
        }

        /// <summary>Waits until the element is visible and returns it.</summary>
        protected IWebElement WaitVisible(By by)
        {
            return wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(by));
        }

        /// <summary>Waits until the element is clickable and returns it.</summary>
        protected IWebElement WaitClickable(By by)
        {
            return wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementToBeClickable(by));
        }

        /// <summary>Scrolls the element into view and clicks it (JS click as a fallback).</summary>
        protected void Click(By by)
        {
            IWebElement el = WaitClickable(by);
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", el);
            try
            {
                el.Click();
            }
            catch (WebDriverException)
            {
                // an overlay/ad intercepted the click - click via JavaScript
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", el);
            }
        }

        /// <summary>Clears the field and types the text.</summary>
        protected void Type(By by, string text)
        {
            IWebElement el = WaitVisible(by);
            el.Clear();
            el.SendKeys(text);
        }

        /// <summary>Step 1 of every lab task: open https://demoqa.com/.</summary>
        protected void OpenDemoQa()
        {
            driver.Url = "https://demoqa.com/";
            WaitVisible(By.XPath("//h5[text()='Elements']"));
        }
    }
}
