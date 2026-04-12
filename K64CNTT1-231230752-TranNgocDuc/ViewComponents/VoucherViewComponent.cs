using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using K64CNTT1_231230752_TranNgocDuc.Models;

namespace K64CNTT1_231230752_TranNgocDuc.ViewComponents
{
    public class VoucherViewComponent : ViewComponent
    {
        private readonly N04banDienThoaiContext _context;
        public VoucherViewComponent(N04banDienThoaiContext context) => _context = context;

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var vouchers = await _context.Vouchers
                .Where(v => v.TrangThai == true && v.NgayKetThuc >= DateTime.Now)
                .ToListAsync();
            return View(vouchers);
        }
    }
}