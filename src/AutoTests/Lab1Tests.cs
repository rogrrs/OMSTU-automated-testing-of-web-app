using NUnit.Framework;
using OpenQA.Selenium;

namespace AutoTests
{
    /// <summary>Lab 1: tests 1-3 (Elements: Text Box, Check Box, Radio Button).</summary>
    [TestFixture]
    public class Lab1Tests : BaseTest
    {
        // Test 1. Elements -> Text Box
        // 1. Open https://demoqa.com/
        // 2. Go to 'Elements'
        // 3. Choose 'Text Box'
        // 4. Fill all fields with valid values
        // 5. Click Submit
        // 6. Check that the entered data appears below
        [Test]
        public void Test1_TextBox()
        {
            OpenDemoQa();
            Click(By.XPath("//h5[text()='Elements']"));
            Click(By.XPath("//span[text()='Text Box']"));

            string name = "Ivan Petrov";
            string email = "ivan.petrov@example.com";
            string currentAddress = "123 Main Street, Apt 4";
            string permanentAddress = "456 Second Street, Apt 7";

            Type(By.Id("userName"), name);
            Type(By.Id("userEmail"), email);
            Type(By.Id("currentAddress"), currentAddress);
            Type(By.Id("permanentAddress"), permanentAddress);

            Click(By.Id("submit"));

            // 6. the entered data appears below
            IWebElement output = WaitVisible(By.Id("output"));
            StringAssert.Contains(name, output.Text);
            StringAssert.Contains(email, output.Text);
            StringAssert.Contains(currentAddress, output.Text);
            StringAssert.Contains(permanentAddress, output.Text);
        }

        // Test 2. Elements -> Check Box
        // 1. Open https://demoqa.com/
        // 2. Go to 'Elements'
        // 3. Choose 'Check Box'
        // 4. Click +
        // 5. Check the items: Notes, Veu, Private
        // 6. Click -
        [Test]
        public void Test2_CheckBox()
        {
            OpenDemoQa();
            Click(By.XPath("//h5[text()='Elements']"));
            Click(By.XPath("//span[text()='Check Box']"));

            // 4. click + : expand the 'Home' node, then the branches holding the items
            Click(Toggle("Home"));
            Click(Toggle("Desktop"));    // -> Notes is here
            Click(Toggle("Documents"));  // -> WorkSpace (Veu) and Office (Private)
            Click(Toggle("WorkSpace"));  // -> Veu
            Click(Toggle("Office"));     // -> Private

            // 5. check the items
            Click(By.XPath("//span[@aria-label='Select Notes']"));
            Click(By.XPath("//span[@aria-label='Select Veu']"));
            Click(By.XPath("//span[@aria-label='Select Private']"));

            IWebElement result = WaitVisible(By.Id("result"));
            StringAssert.Contains("notes", result.Text.ToLower());
            StringAssert.Contains("veu", result.Text.ToLower());
            StringAssert.Contains("private", result.Text.ToLower());

            // 6. click - : collapse the 'Home' node again
            Click(Toggle("Home"));

            // the child nodes are hidden after the collapse
            wait.Until(d =>
            {
                var items = d.FindElements(By.XPath("//span[@class='rc-tree-title' and text()='Desktop']"));
                return items.Count == 0 || !items[0].Displayed;
            });
        }

        // Test 3. Elements -> Radio Button
        // 1. Open https://demoqa.com/
        // 2. Go to 'Elements'
        // 3. Choose 'Radio Button'
        // 4. Select Yes
        // 5. Check that 'Yes' appears
        // 6. Select Impressive
        // 7. Check that 'Impressive' appears
        // 8. Check that the 'No' button is not available
        [Test]
        public void Test3_RadioButton()
        {
            OpenDemoQa();
            Click(By.XPath("//h5[text()='Elements']"));
            Click(By.XPath("//span[text()='Radio Button']"));

            // 4. select Yes
            Click(By.XPath("//label[@for='yesRadio']"));
            // 5. 'Yes' appears
            IWebElement message = WaitVisible(By.XPath("//*[contains(text(),'You have selected')]"));
            StringAssert.Contains("Yes", message.Text);

            // 6. select Impressive
            Click(By.XPath("//label[@for='impressiveRadio']"));
            // 7. 'Impressive' appears
            wait.Until(d => d.FindElement(By.XPath("//*[contains(text(),'You have selected')]"))
                .Text.Contains("Impressive"));
            message = Find(By.XPath("//*[contains(text(),'You have selected')]"));
            StringAssert.Contains("Impressive", message.Text);

            // 8. 'No' is not available
            Assert.IsFalse(Find(By.Id("noRadio")).Enabled, "The 'No' radio button must be disabled");
        }

        /// <summary>Locator of the expand/collapse (+ / -) button of a tree node.</summary>
        private static By Toggle(string nodeName)
        {
            return By.XPath(
                "//span[@class='rc-tree-title' and text()='" + nodeName + "']" +
                "/ancestor::div[@role='treeitem']/span[contains(@class,'rc-tree-switcher')]");
        }
    }
}
