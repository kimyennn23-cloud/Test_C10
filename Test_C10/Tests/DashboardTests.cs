using NUnit.Framework;
using OpenQA.Selenium.Support.UI;
using System;
using Test_C10.Base;
using Test_C10.Pages;
using Test_C10.Pages.Dashboard;

namespace Test_C10.Tests
{
    [TestFixture]
    public class DashboardTests : BaseTest
    {
        [Test]
        public void Dashboard_Loads_Successfully()
        {
            var dashboard = new DashboardPage(driver);
            Assert.That(dashboard.IsLoaded(), "Dashboard không load đúng.");
        }

        [Test]
        public void Dashboard_CanNavigateToModules()
        {
            var dashboard = new DashboardPage(driver);
            dashboard.GoTo("Lịch hẹn");
            Assert.That(driver.Url.Contains("appointment"));
        }
    }
}