using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using K64CNTT1_231230752_TranNgocDuc.Models;

namespace K64CNTT1_231230752_TranNgocDuc.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/flashsale")]
    public class FlashSaleController : Controller
    {
        private readonly N04banDienThoaiContext db;
        public FlashSaleController(N04banDienThoaiContext context) => db = context;

        [Route("")]
        [Route("index")]
        public async Task<IActionResult> Index()
        {
            var sales = await db.FlashSales.OrderByDescending(x => x.ThoiGianBatDau).ToListAsync();
            return View(sales);
        }

        [Route("create")]
        [HttpGet]
        public IActionResult Create() => View();

        [Route("create")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FlashSale model)
        {
            if (ModelState.IsValid)
            {
                db.FlashSales.Add(model);
                await db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [Route("add-product/{saleId}")]
        [HttpGet]
        public async Task<IActionResult> AddProduct(int saleId, string searchTerm, int? hangId)
        {
            ViewBag.Hangs = await db.HangSanXuats.ToListAsync();

            ViewBag.SaleId = saleId;
            var sale = await db.FlashSales.FindAsync(saleId);
            ViewBag.SaleName = sale?.Ten;

            var existingIds = await db.FlashSaleSanPhams
                                      .Where(f => f.FlashSaleId == saleId)
                                      .Select(f => f.SanPhamId)
                                      .ToListAsync();

            var query = db.SanPhams.Where(p => !existingIds.Contains(p.Id));

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(p => p.TenSp.Contains(searchTerm));
            }
            if (hangId.HasValue)
            {
                query = query.Where(p => p.Id == hangId);
            }

            var products = await query.ToListAsync();
            return View(products);
        }

        [Route("save-product")]
        [HttpPost]
        public async Task<IActionResult> SaveProduct(int saleId, int productId, decimal salePrice)
        {
            var item = new FlashSaleSanPham
            {
                FlashSaleId = saleId,
                SanPhamId = productId,
                GiaGiam = salePrice
            };

            db.FlashSaleSanPhams.Add(item);
            await db.SaveChangesAsync();

            return Json(new { success = true });
        }
        [Route("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var sale = await db.FlashSales.FindAsync(id);
            if (sale != null)
            {
                var items = db.FlashSaleSanPhams.Where(x => x.FlashSaleId == id);
                db.FlashSaleSanPhams.RemoveRange(items);

                db.FlashSales.Remove(sale);
                await db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}