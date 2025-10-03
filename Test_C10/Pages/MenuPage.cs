using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Threading;

namespace Test_C10.Pages
{
    public class MenuPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        public MenuPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        // Mở menu theo text hiển thị và kiểm tra URL
        public void OpenMenu(string menuText, string urlContains)
        {
            var menuItem = wait.Until(ExpectedConditions.ElementToBeClickable(
                By.XPath($"//span[normalize-space(text())='{menuText}']")
            ));

            menuItem.Click();
            Thread.Sleep(2000); // nghỉ 2s để quan sát

            wait.Until(d => d.Url.Contains(urlContains));
        }
    }
}
