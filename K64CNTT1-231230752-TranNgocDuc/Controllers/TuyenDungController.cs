using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using K64CNTT1_231230752_TranNgocDuc.Models;

namespace K64CNTT1_231230752_TranNgocDuc.Controllers
{
    public class TuyenDungController : Controller
    {
        private readonly N04banDienThoaiContext _context;

        public TuyenDungController(N04banDienThoaiContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {

            var danhSachViecLam = await _context.TuyenDungs
                .Where(x => x.TrangThai == true)
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            return View(danhSachViecLam);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var congViec = await _context.TuyenDungs
                .FirstOrDefaultAsync(m => m.Id == id);

            if (congViec == null)
            {
                return NotFound();
            }

            return View(congViec);
        }
    }
}