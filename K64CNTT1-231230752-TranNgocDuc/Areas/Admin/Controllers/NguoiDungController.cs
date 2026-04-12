using K64CNTT1_231230752_TranNgocDuc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace K64CNTT1_231230752_TranNgocDuc.Areas.Admin.Controllers
{
    [Area("admin")]
    [Route("admin/nguoidung")]
    public class NguoiDungController : Controller
    {
        private readonly N04banDienThoaiContext db;
        public NguoiDungController(N04banDienThoaiContext context) => db = context;

        [Route("")]
        [Route("index")]
        public IActionResult Index()
        {
            var users = db.NguoiDungs.OrderByDescending(x => x.Id).ToList();
            return View(users);
        }

        [Route("Create")]
        // GET: Admin/Nguoidung/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(NguoiDung user)
        {
            if (ModelState.IsValid)
            {
                var check = db.NguoiDungs.FirstOrDefault(s => s.TaiKhoan == user.TaiKhoan);
                if (check != null)
                {
                    ViewBag.Error = "Tên tài khoản này đã được sử dụng!";
                    return View(user);
                }

                user.MatKhau = BCrypt.Net.BCrypt.HashPassword(user.MatKhau);
                user.NgayTao = DateTime.Now;
                user.TrangThai = true;

                db.NguoiDungs.Add(user);
                db.SaveChanges();

                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        [Route("Edit")]
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var user = db.NguoiDungs.Find(id);
            return user == null ? NotFound() : View(user);
        }

        [Route("Edit")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(NguoiDung user)
        {
            if (ModelState.IsValid)
            {
                var oldUser = db.NguoiDungs.AsNoTracking().FirstOrDefault(x => x.Id == user.Id);
                if (oldUser != null)
                {
                    user.MatKhau = oldUser.MatKhau;
                    user.NgayTao = oldUser.NgayTao;
                }

                db.NguoiDungs.Update(user);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(user);
        }
        [Route("Delete")]
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var user = db.NguoiDungs.Find(id);
            return user == null ? NotFound() : View(user);
        }

        [Route("Delete")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await db.NguoiDungs.FindAsync(id);
            if (user != null)
            {
                var currentAdmin = HttpContext.Session.GetString("UserName");
                if (user.TaiKhoan == currentAdmin)
                {
                    TempData["Error"] = "Bạn không thể tự xóa tài khoản của chính mình!";
                    return RedirectToAction("Index");
                }

                db.NguoiDungs.Remove(user);
                await db.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }
}