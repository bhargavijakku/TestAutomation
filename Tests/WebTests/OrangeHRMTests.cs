#region Usings
using MyAutomationPractice.Tests.WebTests.PageObjects;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support;
#endregion

namespace MyAutomationPractice.Tests.WebTests
{
    public class OrangeHRMTests 
    {
        public IWebDriver _driver => new ChromeDriver();

        [Test]
        public void TestLoginSuccessfull()
        {
            OrangeHrmLoginPage loginPage = new OrangeHrmLoginPage(_driver);
            _driver.Navigate().GoToUrl("https://ravikumar424-trials719.orangehrmlive.com");
            _driver.Manage().Window.Maximize();
            loginPage.UserNameTextBox.SendKeys("admin");
            loginPage.PasswordTextBox.SendKeys("L2bZBK@g6p");
            loginPage.RememberMeCheckBoxx.Click();
            loginPage.SubmitButton.Click();
        }
    }
}