using System.IO;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

namespace AutoTests
{
    /// <summary>Lab 2: tests 4-6 (Elements: Buttons, Links, Upload and Download).</summary>
    [TestFixture]
    public class Lab2Tests : BaseTest
    {
        // Test 4. Elements -> Buttons
        // 1. Open https://demoqa.com/
        // 2. Go to 'Elements'
        // 3. Choose 'Buttons'
        // 4. Click the 'Click Me' button
        // 5. Check that 'You have done a dynamic click' appears
        // 6. Double click the 'Double Click Me' button
        // 7. Check that 'You have done a double click' appears
        // 8. Right click the 'Right Click Me' button
        // 9. Check that 'You have done a right click' appears
        [Test]
        public void Test4_Buttons()
        {
            OpenDemoQa();
            Click(By.XPath("//h5[text()='Elements']"));
            Click(By.XPath("//span[text()='Buttons']"));

            // 4. simple click (the button id is random on the site, so it is found by text)
            Click(By.XPath("//button[text()='Click Me']"));
            // 5. the message appears
            IWebElement message = WaitVisible(By.Id("dynamicClickMessage"));
            StringAssert.Contains("You have done a dynamic click", message.Text);

            // 6. double click
            new Actions(driver)
                .DoubleClick(WaitClickable(By.Id("doubleClickBtn")))
                .Perform();
            // 7. the message appears
            message = WaitVisible(By.Id("doubleClickMessage"));
            StringAssert.Contains("You have done a double click", message.Text);

            // 8. right click
            new Actions(driver)
                .ContextClick(WaitClickable(By.Id("rightClickBtn")))
                .Perform();
            // 9. the message appears
            message = WaitVisible(By.Id("rightClickMessage"));
            StringAssert.Contains("You have done a right click", message.Text);
        }

        // Test 5. Elements -> Links
        // 1. Open https://demoqa.com/
        // 2. Go to 'Elements'
        // 3. Choose 'Links'
        // 4. Click the 'Home' button
        // 5. Switch to the opened window
        // 6. Check the address of the opened window
        // 7. Switch back to the first window
        // 8. Click 'Moved'
        // 9. Check that 'Link has responded with staus 301 and status text
        //    Moved Permanently' appears
        [Test]
        public void Test5_Links()
        {
            OpenDemoQa();
            Click(By.XPath("//h5[text()='Elements']"));
            Click(By.XPath("//span[text()='Links']"));

            // 4. click Home (opens a new tab)
            string mainWindow = driver.CurrentWindowHandle;
            Click(By.Id("simpleLink"));

            // 5. switch to the opened window
            wait.Until(d => d.WindowHandles.Count > 1);
            foreach (string handle in driver.WindowHandles)
            {
                if (handle != mainWindow)
                {
                    driver.SwitchTo().Window(handle);
                    break;
                }
            }

            // 6. check the address of the opened window
            wait.Until(d => d.Url.StartsWith("https://demoqa.com"));
            StringAssert.StartsWith("https://demoqa.com", driver.Url);

            // 7. switch back to the first window
            driver.SwitchTo().Window(mainWindow);

            // 8. click Moved
            Click(By.Id("moved"));

            // 9. the answer appears (the wording 'staus' is the site's own wording)
            IWebElement response = WaitVisible(By.Id("linkResponse"));
            StringAssert.Contains(
                "Link has responded with staus 301 and status text Moved Permanently",
                response.Text);
        }

        // Test 6. Elements -> Upload and Download
        // 1. Open https://demoqa.com/
        // 2. Go to 'Elements'
        // 3. Choose 'Upload and Download'
        // 4. Upload a file
        // 5. Check that the file name field shows its name
        // 6. Check that the full path field shows the whole path
        [Test]
        public void Test6_UploadDownload()
        {
            OpenDemoQa();
            Click(By.XPath("//h5[text()='Elements']"));
            Click(By.XPath("//span[text()='Upload and Download']"));

            // 4. upload the file (file inputs take the full path via SendKeys)
            string filePath = Path.Combine(
                TestContext.CurrentContext.TestDirectory, "TestData", "upload-sample.txt");
            Assert.IsTrue(File.Exists(filePath), "Test file not found: " + filePath);
            Find(By.Id("uploadFile")).SendKeys(filePath);

            // 5-6. the result field shows the file name and the whole path
            // (browsers show the path as C:\fakepath\<file name>)
            IWebElement pathField = WaitVisible(By.Id("uploadedFilePath"));
            string shownPath = pathField.Text;

            // name field: the name of the uploaded file is present
            StringAssert.EndsWith("upload-sample.txt", shownPath);
            // full path field: the whole path (directory + name) is shown
            StringAssert.Contains(@"fakepath\", shownPath);
            Assert.AreEqual(
                Find(By.Id("uploadFile")).GetAttribute("value"), shownPath,
                "The path field must show the same path as the file input");
        }
    }
}
