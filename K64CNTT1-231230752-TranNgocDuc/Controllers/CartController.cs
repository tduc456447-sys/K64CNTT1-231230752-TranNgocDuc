using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using K64CNTT1_231230752_TranNgocDuc.Models;

namespace K64CNTT1_231230752_TranNgocDuc.Controllers
{
    public class CartController : Controller
    {
        private readonly N04banDienThoaiContext _context;

        public CartController(N04banDienThoaiContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("TenDangNhap")))
            {
                return RedirectToAction("Login", "Access");
            }

            var cartItems = await _context.GioHangs
                .Include(g => g.SanPham)
                .ToListAsync();
            return View(cartItems);
        }
        [HttpPost]
        public IActionResult ProcessCheckout(string HoTen, string Sdt, string DiaChi, decimal FinalTotal)
        {
            ViewBag.HoTen = HoTen;
            ViewBag.Sdt = Sdt;
            ViewBag.DiaChi = DiaChi;
            ViewBag.FinalTotal = FinalTotal;

            return View("ConfirmQR");
        }
        public async Task<IActionResult> Success()
        {
            var allItems = await _context.GioHangs.ToListAsync();
            if (allItems.Any())
            {
                _context.GioHangs.RemoveRange(allItems);
                await _context.SaveChangesAsync();
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int id, int quantity)
        {
            var item = await _context.GioHangs.FindAsync(id);
            if (item != null && quantity > 0)
            {
                item.SoLuong = quantity;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> RemoveFromCart(int id)
        {
            var item = await _context.GioHangs.FindAsync(id);
            if (item != null)
            {
                _context.GioHangs.Remove(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}