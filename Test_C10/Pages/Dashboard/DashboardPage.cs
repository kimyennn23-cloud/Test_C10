using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace Test_C10.Pages
{
    public class DashboardPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        public DashboardPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        public bool IsLoaded()
        {
            return wait.Until(ExpectedConditions.UrlContains("dashboard"));
        }
    }
}
