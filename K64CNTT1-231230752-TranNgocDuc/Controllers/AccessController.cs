using Microsoft.AspNetCore.Mvc;
using K64CNTT1_231230752_TranNgocDuc.Models;

namespace K64CNTT1_231230752_TranNgocDuc.Controllers
{
    public class AccessController : Controller
    {
        private readonly N04banDienThoaiContext _context;

        public AccessController(N04banDienThoaiContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("UserName") == null)
            {
                return View();
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost]
        public IActionResult Login(NguoiDung user)
        {
            if (HttpContext.Session.GetString("UserName") == null)
            {
                var u = _context.NguoiDungs.FirstOrDefault(x => x.TaiKhoan.Equals(user.TaiKhoan));

                if (u != null && BCrypt.Net.BCrypt.Verify(user.MatKhau, u.MatKhau))
                {
                    HttpContext.Session.SetString("UserName", u.TaiKhoan.ToString());
                    HttpContext.Session.SetString("FullName", u.HoTen.ToString());
                    HttpContext.Session.SetInt32("Role", u.Quyen ?? 0);

                    if (u.Quyen == 1) return RedirectToAction("Index", "HomeAdmin", new { area = "Admin" });
                    return RedirectToAction("Index", "Home");
                }
            }
            return View();
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(NguoiDung user)
        {
            if (ModelState.IsValid)
            {
                var check = _context.NguoiDungs.FirstOrDefault(s => s.TaiKhoan == user.TaiKhoan);
                if (check != null)
                {
                    ViewBag.Error = "Tên tài khoản đã tồn tại!";
                    return View(user);
                }
                user.MatKhau = BCrypt.Net.BCrypt.HashPassword(user.MatKhau);
                user.Quyen = 0;
                user.TrangThai = true;
                user.NgayTao = DateTime.Now;

                _context.NguoiDungs.Add(user);
                _context.SaveChanges();
                TempData["Success"] = "Đăng ký thành công!";
                return RedirectToAction("Login");
            }
            return View(user);
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            HttpContext.Session.Remove("UserName");
            return RedirectToAction("Login", "Access");
        }
    }
}