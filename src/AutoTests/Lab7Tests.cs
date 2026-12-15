using System.Collections.Generic;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

namespace AutoTests
{
    /// <summary>Lab 7: tests 19-21 (Widgets: Select Menu; Interaction: Sortable, Selectable).</summary>
    [TestFixture]
    public class Lab7Tests : BaseTest
    {
        // Test 19. Widgets -> Select Menu
        // 1. Open https://demoqa.com/
        // 2. Go to 'Widgets'
        // 3. Choose 'Select Menu'
        // 4. In 'Select Value' choose 'A root option'
        // 5. In 'Select One' choose 'Ms.'
        // 6. In 'Old Style Select Menu' choose 'Black'
        // 7. In 'Multiselect drop down' choose: Black, Red
        // 8. In 'Standard multi select' choose 'Opel'
        [Test]
        public void Test19_SelectMenu()
        {
            OpenDemoQa();
            Click(By.XPath("//h5[text()='Widgets']"));
            Click(By.XPath("//span[text()='Select Menu']"));

            // 4. 'Select Value' (react select with groups)
            Click(By.CssSelector("#withOptGroup input"));
            Click(By.XPath("//*[contains(@class,'option') and text()='A root option']"));
            StringAssert.Contains("A root option", Find(By.Id("withOptGroup")).Text);

            // 5. 'Select One' (react select)
            Click(By.CssSelector("#selectOne input"));
            Click(By.XPath("//*[contains(@class,'option') and text()='Ms.']"));
            StringAssert.Contains("Ms.", Find(By.Id("selectOne")).Text);

            // 6. 'Old Style Select Menu' (regular select)
            SelectElement oldSelect = new SelectElement(Find(By.Id("oldSelectMenu")));
            oldSelect.SelectByText("Black");
            Assert.AreEqual("Black", oldSelect.SelectedOption.Text);

            // 7. 'Multiselect drop down' (react multi select): Black, Red
            Click(MultiSelectInput());
            Click(By.XPath("//*[contains(@class,'option') and text()='Black']"));
            Click(By.XPath("//*[contains(@class,'option') and text()='Red']"));
            new Actions(driver).SendKeys(Keys.Escape).Perform();
            IWebElement multiBox = Find(MultiSelectBox());
            StringAssert.Contains("Black", multiBox.Text);
            StringAssert.Contains("Red", multiBox.Text);

            // 8. 'Standard multi select' (regular multiple select): Opel
            SelectElement cars = new SelectElement(Find(By.Id("cars")));
            cars.SelectByText("Opel");
            Assert.AreEqual("Opel", cars.SelectedOption.Text);
        }

        // Test 20. Interaction -> Sortable
        // 1. Open https://demoqa.com/
        // 2. Go to 'Interaction'
        // 3. Choose 'Sortable'
        // 4. Go to the 'List' tab
        // 5. Sort the values in descending order
        [Test]
        public void Test20_Sortable()
        {
            OpenDemoQa();
            Click(By.XPath("//h5[text()='Interactions']"));
            Click(By.XPath("//span[text()='Sortable']"));

            // 4. the 'List' tab is active by default
            Click(By.Id("demo-tab-list"));

            // 5. sort descending: Six, Five, Four, Three, Two, One
            string[] descending = { "Six", "Five", "Four", "Three", "Two", "One" };
            for (int step = 0; step < descending.Length; step++)
            {
                IList<IWebElement> items = ListItems();
                if (items[step].Text.Trim() == descending[step])
                {
                    continue;
                }
                // drag the needed item before the item currently at this position
                DragBefore(descending[step], items[step].Text.Trim());
            }

            // check the order
            IList<IWebElement> result = ListItems();
            for (int i = 0; i < descending.Length; i++)
            {
                Assert.AreEqual(descending[i], result[i].Text.Trim(),
                    "Wrong order at position " + (i + 1));
            }
        }

        // Test 21. Interaction -> Selectable
        // 1. Open https://demoqa.com/
        // 2. Go to 'Interaction'
        // 3. Choose 'Selectable'
        // 4. Go to the 'Grid' tab
        // 5. Select all values
        // 6. Deselect all values
        // 7. Select only 'Five'
        [Test]
        public void Test21_Selectable()
        {
            OpenDemoQa();
            Click(By.XPath("//h5[text()='Interactions']"));
            Click(By.XPath("//span[text()='Selectable']"));

            // 4. the 'Grid' tab
            Click(By.Id("demo-tab-grid"));

            string[] all = { "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine" };

            // 5. select all
            foreach (string name in all)
            {
                Click(By.XPath("//div[@id='gridContainer']//li[text()='" + name + "']"));
            }
            foreach (string name in all)
            {
                StringAssert.Contains("active", GridItem(name).GetAttribute("class"),
                    "'" + name + "' must be selected");
            }

            // 6. deselect all (click again)
            foreach (string name in all)
            {
                Click(By.XPath("//div[@id='gridContainer']//li[text()='" + name + "']"));
            }
            foreach (string name in all)
            {
                StringAssert.DoesNotContain("active", GridItem(name).GetAttribute("class"),
                    "'" + name + "' must be deselected");
            }

            // 7. select only Five
            Click(By.XPath("//div[@id='gridContainer']//li[text()='Five']"));
            foreach (string name in all)
            {
                if (name == "Five")
                {
                    StringAssert.Contains("active", GridItem(name).GetAttribute("class"),
                        "'Five' must be selected");
                }
                else
                {
                    StringAssert.DoesNotContain("active", GridItem(name).GetAttribute("class"),
                        "'" + name + "' must not be selected");
                }
            }
        }

        // ---------------------------------------------------------------- helpers

        private static By MultiSelectInput()
        {
            return By.XPath("//b[text()='Multiselect drop down']/following::input[1]");
        }

        private static By MultiSelectBox()
        {
            return By.XPath("//b[text()='Multiselect drop down']/following::div[contains(@class,'css-b62m3t')][1]");
        }

        private IWebElement GridItem(string name)
        {
            return Find(By.XPath("//div[@id='gridContainer']//li[text()='" + name + "']"));
        }

        private IList<IWebElement> ListItems()
        {
            return driver.FindElements(By.CssSelector("#demo-tabpane-list .list-group-item"));
        }

        private IWebElement FindItem(string name)
        {
            foreach (IWebElement item in ListItems())
            {
                if (item.Text.Trim() == name)
                {
                    return item;
                }
            }
            throw new NoSuchElementException("Sortable item not found: " + name);
        }

        /// <summary>
        /// Drags the source item so that it lands before the target item.
        /// The list is built on react-dnd (HTML5 drag), so native drag events
        /// are dispatched from JavaScript (a plain mouse drag is not reliable here).
        /// </summary>
        private void DragBefore(string sourceText, string targetText)
        {
            IWebElement source = FindItem(sourceText);
            IWebElement target = FindItem(targetText);
            ((IJavaScriptExecutor)driver).ExecuteScript(@"
                const src = arguments[0], tgt = arguments[1];
                const dt = new DataTransfer();
                const rect = tgt.getBoundingClientRect();
                const opts = {
                    bubbles: true, cancelable: true, dataTransfer: dt,
                    clientX: rect.left + rect.width / 2,
                    clientY: rect.top + rect.height * 0.25
                };
                src.dispatchEvent(new DragEvent('dragstart', opts));
                tgt.dispatchEvent(new DragEvent('dragenter', opts));
                tgt.dispatchEvent(new DragEvent('dragover', opts));
                tgt.dispatchEvent(new DragEvent('drop', opts));
                src.dispatchEvent(new DragEvent('dragend', opts));
            ", source, target);
            wait.Until(d =>
            {
                var texts = ItemTexts();
                int si = texts.IndexOf(sourceText);
                int ti = texts.IndexOf(targetText);
                return si >= 0 && ti >= 0 && si < ti;
            });
        }

        private System.Collections.Generic.List<string> ItemTexts()
        {
            var texts = new System.Collections.Generic.List<string>();
            foreach (IWebElement item in ListItems())
            {
                texts.Add(item.Text.Trim());
            }
            return texts;
        }
    }
}
