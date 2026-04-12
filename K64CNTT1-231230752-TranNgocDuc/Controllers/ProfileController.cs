using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using K64CNTT1_231230752_TranNgocDuc.Models;
using Microsoft.AspNetCore.Http;

namespace K64CNTT1_231230752_TranNgocDuc.Controllers
{
    public class ProfileController : Controller
    {
        private readonly N04banDienThoaiContext _context;

        public ProfileController(N04banDienThoaiContext context)
        {
            _context = context;
        }

        private string GetUserName() => HttpContext.Session.GetString("UserName");

        public async Task<IActionResult> Index()
        {
            string userName = GetUserName();
            if (string.IsNullOrEmpty(userName)) return RedirectToAction("Login", "Access");
            var user = await _context.NguoiDungs.FirstOrDefaultAsync(u => u.TaiKhoan == userName);
            if (user == null) return NotFound();

            return View(user);
        }

        public async Task<IActionResult> Orders()
        {
            string userName = GetUserName();
            if (string.IsNullOrEmpty(userName)) return RedirectToAction("Login", "Access");

            var user = await _context.NguoiDungs.FirstOrDefaultAsync(u => u.TaiKhoan == userName);

            var danhSachDonHang = await _context.DonHangs
                .Where(d => d.NguoiDungId == user.Id)
                .OrderByDescending(d => d.NgayDat)
                .ToListAsync();

            return View(danhSachDonHang);
        }
        public IActionResult Warranty()
        {
            if (string.IsNullOrEmpty(GetUserName())) return RedirectToAction("Login", "Access");
            return View();
        }
    }
}