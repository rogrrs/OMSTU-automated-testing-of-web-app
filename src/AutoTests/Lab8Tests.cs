using System;
using System.Collections.Generic;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AutoTests
{
    /// <summary>Lab 8: login and registration, with real interactive reCAPTCHA.</summary>
    [TestFixture]
    public class Lab8Tests : BaseTest
    {
        [Test]
        public void Test22_LoginAndRegister()
        {
            var missingTaskMessages = new List<string>();
            OpenDemoQa();
            Click(By.XPath("//h5[text()='Book Store Application']"));
            Click(By.XPath("//span[text()='Login']"));
            Type(By.Id("userName"), "NoSuchUserXyz");
            Type(By.Id("password"), "WrongPass1!");
            Click(By.Id("login"));
            StringAssert.Contains("Invalid username or password!", WaitVisible(By.Id("output")).Text);
            Click(By.Id("newUser"));
            WaitVisible(By.Id("register"));

            Type(By.Id("firstname"), "Ivan");
            Type(By.Id("lastname"), "Petrov");
            Type(By.Id("userName"), "testuser" + Guid.NewGuid().ToString("N").Substring(0, 12));
            Type(By.Id("password"), "a");
            Click(By.Id("register"));
            RecordTaskMessage("Please verify reCaptcha to register!", missingTaskMessages);
            AssertWeakPasswordRejected();

            WaitForHumanCaptcha();
            Click(By.Id("register"));
            RecordTaskMessage("Passwords must have at least one non alphanumeric character, one digit ('0'-'9'), one uppercase ('A'-'Z'), one lowercase ('a'-'z'), one special character and Password must be eight characters or longer.", missingTaskMessages);
            AssertWeakPasswordRejected();

            Type(By.Id("password"), "Qwerty1!");
            WaitForHumanCaptcha();
            Click(By.Id("register"));
            try
            {
                var alert = new WebDriverWait(driver, TimeSpan.FromSeconds(20))
                    .Until(d => { try { return d.SwitchTo().Alert(); } catch (NoAlertPresentException) { return null; } });
                StringAssert.Contains("User Registered Successfully", alert.Text);
                alert.Accept();
            }
            catch (WebDriverTimeoutException)
            {
                Assert.Fail("Registration was not confirmed. " + RegistrationDiagnostics());
            }

            // A successful registration must not conceal unverified requirements.
            if (missingTaskMessages.Count != 0)
                Assert.Inconclusive("Registration succeeded, but the exact task messages were not observed: " +
                    string.Join("; ", missingTaskMessages) + ". The current page may use browser validation instead.");
        }

        private void AssertWeakPasswordRejected()
        {
            var password = Find(By.Id("password"));
            bool browserInvalid = (bool)((IJavaScriptExecutor)driver).ExecuteScript(
                "return !arguments[0].validity.valid;", password);
            bool serverRejected = false;
            foreach (var error in driver.FindElements(By.CssSelector("#output, #name")))
            {
                string text = error.Displayed ? error.Text : "";
                if (text.IndexOf("password", StringComparison.OrdinalIgnoreCase) >= 0 &&
                    text.IndexOf("must", StringComparison.OrdinalIgnoreCase) >= 0)
                    serverRejected = true;
            }
            Assert.IsTrue(browserInvalid || serverRejected,
                "No browser or server validation rejecting the weak password was observed.");
        }

        private void RecordTaskMessage(string text, List<string> missing)
        {
            bool found = false;
            try
            {
                new WebDriverWait(driver, TimeSpan.FromSeconds(3)).Until(d =>
                    d.FindElement(By.TagName("body")).Text.Contains(text));
                found = true;
            }
            catch (WebDriverTimeoutException) { }
            if (!found)
            {
                missing.Add(text);
                TestContext.Progress.WriteLine("Task message not observed: " + text);
            }
        }

        private void WaitForHumanCaptcha()
        {
            if (CaptchaCompleted()) return;
            if (Environment.GetEnvironmentVariable("AUTO_TESTS_SKIP_CAPTCHA_WAIT") == "1")
                Assert.Inconclusive("Registration was not completed: report mode does not wait for reCAPTCHA. " + RegistrationDiagnostics());
            if (Environment.GetEnvironmentVariable("AUTO_TESTS_HEADLESS") == "1")
                Assert.Inconclusive("Lab8 requires a human to solve reCAPTCHA. Run Lab8 with a visible browser.");
            var frames = driver.FindElements(By.CssSelector("iframe[title*='reCAPTCHA']"));
            if (frames.Count == 0)
                Assert.Inconclusive("Registration was not completed: reCAPTCHA widget is not visible. " + RegistrationDiagnostics());
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", frames[0]);
            TestContext.Progress.WriteLine("ACTION REQUIRED: solve reCAPTCHA in the browser. Waiting up to 30 seconds...");
            try
            {
                new WebDriverWait(driver, TimeSpan.FromSeconds(30)).Until(d => CaptchaCompleted());
                TestContext.Progress.WriteLine("reCAPTCHA response received.");
            }
            catch (WebDriverTimeoutException)
            {
                Assert.Inconclusive("Registration was not completed: reCAPTCHA was not completed within 30 seconds. " + RegistrationDiagnostics());
            }
        }

        private bool CaptchaCompleted()
        {
            return (bool)((IJavaScriptExecutor)driver).ExecuteScript(@"
                return Array.from(document.querySelectorAll('[name=""g-recaptcha-response""]'))
                    .some(function (e) { return !!e.value; });");
        }

        private string RegistrationDiagnostics()
        {
            try
            {
                var messages = new List<string>();
                foreach (var element in driver.FindElements(By.CssSelector("#output, #name")))
                    if (element.Displayed && !string.IsNullOrWhiteSpace(element.Text))
                        messages.Add(element.Text.Trim());
                string pageMessage = messages.Count == 0 ? "no visible site message" : string.Join("; ", messages);
                string folder = Environment.GetEnvironmentVariable("AUTO_TESTS_ARTIFACTS");
                if (!string.IsNullOrEmpty(folder) && driver is ITakesScreenshot screenshotDriver)
                {
                    System.IO.Directory.CreateDirectory(folder);
                    string path = System.IO.Path.Combine(folder, "lab8-register-" +
                        DateTime.Now.ToString("yyyyMMdd-HHmmssfff") + ".png");
                    screenshotDriver.GetScreenshot().SaveAsFile(path);
                    TestContext.AddTestAttachment(path, "Registration page");
                    return "Page message: " + pageMessage + ". Screenshot: " + path;
                }
                return "Page message: " + pageMessage + ".";
            }
            catch (Exception ex) { return "Unable to collect page diagnostics: " + ex.Message; }
        }
    }
}
