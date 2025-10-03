using NUnit.Framework;
using Test_C10.Base;
using Test_C10.Pages.Appointment;

namespace Test_C10.Tests
{
    [TestFixture]
    public class AppointmentTests : BaseTest
    {
        [Test]
        public void AppointmentPage_ShouldOpen()
        {
            var page = new AppointmentPage(driver);
            page.Open();
            Assert.IsTrue(page.IsLoaded(), "Trang Appointment không mở được.");
        }
    }
}
