using NUnit.Framework;
using Test_C10.Base;
using Test_C10.Pages.Call;

namespace Test_C10.Tests
{
    [TestFixture]
    public class CallTests : BaseTest
    {
        [Test]
        public void CallPage_ShouldOpen()
        {
            var page = new CallPage(driver);
            page.Open();
            Assert.IsTrue(page.IsLoaded(), "Trang Call không mở được.");
        }

    }
}
