using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using K64CNTT1_231230752_TranNgocDuc.Models;

namespace K64CNTT1_231230752_TranNgocDuc.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/baohanh")]
    public class BaoHanhController : Controller
    {
        private readonly N04banDienThoaiContext _context;
        public BaoHanhController(N04banDienThoaiContext context) => _context = context;

        [Route("")]
        [Route("index")]
        public async Task<IActionResult> Index()
        {
            var list = await _context.BaoHanhs
                                     .Include(b => b.IdDiaChiBaoHanhNavigation)
                                     .ToListAsync();
            return View(list);
        }

        [Route("create")]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.ListDiaChi = await _context.DiaChiBaoHanhs.ToListAsync();
            return View();
        }

        [HttpPost]
        [Route("create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BaoHanh model)
        {
            if (ModelState.IsValid)
            {
                _context.BaoHanhs.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.ListDiaChi = await _context.DiaChiBaoHanhs.ToListAsync();
            return View(model);
        }
        [Route("edit/{id}")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.BaoHanhs.FindAsync(id);
            if (item == null) return NotFound();
            ViewBag.ListDiaChi = await _context.DiaChiBaoHanhs.ToListAsync();

            return View(item);
        }
        [Route("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.BaoHanhs.FindAsync(id);

            if (item != null)
            {
                _context.BaoHanhs.Remove(item);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Đã xóa gói bảo hành thành công!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}