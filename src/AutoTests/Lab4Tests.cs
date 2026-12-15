using NUnit.Framework;
using OpenQA.Selenium;

namespace AutoTests
{
    /// <summary>Lab 4: tests 10-12 (Alerts, Frame &amp; Windows: Alerts, Frames, Nested Frames).</summary>
    [TestFixture]
    public class Lab4Tests : BaseTest
    {
        // Test 10. Alerts, Frame & Windows -> Alerts
        // 1. Open https://demoqa.com/
        // 2. Go to 'Alerts, Frame & Windows'
        // 3. Choose 'Alerts'
        // 4. Click button 1 'Click Me'
        // 5. Check the text in the modal window
        // 6. Click OK
        // 7. Click button 2 'Click Me'
        // 8. Check the text in the modal window
        // 9. Click OK
        // 10. Click button 3 'Click Me'
        // 11. Check the text in the modal window
        // 12. Click Cancel
        // 13. Click button 4 'Click Me'
        // 14. Enter text in the modal window
        // 15. Click OK
        [Test]
        public void Test10_Alerts()
        {
            OpenDemoQa();
            Click(By.XPath("//h5[text()='Alerts, Frame & Windows']"));
            Click(By.XPath("//span[text()='Alerts']"));

            // 4-6. button 1: simple alert
            Click(By.Id("alertButton"));
            IAlert alert = WaitAlert();
            StringAssert.Contains("You clicked a button", alert.Text);
            alert.Accept(); // OK

            // 7-9. button 2: alert after 5 seconds
            Click(By.Id("timerAlertButton"));
            alert = WaitAlert();
            StringAssert.Contains("This alert appeared after 5 seconds", alert.Text);
            alert.Accept(); // OK

            // 10-12. button 3: confirm box
            Click(By.Id("confirmButton"));
            alert = WaitAlert();
            StringAssert.Contains("Do you confirm action?", alert.Text);
            alert.Dismiss(); // Cancel
            StringAssert.Contains("You selected Cancel", Find(By.Id("confirmResult")).Text);

            // 13-15. button 4: prompt box
            Click(By.Id("promtButton"));
            alert = WaitAlert();
            StringAssert.Contains("Please enter your name", alert.Text);
            alert.SendKeys("Ivan Petrov");
            alert.Accept(); // OK
            StringAssert.Contains("You entered Ivan Petrov", Find(By.Id("promptResult")).Text);
        }

        // Test 11. Alerts, Frame & Windows -> Frames
        // 1. Open https://demoqa.com/
        // 2. Go to 'Alerts, Frame & Windows'
        // 3. Choose 'Frames'
        // 4. Check the text 'This is a sample page' in frame 1
        // 5. Check the text 'This is a sample page' in frame 2
        [Test]
        public void Test11_Frames()
        {
            OpenDemoQa();
            Click(By.XPath("//h5[text()='Alerts, Frame & Windows']"));
            Click(By.XPath("//span[text()='Frames']"));

            // 4. frame 1
            driver.SwitchTo().Frame(Find(By.Id("frame1")));
            StringAssert.Contains("This is a sample page", Find(By.TagName("body")).Text);
            driver.SwitchTo().DefaultContent();

            // 5. frame 2
            driver.SwitchTo().Frame(Find(By.Id("frame2")));
            StringAssert.Contains("This is a sample page", Find(By.TagName("body")).Text);
            driver.SwitchTo().DefaultContent();
        }

        // Test 12. Alerts, Frame & Windows -> Nested Frames
        // 1. Open https://demoqa.com/
        // 2. Go to 'Alerts, Frame & Windows'
        // 3. Choose 'Nested Frames'
        // 4. Check the text 'Child Iframe' in frame 1 (the nested one)
        // 5. Check the text 'Parent frame' in frame 2 (the outer one)
        [Test]
        public void Test12_NestedFrames()
        {
            OpenDemoQa();
            Click(By.XPath("//h5[text()='Alerts, Frame & Windows']"));
            Click(By.XPath("//span[text()='Nested Frames']"));

            // the outer frame contains 'Parent frame' and a nested child frame
            driver.SwitchTo().Frame(Find(By.Id("frame1")));
            StringAssert.Contains("Parent frame", Find(By.TagName("body")).Text);

            // 4. the nested (child) frame
            driver.SwitchTo().Frame(0);
            StringAssert.Contains("Child Iframe", Find(By.TagName("body")).Text);
            driver.SwitchTo().DefaultContent();

            // 5. the outer frame (checked above, re-checked from the page level)
            driver.SwitchTo().Frame(Find(By.Id("frame1")));
            StringAssert.Contains("Parent frame", Find(By.TagName("body")).Text);
            driver.SwitchTo().DefaultContent();
        }

        /// <summary>Waits until a JavaScript alert/confirm/prompt appears and returns it.</summary>
        private IAlert WaitAlert()
        {
            wait.Until(d =>
            {
                try
                {
                    d.SwitchTo().Alert();
                    return true;
                }
                catch (NoAlertPresentException)
                {
                    return false;
                }
            });
            return driver.SwitchTo().Alert();
        }
    }
}
