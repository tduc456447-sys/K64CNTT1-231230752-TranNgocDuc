using K64CNTT1_231230752_TranNgocDuc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace K64CNTT1_231230752_TranNgocDuc.Areas.Admin.Controllers
{
    [Area("admin")]
    [Route("admin")]
    public class HomeAdminController : Controller
    {
        private readonly N04banDienThoaiContext db;

        public override void OnActionExecuting(Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext context)
        {
            if (HttpContext.Session.GetString("UserName") == null || HttpContext.Session.GetInt32("Role") != 1)
            {
                context.Result = new RedirectToActionResult("Login", "Access", new { area = "" });
            }

            base.OnActionExecuting(context);
        }
        public HomeAdminController(N04banDienThoaiContext context)
        {
            db = context;
        }

        [Route("")]
        [Route("index")]
        public IActionResult Index()
        {
            return View();
        }
        [Route("danhmucsanpham")]
        public IActionResult DanhMucSanPham(int? page)
        {
            int pageSize = 10;
            int pageNumber = page == null || page < 1 ? 1 : page.Value;
            var lstSanPham = db.SanPhams.AsNoTracking().OrderBy(x => x.Id);

            int totalItems = lstSanPham.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            var products = lstSanPham
                .Include(x => x.HangSanXuat)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = totalPages;

            return View(products);
        }

        [Route("ThemSanPham")]
        [HttpGet]
        public IActionResult ThemSanPham()
        {
            ViewBag.HangSanXuatId = new SelectList(db.HangSanXuats.ToList(), "Id", "TenHang");
            return View();
        }

        [Route("ThemSanPham")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThemSanPham(SanPham sanPham, IFormFile AnhDaiDien)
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
                    sanPham.HinhAnh = filename;
                }
                db.SanPhams.Add(sanPham);
                await db.SaveChangesAsync();
                return RedirectToAction("DanhMucSanPham");
            }
            ViewBag.HangSanXuatId = new SelectList(db.HangSanXuats.ToList(), "Id", "TenHang", sanPham.HangSanXuatId);
            return View(sanPham);
        }
        [Route("SuaSanPham")]
        [HttpGet]
        public IActionResult SuaSanPham(int id)
        {
            var sanPham = db.SanPhams.Find(id);
            if (sanPham == null) return NotFound();
            ViewBag.HangSanXuatId = new SelectList(db.HangSanXuats.ToList(), "Id", "TenHang", sanPham.HangSanXuatId);
            return View(sanPham);
        }

        [Route("SuaSanPham")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(SanPham sanPham, IFormFile AnhDaiDien)
        {
            if (ModelState.IsValid)
            {
                var oldItem = db.SanPhams.AsNoTracking().FirstOrDefault(x => x.Id == sanPham.Id);
                if (AnhDaiDien != null)
                {
                    string filename = Path.GetFileName(AnhDaiDien.FileName);
                    string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", filename);
                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        await AnhDaiDien.CopyToAsync(stream);
                    }
                    sanPham.HinhAnh = filename;
                }
                else
                {
                    if (oldItem != null) sanPham.HinhAnh = oldItem.HinhAnh;
                }
                db.SanPhams.Update(sanPham);
                await db.SaveChangesAsync();
                return RedirectToAction("DanhMucSanPham");
            }
            ViewBag.HangSanXuatId = new SelectList(db.HangSanXuats.ToList(), "Id", "TenHang", sanPham.HangSanXuatId);
            return View(sanPham);
        }

        // Đường dẫn: /admin/XoaSanPham
        [Route("XoaSanPham")]
        [HttpGet]
        public IActionResult XoaSanPham(int id)
        {
            var sanPham = db.SanPhams.Include(x => x.HangSanXuat).FirstOrDefault(x => x.Id == id);
            if (sanPham == null) return NotFound();
            return View(sanPham);
        }

        [Route("XoaSanPham")]
        [HttpPost, ActionName("XoaSanPham")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sanPham = await db.SanPhams.FindAsync(id);
            if (sanPham != null)
            {
                db.SanPhams.Remove(sanPham);
                await db.SaveChangesAsync();
            }
            return RedirectToAction("DanhMucSanPham");
        }

        // Đường dẫn: /admin/ChiTietSanPham
        [Route("ChiTietSanPham")]
        [HttpGet]
        public IActionResult ChiTietSanPham(int id)
        {
            var sanPham = db.SanPhams.Include(x => x.HangSanXuat).FirstOrDefault(x => x.Id == id);
            if (sanPham == null) return NotFound();
            return View(sanPham);
        }
    }
}