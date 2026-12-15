using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

namespace AutoTests
{
    /// <summary>Lab 6: tests 16-18 (Widgets: Date Picker, Slider, Tabs).</summary>
    [TestFixture]
    public class Lab6Tests : BaseTest
    {
        // Test 16. Widgets -> Date Picker
        // 1. Open https://demoqa.com/
        // 2. Go to 'Widgets'
        // 3. Choose 'Date Picker'
        // 4. In 'Select Date' choose 1 December 2023
        // 5. In 'Date And Time' choose 2 November 2022, 20:00
        [Test]
        public void Test16_DatePicker()
        {
            OpenDemoQa();
            Click(By.XPath("//h5[text()='Widgets']"));
            Click(By.XPath("//span[text()='Date Picker']"));

            // 4. 'Select Date': 1 December 2023 (month and year are drop downs here)
            Click(By.Id("datePickerMonthYearInput"));
            new SelectElement(Find(By.CssSelector(".react-datepicker__month-select"))).SelectByText("December");
            new SelectElement(Find(By.CssSelector(".react-datepicker__year-select"))).SelectByText("2023");
            Click(By.XPath(
                "//div[contains(@class,'react-datepicker__day--001')" +
                " and not(contains(@class,'outside'))]"));
            Assert.AreEqual("12/01/2023", Find(By.Id("datePickerMonthYearInput")).GetAttribute("value"));

            // 5. 'Date And Time': 2 November 2022, 20:00
            // (month and year are scroll drop downs here)
            Click(By.Id("dateAndTimePickerInput"));
            Click(By.CssSelector(".react-datepicker__month-read-view"));
            Click(By.XPath("//*[contains(@class,'month-option') and text()='November']"));
            Click(By.CssSelector(".react-datepicker__year-read-view"));
            Click(By.XPath("//*[contains(@class,'year-option') and text()='2022']"));
            Click(By.XPath(
                "//div[contains(@class,'react-datepicker__day--002')" +
                " and not(contains(@class,'outside'))]"));
            Click(By.XPath("//li[contains(@class,'time') and text()='20:00']"));
            string dateTimeValue = Find(By.Id("dateAndTimePickerInput")).GetAttribute("value");
            StringAssert.Contains("November 2, 2022", dateTimeValue);
            StringAssert.Contains("8:00 PM", dateTimeValue);
        }

        // Test 17. Widgets -> Slider
        // 1. Open https://demoqa.com/
        // 2. Go to 'Widgets'
        // 3. Choose 'Slider'
        // 4. Move the slider to 50
        // 5. Check that the box on the right shows 50
        [Test]
        public void Test17_Slider()
        {
            OpenDemoQa();
            Click(By.XPath("//h5[text()='Widgets']"));
            Click(By.XPath("//span[text()='Slider']"));

            // 4. move the slider to 50: Home (0) and 50 steps to the right
            IWebElement slider = Find(By.Id("slider"));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].focus();", slider);
            Actions move = new Actions(driver).SendKeys(Keys.Home);
            for (int i = 0; i < 50; i++)
            {
                move = move.SendKeys(Keys.ArrowRight);
            }
            move.Perform();

            // 5. the box on the right shows 50
            wait.Until(d => d.FindElement(By.Id("sliderValue")).GetAttribute("value") == "50");
            Assert.AreEqual("50", Find(By.Id("sliderValue")).GetAttribute("value"),
                "The value box on the right must show 50");
            Assert.AreEqual("50", Find(By.Id("slider")).GetAttribute("value"));
        }

        // Test 18. Widgets -> Tabs
        // 1. Open https://demoqa.com/
        // 2. Go to 'Widgets'
        // 3. Choose 'Tabs'
        // 4. Open the 'What' tab
        // 5. Check that it has text
        // 6. Open the 'Origin' tab
        // 7. Check that it has text
        // 8. Open the 'Use' tab
        // 9. Check that it has text
        // 10. Check that the 'More' tab is not available
        [Test]
        public void Test18_Tabs()
        {
            OpenDemoQa();
            Click(By.XPath("//h5[text()='Widgets']"));
            Click(By.XPath("//span[text()='Tabs']"));

            // 4-5. What
            Click(By.Id("demo-tab-what"));
            IWebElement pane = WaitVisible(By.Id("demo-tabpane-what"));
            Assert.IsFalse(string.IsNullOrWhiteSpace(pane.Text), "The 'What' tab must have text");

            // 6-7. Origin
            Click(By.Id("demo-tab-origin"));
            pane = WaitVisible(By.Id("demo-tabpane-origin"));
            Assert.IsFalse(string.IsNullOrWhiteSpace(pane.Text), "The 'Origin' tab must have text");

            // 8-9. Use
            Click(By.Id("demo-tab-use"));
            pane = WaitVisible(By.Id("demo-tabpane-use"));
            Assert.IsFalse(string.IsNullOrWhiteSpace(pane.Text), "The 'Use' tab must have text");

            // 10. More is not available
            Assert.IsFalse(Find(By.Id("demo-tab-more")).Enabled,
                "The 'More' tab must be disabled");
        }
    }
}
