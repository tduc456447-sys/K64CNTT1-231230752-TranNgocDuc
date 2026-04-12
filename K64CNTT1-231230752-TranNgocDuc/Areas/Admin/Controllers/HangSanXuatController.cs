using K64CNTT1_231230752_TranNgocDuc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace K64CNTT1_231230752_TranNgocDuc.Areas.Admin.Controllers
{
    [Area("admin")]
    [Route("admin/hangsanxuat")]
    public class HangSanXuatController : Controller
    {
        private readonly N04banDienThoaiContext db;
        public HangSanXuatController(N04banDienThoaiContext context) => db = context;
        [Route("")]
        [Route("index")]
        public IActionResult Index()
        {
            return View(db.HangSanXuats.ToList());
        }
        [Route("ThemHang")]
        [HttpGet]
        public IActionResult ThemHang() => View();

        [Route("ThemHang")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThemHang(HangSanXuat hang, IFormFile AnhDaiDien)
        {
            if (ModelState.IsValid)
            {
                if (AnhDaiDien != null)
                {
                    string filename = Path.GetFileName(AnhDaiDien.FileName);
                    string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", filename);
                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        await AnhDaiDien.CopyToAsync(stream);
                    }
                    hang.HinhAnh = filename;
                }
                db.HangSanXuats.Add(hang);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(hang);
        }
        [Route("SuaHang")]
        [HttpGet]
        public IActionResult SuaHang(int id)
        {
            var hang = db.HangSanXuats.Find(id);
            return hang == null ? NotFound() : View(hang);
        }

        [Route("SuaHang")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SuaHang(HangSanXuat hang, IFormFile AnhDaiDien)
        {
            ModelState.Remove("SanPhams"); 
            ModelState.Remove("HinhAnh");
            ModelState.Remove("AnhDaiDien");
            if (ModelState.IsValid)
            {
                var oldItem = db.HangSanXuats.AsNoTracking().FirstOrDefault(x => x.Id == hang.Id);

                if (AnhDaiDien != null)
                {
                    string filename = Guid.NewGuid().ToString() + Path.GetExtension(AnhDaiDien.FileName);
                    string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", filename);
                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        await AnhDaiDien.CopyToAsync(stream);
                    }
                    hang.HinhAnh = filename;
                }
                else
                {
                    if (oldItem != null)
                    {
                        hang.HinhAnh = oldItem.HinhAnh;
                    }
                }

                db.HangSanXuats.Update(hang);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            return View(hang);
        }
        [Route("XoaHang")]
        [HttpGet]
        public IActionResult XoaHang(int id)
        {
            var hang = db.HangSanXuats.Find(id);
            return hang == null ? NotFound() : View(hang);
        }

        [Route("XoaHang")]
        [HttpPost, ActionName("XoaHang")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XoaHangConfirmed(int id)
        {
            var hang = await db.HangSanXuats.FindAsync(id);
            if (hang != null)
            {
                if (db.SanPhams.Any(x => x.HangSanXuatId == id))
                {
                    TempData["Error"] = "Không thể xóa hãng này vì đang có sản phẩm!";
                    return RedirectToAction("Index");
                }

                db.HangSanXuats.Remove(hang);
                await db.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }
}