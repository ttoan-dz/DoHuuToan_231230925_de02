using System.Diagnostics;
using DoHuuToan_231230925_de02.Models;
using Microsoft.AspNetCore.Mvc;

namespace DoHuuToan_231230925_de02.Controllers
{
    public class DHTHomeController : Controller   // ✅ Đặt tên đúng quy tắc Controller
    {
        private readonly ILogger<DHTHomeController> _logger;

        public DHTHomeController(ILogger<DHTHomeController> logger)
        {
            _logger = logger;
        }

        // ✅ Action mặc định DHTIndex
        public IActionResult DHTIndex()
        {
            return View();
        }

        // ✅ Action hiển thị thông tin cá nhân (theo đề là hvtAbout → ở đây là DHTAbout)
        public IActionResult DHTAbout()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
