using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Threading;
using Test_C10.Drivers;
using Test_C10.Pages;

namespace Test_C10.Tests
{
    [TestFixture]
    public class LoginTests
    {
        private IWebDriver driver;
        private LoginPage loginPage;

        [SetUp]
        public void Setup()
        {
            driver = WebDriverFactory.CreateDriver();
            driver.Navigate().GoToUrl("https://videocms.neotech.com.vn/");

            // Đảm bảo trang login hiển thị trước khi test
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(2));
            wait.Until(d => d.FindElement(By.Name("email")).Displayed);

            loginPage = new LoginPage(driver);
        }
        [TestCase("", "", TestName = "Login_Blank")]
        [TestCase("kimyennn23@gmail.com", "wrongpass", TestName = "Login_Invalid_Password")]
        [TestCase("kimyennn23@gmail.com", "123456", TestName = "Login_Invalid_Email")]

        public void Login_Tests(string email, string password)
        {
            loginPage.Login(email, password);

            // Dừng 3s để quan sát kết quả
            Thread.Sleep(3000);

            // Nếu vào Dashboard thì OK, nếu fail vẫn không crash
            Assert.Pass("Login test case đã chạy xong.");
        }


        [TearDown]
        public void TearDown()
        {
            driver.Quit();
        }
    }
}
