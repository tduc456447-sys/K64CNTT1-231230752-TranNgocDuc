using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using K64CNTT1_231230752_TranNgocDuc.Models;

namespace K64CNTT1_231230752_TranNgocDuc.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/voucher")]
    public class VoucherController : Controller
    {
        private readonly N04banDienThoaiContext _context;

        public VoucherController(N04banDienThoaiContext context)
        {
            _context = context;
        }

        [Route("")]
        [Route("index")]
        public async Task<IActionResult> Index()
        {
            var vouchers = await _context.Vouchers.ToListAsync();
            return View(vouchers);
        }

        [Route("create")]
        [HttpGet]
        public IActionResult Create() => View();

        [Route("create")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Voucher voucher)
        {
            if (ModelState.IsValid)
            {
                _context.Vouchers.Add(voucher);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(voucher);
        }
        [Route("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Vouchers.FindAsync(id);
            if (item != null)
            {
                _context.Vouchers.Remove(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}