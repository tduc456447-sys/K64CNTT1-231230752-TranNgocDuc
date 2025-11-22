using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using K64CNTT1_231230752_TranNgocDuc.Models;
using Microsoft.AspNetCore.Mvc;

namespace K64CNTT1_231230752_TranNgocDuc.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly N04banDienThoaiContext _context;

        public HomeController(ILogger<HomeController> logger, N04banDienThoaiContext context)
        {
            _logger = logger;
            _context = context;
        }
        public async Task<IActionResult> Index(int? page, string search, string company)
        {
            var products = _context.SanPhams.Include(s => s.HangSanXuat).AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                products = products.Where(p => p.TenSp.Contains(search));
            }
            if (!string.IsNullOrEmpty(company))
            {
                products = products.Where(p => p.HangSanXuat.TenHang == company);
            }
            int pageSize = 10;
            int pageNumber = page ?? 1;
            int totalItems = await products.CountAsync();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var result = await products.Skip((pageNumber - 1) * pageSize)
                                       .Take(pageSize)
                                       .ToListAsync();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = totalPages;

            ViewBag.Search = search;
            ViewBag.Company = company;

            return View(result);
        }


        public async Task<IActionResult> Details(int? id)
        {
        if (id == null || _context.SanPhams == null)
        {
            return NotFound();
        }

        var sanPham = await _context.SanPhams
            .Include(s => s.HangSanXuat)
            .Include(s => s.AnhSanPhams)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (sanPham == null)
        {
            return NotFound();
        }

        return View(sanPham);
    }

    public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}