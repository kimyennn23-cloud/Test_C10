using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using Test_C10.Drivers;
using Test_C10.Pages;

namespace Test_C10.Base
{
    public class BaseTest
    {
        protected IWebDriver driver;
        protected LoginPage loginPage;

        [SetUp]
        public void Setup()
        {
            driver = WebDriverFactory.CreateDriver();
            driver.Navigate().GoToUrl("https://videocms.neotech.com.vn/");

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(ExpectedConditions.ElementIsVisible(By.Name("email")));

            loginPage = new LoginPage(driver);

            // 👉 chỉnh email/password đúng của bạn ở đây
            loginPage.Login("your_email", "your_password");

            wait.Until(ExpectedConditions.UrlContains("dashboard"));
        }

        [TearDown]
        public void TearDown()
        {
            driver.Quit();
        }
    }
}
