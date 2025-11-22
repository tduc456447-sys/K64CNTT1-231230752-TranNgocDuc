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
                var u = _context.NguoiDungs
                    .Where(x => x.TaiKhoan.Equals(user.TaiKhoan) &&
                                x.MatKhau.Equals(user.MatKhau))
                    .FirstOrDefault();

                if (u != null)
                {
                    HttpContext.Session.SetString("UserName", u.TaiKhoan.ToString());
                    HttpContext.Session.SetString("FullName", u.HoTen.ToString());
                    HttpContext.Session.SetInt32("Role", u.Quyen ?? 0);
                    if (u.Quyen == 1)
                    {
                        return RedirectToAction("Index", "HomeAdmin", new { area = "Admin" });
                    }

                    return RedirectToAction("Index", "Home");
                }
            }

            ViewBag.Error = "Tài khoản hoặc mật khẩu không đúng!";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            HttpContext.Session.Remove("UserName");
            return RedirectToAction("Login", "Access");
        }
    }
}