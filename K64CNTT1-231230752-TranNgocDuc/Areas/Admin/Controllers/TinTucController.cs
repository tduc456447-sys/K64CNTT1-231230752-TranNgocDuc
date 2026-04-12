using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using K64CNTT1_231230752_TranNgocDuc.Models;

namespace K64CNTT1_231230752_TranNgocDuc.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/tintuc")]
    public class TinTucController : Controller
    {
        private readonly N04banDienThoaiContext _context;
        public TinTucController(N04banDienThoaiContext context) => _context = context;

        [Route("")]
        [Route("index")]
        public async Task<IActionResult> Index()
        {
            // Sắp xếp theo ngày đăng mới nhất
            var news = await _context.TinTucs.OrderByDescending(x => x.NgayDang).ToListAsync();
            return View(news);
        }

        [Route("create")]
        [HttpGet]
        public IActionResult Create() => View();

        [Route("create")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TinTuc news)
        {
            if (ModelState.IsValid)
            {
                news.NgayDang = DateTime.Now;
                news.TrangThai = true;
                news.IsDeleted = false;

                _context.TinTucs.Add(news);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(news);
        }
        [Route("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var news = await _context.TinTucs.FindAsync(id);
            if (news != null)
            {
                _context.TinTucs.Remove(news);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}