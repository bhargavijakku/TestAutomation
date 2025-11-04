using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyAutomationPractice.Tests.WebTests
{
    public class BaseWebTest
    {
        public  IWebDriver _driver => new ChromeDriver();

        [OneTimeSetUp]
        public void OnceBeforeAllTests()
        {
            _driver.Navigate().GoToUrl("https://ravikumar424-trials719.orangehrmlive.com");
            _driver.Manage().Window.Maximize();
        }

        [SetUp]
        public void OnceBeforeEachTest()
        {

        }

        [TearDown]
        public void OnceAfterEachTests()
        {

        }

        [OneTimeTearDown]
        public void OnceAfterAllTests()
        {
            _driver.Quit();
        }
    }
}
