using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using K64CNTT1_231230752_TranNgocDuc.Models;
using Microsoft.AspNetCore.Mvc;

namespace K64CNTT1_231230752_TranNgocDuc.Controllers
{
    public class HomeController : Controller
    {
        private readonly N04banDienThoaiContext _context;

        public HomeController(N04banDienThoaiContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? page, string search, string filter)
        {
            var sanPhams = _context.SanPhams.AsQueryable();
            if (filter == "flashsale")
            {
                var now = DateTime.Now;
                var flashSaleIds = await _context.FlashSaleSanPhams
                    .Where(fs => fs.FlashSale.ThoiGianBatDau <= now && fs.FlashSale.ThoiGianKetThuc > now)
                    .Select(fs => fs.SanPhamId).ToListAsync();
                sanPhams = sanPhams.Where(p => flashSaleIds.Contains(p.Id));
            }
            ViewBag.LatestNews = await _context.TinTucs
                .Where(t => t.TrangThai == true)
                .OrderByDescending(t => t.NgayDang)
                .Take(3).ToListAsync();
            ViewBag.SuggestedProducts = await _context.SanPhams.OrderBy(x => Guid.NewGuid()).Take(4).ToListAsync();

            int pageSize = 10;
            int pageNumber = page ?? 1;
            var result = await sanPhams.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(await sanPhams.CountAsync() / (double)pageSize);
            ViewBag.Filter = filter;

            return View(result);
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var sanPham = await _context.SanPhams
                .FirstOrDefaultAsync(m => m.Id == id);

            if (sanPham == null) return NotFound();
            ViewBag.BinhLuan = await _context.BinhLuans
                .Where(b => b.SanPhamId == id && b.TrangThai == true)
                .OrderByDescending(b => b.NgayBinhLuan)
                .ToListAsync();

            return View(sanPham);
        }

        [HttpPost]
        public async Task<IActionResult> PostComment(int SanPhamId, string HoTen, string NoiDung)
        {
            var userName = HttpContext.Session.GetString("TenDangNhap");

            if (string.IsNullOrEmpty(userName))
            {
                return Json(new { success = false, redirectToLogin = true });
            }

            var comment = new BinhLuan
            {
                SanPhamId = SanPhamId,
                HoTen = userName,
                NoiDung = NoiDung,
                NgayBinhLuan = DateTime.Now,
                TrangThai = true,
                Rating = 5
            };

            _context.BinhLuans.Add(comment);
            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                hoTen = comment.HoTen,
                noiDung = comment.NoiDung,
                ngay = comment.NgayBinhLuan?.ToString("dd/MM/yyyy HH:mm")
            });
        }
    }
}