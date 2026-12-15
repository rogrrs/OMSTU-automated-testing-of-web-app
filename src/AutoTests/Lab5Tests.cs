using NUnit.Framework;
using OpenQA.Selenium;

namespace AutoTests
{
    /// <summary>Lab 5: tests 13-15 (Modal Dialogs, Widgets: Accordian, Auto Complete).</summary>
    [TestFixture]
    public class Lab5Tests : BaseTest
    {
        // Test 13. Alerts, Frame & Windows -> Modal Dialogs
        // 1. Open https://demoqa.com/
        // 2. Go to 'Alerts, Frame & Windows'
        // 3. Choose 'Modal Dialogs'
        // 4. Click 'Small Modal'
        // 5. Compare the title in the opened window
        // 6. Compare the main text in the opened window
        // 7. Click Close
        [Test]
        public void Test13_SmallModal()
        {
            OpenDemoQa();
            Click(By.XPath("//h5[text()='Alerts, Frame & Windows']"));
            Click(By.XPath("//span[text()='Modal Dialogs']"));

            // 4. open the small modal
            Click(By.Id("showSmallModal"));

            // 5. compare the title
            IWebElement title = WaitVisible(By.Id("example-modal-sizes-title-sm"));
            StringAssert.Contains("Small Modal", title.Text);

            // 6. compare the main text
            IWebElement body = WaitVisible(By.XPath("//div[contains(@class,'modal-body')]"));
            StringAssert.Contains("This is a small modal. It has very less content", body.Text);

            // 7. click Close (and dismiss with Escape - see the note in Test8)
            Click(By.Id("closeSmallModal"));
            new OpenQA.Selenium.Interactions.Actions(driver).SendKeys(Keys.Escape).Perform();
            wait.Until(d => d.FindElements(By.XPath("//div[contains(@class,'modal') and contains(@class,'show')]")).Count == 0);
        }

        // Test 14. Widgets -> Accordian
        // 1. Open https://demoqa.com/
        // 2. Go to 'Widgets'
        // 3. Choose 'Accordian'
        // 4. Expand 'What is Lorem Ipsum?'
        // 5. Check the text
        // 6. Expand 'Where does it come from?'
        // 7. Check the text
        // 8. Expand 'Why do we use it?'
        // 9. Check the text
        [Test]
        public void Test14_Accordian()
        {
            OpenDemoQa();
            Click(By.XPath("//h5[text()='Widgets']"));
            Click(By.XPath("//span[text()='Accordian']"));

            ExpandAndCheck("What is Lorem Ipsum?", "Lorem Ipsum is simply dummy text");
            ExpandAndCheck("Where does it come from?", "Contrary to popular belief");
            ExpandAndCheck("Why do we use it?", "It is a long established fact");
        }

        // Test 15. Widgets -> Auto Complete
        // 1. Open https://demoqa.com/
        // 2. Go to 'Widgets'
        // 3. Choose 'Auto Complete'
        // 4. In 'Type multiple color names' choose: Black, Red, Magenta
        // 5. In 'Type single color name' choose: Black
        // 6. In 'Type single color name' replace the value with Red
        [Test]
        public void Test15_AutoComplete()
        {
            OpenDemoQa();
            Click(By.XPath("//h5[text()='Widgets']"));
            Click(By.XPath("//span[text()='Auto Complete']"));

            // 4. multiple colors: Black, Red, Magenta
            foreach (string color in new[] { "Black", "Red", "Magenta" })
            {
                Click(By.CssSelector("#autoCompleteMultipleContainer input"));
                Find(By.CssSelector("#autoCompleteMultipleContainer input")).SendKeys(color);
                Click(By.XPath("//*[contains(@class,'option') and text()='" + color + "']"));
            }
            IWebElement multiple = WaitVisible(By.Id("autoCompleteMultipleContainer"));
            StringAssert.Contains("Black", multiple.Text);
            StringAssert.Contains("Red", multiple.Text);
            StringAssert.Contains("Magenta", multiple.Text);
            // close the multi select menu so it does not overlap the single one
            new OpenQA.Selenium.Interactions.Actions(driver).SendKeys(Keys.Escape).Perform();

            // 5. single color: Black
            Click(By.CssSelector("#autoCompleteSingleContainer input"));
            TypeIntoAutoComplete("#autoCompleteSingleContainer input", "Black");
            Click(By.XPath("//*[contains(@class,'option') and text()='Black']"));
            IWebElement single = WaitVisible(By.Id("autoCompleteSingleContainer"));
            StringAssert.Contains("Black", single.Text);

            // 6. replace the value with Red (after a value is chosen the input collapses,
            // so the control is used to open the menu again)
            Click(By.CssSelector("#autoCompleteSingleContainer .auto-complete__control"));
            TypeIntoAutoComplete("#autoCompleteSingleContainer input", "Red");
            Click(By.XPath("//*[contains(@class,'option') and text()='Red']"));
            single = WaitVisible(By.Id("autoCompleteSingleContainer"));
            wait.Until(d => d.FindElement(By.Id("autoCompleteSingleContainer")).Text.Contains("Red"));
            StringAssert.Contains("Red", single.Text);
            StringAssert.DoesNotContain("Black", single.Text);
        }

        /// <summary>Types text into a react-select input (focus + keys).</summary>
        private void TypeIntoAutoComplete(string inputCss, string text)
        {
            IWebElement input = Find(By.CssSelector(inputCss));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].focus();", input);
            new OpenQA.Selenium.Interactions.Actions(driver).SendKeys(text).Perform();
        }

        /// <summary>Expands an accordian section (if collapsed) and checks its text.</summary>
        private void ExpandAndCheck(string sectionTitle, string expectedText)
        {
            By button = By.XPath("//button[contains(@class,'accordion-button')][contains(.,'" + sectionTitle + "')]");
            IWebElement header = WaitClickable(button);
            // expand only if the section is collapsed
            if (header.GetAttribute("class").Contains("collapsed"))
            {
                Click(button);
            }
            By body = By.XPath(
                "//button[contains(@class,'accordion-button')][contains(.,'" + sectionTitle + "')]" +
                "/ancestor::div[contains(@class,'accordion-item')]//div[contains(@class,'accordion-body')]");
            // wait for the section body with a non-empty text (animation-safe)
            IWebElement content = wait.Until(d =>
            {
                foreach (IWebElement e in d.FindElements(body))
                {
                    if (e.Displayed && e.Text.Trim().Length > 0)
                    {
                        return e;
                    }
                }
                return null;
            });
            StringAssert.Contains(expectedText, content.Text);
        }
    }
}
