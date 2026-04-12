using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using K64CNTT1_231230752_TranNgocDuc.Models;

namespace K64CNTT1_231230752_TranNgocDuc.Controllers
{
    public class TinTucController : Controller
    {
        private readonly N04banDienThoaiContext _context;

        public TinTucController(N04banDienThoaiContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var listNews = await _context.TinTucs
                .Where(t => t.TrangThai == true && t.IsDeleted == false)
                .OrderByDescending(t => t.NgayDang)
                .ToListAsync();
            return View(listNews);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var news = await _context.TinTucs.FirstOrDefaultAsync(m => m.Id == id);

            if (news == null) return NotFound();

            return View(news);
        }
    }
}