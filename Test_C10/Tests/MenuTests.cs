using NUnit.Framework;
using Test_C10.Base;
using Test_C10.Pages;

namespace Test_C10.Tests
{
    [TestFixture]
    public class MenusTests : BaseTest
    {
        [Test]
        public void GoThroughAllMenus()
        {
            var menu = new MenuPage(driver);

            // Dashboard
            menu.OpenMenu("Dashboard", "dashboard");

            // Appointment
            menu.OpenMenu("Lịch hẹn", "appointment");

            // Call
            menu.OpenMenu("Cuộc gọi", "call");

            // Data
            menu.OpenMenu("Nhà tù", "prison");
            menu.OpenMenu("Hồ sơ", "profile");
            menu.OpenMenu("Quan hệ", "relation");
            menu.OpenMenu("Thân nhân", "relative");
            menu.OpenMenu("Yêu cầu chỉnh sửa", "request-edit");
            menu.OpenMenu("Hạn chế", "restriction");
            menu.OpenMenu("Phòng", "room");

            // Violation
            menu.OpenMenu("Vi phạm", "violation");
            menu.OpenMenu("Loại vi phạm", "violation-type");

            // System
            menu.OpenMenu("Nhật ký hoạt động", "activity-log");
            menu.OpenMenu("Cảnh báo", "alert");
            menu.OpenMenu("Cấu hình", "config");
            menu.OpenMenu("Thông báo", "notification");
            menu.OpenMenu("Tài khoản thân nhân", "relative-account");
            menu.OpenMenu("Vai trò", "role");
            menu.OpenMenu("Thẻ", "tag");
            menu.OpenMenu("Người dùng", "user");
        }
    }
}
