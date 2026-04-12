using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using K64CNTT1_231230752_TranNgocDuc.Models;

namespace K64CNTT1_231230752_TranNgocDuc.Controllers
{
    public class BaoHanhController : Controller
    {
        private readonly N04banDienThoaiContext _context;

        public BaoHanhController(N04banDienThoaiContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            ViewBag.GoiBaoHanh = await _context.BaoHanhs.Where(x => x.TrangThai == true).ToListAsync();

            var diaChis = await _context.DiaChiBaoHanhs.Where(x => x.TrangThai == true).ToListAsync();
            return View(diaChis);
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var bh = await _context.BaoHanhs.FirstOrDefaultAsync(m => m.Id == id);
            if (bh == null) return NotFound();

            return View(bh);
        }
    }
}