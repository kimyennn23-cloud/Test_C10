using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace Test_C10.Pages
{
    public class LoginPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        private By emailField = By.Name("email");
        private By passwordField = By.Name("password");
        private By loginButton = By.CssSelector("button[type='submit']");

        public LoginPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        public void EnterEmail(string email)
        {
            var emailInput = wait.Until(ExpectedConditions.ElementIsVisible(emailField));
            emailInput.Clear();
            emailInput.SendKeys(email);
        }

        public void EnterPassword(string password)
        {
            var passInput = wait.Until(ExpectedConditions.ElementIsVisible(passwordField));
            passInput.Clear();
            passInput.SendKeys(password);
        }

        public void ClickLogin()
        {
            var button = wait.Until(ExpectedConditions.ElementToBeClickable(loginButton));
            button.Click();
        }

        public void Login(string email, string password)
        {
            EnterEmail(email);
            EnterPassword(password);
            ClickLogin();
        }
    }
}
