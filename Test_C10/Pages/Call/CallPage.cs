using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace Test_C10.Pages.Call
{
    public class CallPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        private By callMenu = By.XPath("/html/body/div[2]/div[3]/div/div/div[1]/div[2]/div/div/div/div[1]/ul/div/div/div/a[3]/div/div[2]/span");

        public CallPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(2));
        }

        public void Open()
        {
            var element = wait.Until(ExpectedConditions.ElementToBeClickable(callMenu));
            element.Click();
        }

        public bool IsLoaded()
        {
            return wait.Until(driver => driver.Url.Contains("call"));
        }


    }
}
