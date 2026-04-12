using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using K64CNTT1_231230752_TranNgocDuc.Models;

namespace K64CNTT1_231230752_TranNgocDuc.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/tuyendung")]
    public class TuyenDungController : Controller
    {
        private readonly N04banDienThoaiContext _context;
        public TuyenDungController(N04banDienThoaiContext context) => _context = context;

        [Route("")]
        [Route("index")]
        public async Task<IActionResult> Index()
        {
            var jobs = await _context.TuyenDungs.OrderByDescending(x => x.HanNop).ToListAsync();
            return View(jobs);
        }

        [Route("create")]
        [HttpGet]
        public IActionResult Create() => View();

        [Route("create")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TuyenDung job)
        {
            if (ModelState.IsValid)
            {
                job.TrangThai = true;
                _context.TuyenDungs.Add(job);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(job);
        }
        // GET: admin/tuyendung/edit/5
        [Route("edit/{id}")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var job = await _context.TuyenDungs.FindAsync(id);
            if (job == null)
            {
                return NotFound();
            }
            return View(job);
        }

        [Route("edit/{id}")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TuyenDung job)
        {
            if (id != job.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(job);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Cập nhật tin tuyển dụng thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.TuyenDungs.Any(e => e.Id == job.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(job);
        }

        [Route("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var job = await _context.TuyenDungs.FindAsync(id);
            if (job != null)
            {
                _context.TuyenDungs.Remove(job);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}