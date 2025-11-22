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


        public IActionResult Index()
        {

            var userName = HttpContext.Session.GetString("UserName");
            if (userName == null)
            {
                return RedirectToAction("Login", "Access");
            }

            var user = _context.NguoiDungs.FirstOrDefault(u => u.TaiKhoan == userName);

            var cartItems = _context.GioHangs
                .Include(g => g.SanPham) 
                .Where(g => g.NguoiDungId == user.Id)
                .ToList();

            return View(cartItems);
        }

        public IActionResult AddToCart(int sanPhamId, int quantity = 1)
        {
            var userName = HttpContext.Session.GetString("UserName");
            if (userName == null) return RedirectToAction("Login", "Access");

            var user = _context.NguoiDungs.FirstOrDefault(u => u.TaiKhoan == userName);
            var product = _context.SanPhams.Find(sanPhamId);

            if (product == null) return NotFound();
            var cartItem = _context.GioHangs
                .FirstOrDefault(c => c.NguoiDungId == user.Id && c.SanPhamId == sanPhamId);

            if (cartItem != null)
            {
                cartItem.SoLuong += quantity;
                _context.GioHangs.Update(cartItem);
            }
            else
            {
                var newItem = new GioHang
                {
                    NguoiDungId = user.Id,
                    SanPhamId = sanPhamId,
                    SoLuong = quantity,
                    NgayThem = DateTime.Now
                };
                _context.GioHangs.Add(newItem);
            }

            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult RemoveFromCart(int id)
        {
            var cartItem = _context.GioHangs.Find(id);
            if (cartItem != null)
            {
                _context.GioHangs.Remove(cartItem);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult UpdateQuantity(int id, int quantity)
        {
            var cartItem = _context.GioHangs.Find(id);
            if (cartItem != null)
            {
                if (quantity > 0)
                {
                    cartItem.SoLuong = quantity;
                    _context.GioHangs.Update(cartItem);
                }
                else
                {
                    _context.GioHangs.Remove(cartItem);
                }
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}