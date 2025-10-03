using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace Test_C10.Pages.Appointment
{
    public class AppointmentPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        private By appointmentMenu = By.XPath("/html/body/div[2]/div[3]/div/div/div[1]/div[2]/div/div/div/div[1]/ul/div/div/div/a[2]/div/div[2]/span");

        public AppointmentPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        public void Open()
        {
            var element = wait.Until(ExpectedConditions.ElementToBeClickable(appointmentMenu));
            element.Click();
        }

        public bool IsLoaded()
        {
            return wait.Until(ExpectedConditions.UrlContains("appointment"));
        }
    }
}
