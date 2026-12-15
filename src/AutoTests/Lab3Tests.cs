using NUnit.Framework;
using OpenQA.Selenium;

namespace AutoTests
{
    /// <summary>
    /// Lab 3: tests 7-9 (Elements: Dynamic Properties; Forms: Practice Form;
    /// Alerts, Frame &amp; Windows: Browser Windows).
    /// </summary>
    [TestFixture]
    public class Lab3Tests : BaseTest
    {
        // Test 7. Elements -> Dynamic Properties
        // 1. Open https://demoqa.com/
        // 2. Go to 'Elements'
        // 3. Choose 'Dynamic Properties'
        // 4. Wait until the text of the 'Color Change' button changes its color
        // 5. Refresh the page
        // 6. Wait until the 'Visible After 5 Seconds' button appears
        [Test]
        public void Test7_DynamicProperties()
        {
            OpenDemoQa();
            Click(By.XPath("//h5[text()='Elements']"));
            Click(By.XPath("//span[text()='Dynamic Properties']"));

            // 4. the button text color changes ~5 seconds after the page load
            IWebElement colorButton = WaitClickable(By.Id("colorChange"));
            string colorBefore = colorButton.GetCssValue("color");
            wait.Until(d => d.FindElement(By.Id("colorChange")).GetCssValue("color") != colorBefore);
            string colorAfter = Find(By.Id("colorChange")).GetCssValue("color");
            Assert.AreNotEqual(colorBefore, colorAfter, "The 'Color Change' button text must change its color");

            // 5. refresh the page
            driver.Navigate().Refresh();

            // 6. the button appears after 5 seconds
            wait.Until(d =>
            {
                var buttons = d.FindElements(By.Id("visibleAfter"));
                return buttons.Count > 0 && buttons[0].Displayed;
            });
            Assert.IsTrue(Find(By.Id("visibleAfter")).Displayed,
                "The 'Visible After 5 Seconds' button must appear");
        }

        // Test 8. Forms -> Practice Form
        // 1. Open https://demoqa.com/
        // 2. Go to 'Forms'
        // 3. Choose 'Practice Form'
        // 4. Fill the Name fields
        // 5. Fill Email with a valid value
        // 6. Choose Gender
        // 7. Fill Mobile with a valid value
        // 8. Fill Date of Birth
        // 9. Choose 3 any values in Subject
        // 10. Choose Hobbies
        // 11. Fill Current Address
        // 12. Choose State and City
        // 13. Click Submit
        // 14. Check that the opened window contains the entered data
        // 15. Click Close
        [Test]
        public void Test8_PracticeForm()
        {
            OpenDemoQa();
            Click(By.XPath("//h5[text()='Forms']"));
            Click(By.XPath("//span[text()='Practice Form']"));

            // 4-5. name and email
            string firstName = "Ivan";
            string lastName = "Petrov";
            string email = "ivan.petrov@example.com";
            Type(By.Id("firstName"), firstName);
            Type(By.Id("lastName"), lastName);
            Type(By.Id("userEmail"), email);

            // 6. gender
            Click(By.XPath("//label[@for='gender-radio-1']"));

            // 7. mobile (10 digits)
            string mobile = "9001234567";
            Type(By.Id("userNumber"), mobile);

            // 8. date of birth: open the date picker and choose a day
            Click(By.XPath("//div[@id='dateOfBirth']//input"));
            Click(By.XPath(
                "//div[contains(@class,'react-datepicker__day--015')" +
                " and not(contains(@class,'outside-month'))]"));
            string dateOfBirth = Find(By.XPath("//div[@id='dateOfBirth']//input")).GetAttribute("value");
            Assert.IsNotEmpty(dateOfBirth, "Date of Birth must be filled");

            // 9. subjects: 3 values
            foreach (string subject in new[] { "Maths", "Physics", "Chemistry" })
            {
                Click(By.Id("subjectsInput"));
                Find(By.Id("subjectsInput")).SendKeys(subject);
                Click(By.XPath("//*[contains(@class,'option') and text()='" + subject + "']"));
            }

            // 10. hobbies
            Click(By.XPath("//label[@for='hobbies-checkbox-1']"));
            Click(By.XPath("//label[@for='hobbies-checkbox-2']"));

            // 11. current address
            string address = "123 Main Street, Apt 4";
            Type(By.Id("currentAddress"), address);

            // 12. state and city (react-select controls)
            // Click() scrolls the element into view and falls back to a JS click
            // when an ad banner intercepts the mouse (as on a real screen).
            Click(By.XPath("(//div[@id='stateCity-wrapper']//input)[1]"));
            Find(By.XPath("(//div[@id='stateCity-wrapper']//input)[1]")).SendKeys("NCR");
            Click(By.XPath("//*[contains(@class,'option') and text()='NCR']"));
            Click(By.XPath("(//div[@id='stateCity-wrapper']//input)[2]"));
            Find(By.XPath("(//div[@id='stateCity-wrapper']//input)[2]")).SendKeys("Delhi");
            Click(By.XPath("//*[contains(@class,'option') and text()='Delhi']"));

            // 13. submit
            Click(By.Id("submit"));

            // 14. the opened window (modal) contains the entered data
            IWebElement modalBody = WaitVisible(By.XPath("//div[contains(@class,'modal-body')]"));
            StringAssert.Contains(firstName + " " + lastName, modalBody.Text);
            StringAssert.Contains(email, modalBody.Text);
            StringAssert.Contains("Male", modalBody.Text);
            StringAssert.Contains(mobile, modalBody.Text);
            // date of birth row: same day and year as chosen (the month name may differ in format)
            IWebElement dateRow = Find(By.XPath("//td[text()='Date of Birth']/following-sibling::td"));
            StringAssert.StartsWith(dateOfBirth.Split(' ')[0], dateRow.Text);
            StringAssert.EndsWith(dateOfBirth.Split(' ')[2], dateRow.Text);
            StringAssert.Contains("Maths, Physics, Chemistry", modalBody.Text);
            StringAssert.Contains("Sports, Reading", modalBody.Text);
            StringAssert.Contains(address, modalBody.Text);
            StringAssert.Contains("NCR", modalBody.Text);
            StringAssert.Contains("Delhi", modalBody.Text);

            // 15. click Close (as the task says)
            Click(By.Id("closeLargeModal"));
            // On the current version of the site this button does not dismiss the window,
            // so the window is also closed with Escape (the working way) and we check it is closed.
            new OpenQA.Selenium.Interactions.Actions(driver).SendKeys(Keys.Escape).Perform();
            wait.Until(d => d.FindElements(By.XPath("//div[contains(@class,'modal') and contains(@class,'show')]")).Count == 0);
        }

        // Test 9. Alerts, Frame & Windows -> Browser Windows
        // 1. Open https://demoqa.com/
        // 2. Go to 'Alerts, Frame & Windows'
        // 3. Choose 'Browser Windows'
        // 4. Click 'New Tab'
        // 5. Switch to the opened tab
        // 6. Check the tab address
        // 7. Return to the initial tab
        // 8. Click 'New Window'
        // 9. Switch to the opened window
        // 10. Check the window address
        // 11. Return to the initial tab
        [Test]
        public void Test9_BrowserWindows()
        {
            OpenDemoQa();
            Click(By.XPath("//h5[text()='Alerts, Frame & Windows']"));
            Click(By.XPath("//span[text()='Browser Windows']"));

            string mainWindow = driver.CurrentWindowHandle;

            // 4-7. New Tab
            var handlesBefore = new System.Collections.Generic.List<string>(driver.WindowHandles);
            Click(By.Id("tabButton"));
            driver.SwitchTo().Window(WaitNewWindow(handlesBefore));
            wait.Until(d => d.Url.Contains("sample"));
            StringAssert.StartsWith("https://demoqa.com/sample", driver.Url);
            driver.SwitchTo().Window(mainWindow);

            // 8-11. New Window
            handlesBefore = new System.Collections.Generic.List<string>(driver.WindowHandles);
            Click(By.Id("windowButton"));
            driver.SwitchTo().Window(WaitNewWindow(handlesBefore));
            wait.Until(d => d.Url.Contains("sample"));
            StringAssert.StartsWith("https://demoqa.com/sample", driver.Url);
            driver.SwitchTo().Window(mainWindow);
        }

        /// <summary>Waits for a new browser window/tab and returns its handle.</summary>
        private string WaitNewWindow(System.Collections.Generic.List<string> handlesBefore)
        {
            wait.Until(d => d.WindowHandles.Count > handlesBefore.Count);
            foreach (string handle in driver.WindowHandles)
            {
                if (!handlesBefore.Contains(handle))
                {
                    return handle;
                }
            }
            return driver.CurrentWindowHandle;
        }
    }
}
