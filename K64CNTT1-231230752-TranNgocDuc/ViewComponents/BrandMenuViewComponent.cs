using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using K64CNTT1_231230752_TranNgocDuc.Models;

namespace K64CNTT1_231230752_TranNgocDuc.ViewComponents
{
    public class BrandMenuViewComponent : ViewComponent
    {
        private readonly N04banDienThoaiContext _context;

        public BrandMenuViewComponent(N04banDienThoaiContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var brands = await _context.HangSanXuats.ToListAsync();
            return View(brands);
        }
    }
}