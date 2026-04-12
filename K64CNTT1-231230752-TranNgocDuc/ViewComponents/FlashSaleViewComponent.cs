using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using K64CNTT1_231230752_TranNgocDuc.Models;

namespace K64CNTT1_231230752_TranNgocDuc.ViewComponents
{
    public class FlashSaleViewComponent : ViewComponent
    {
        private readonly N04banDienThoaiContext _context;
        public FlashSaleViewComponent(N04banDienThoaiContext context) => _context = context;

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var now = DateTime.Now;
            var flashSale = await _context.FlashSales
                .Include(f => f.FlashSaleSanPhams)
                .ThenInclude(fs => fs.SanPham)
                .FirstOrDefaultAsync(f => f.ThoiGianBatDau <= now && f.ThoiGianKetThuc > now);

            return View(flashSale);
        }
    }
}