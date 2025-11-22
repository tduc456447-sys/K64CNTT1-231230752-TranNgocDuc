using K64CNTT1_231230752_TranNgocDuc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace K64CNTT1_231230752_TranNgocDuc.ViewComponents
{
    public class CartViewComponent : ViewComponent
    {
        private readonly N04banDienThoaiContext _context;

        public CartViewComponent(N04banDienThoaiContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var userName = HttpContext.Session.GetString("UserName");
            int soLuong = 0;

            if (userName != null)
            {
                var user = _context.NguoiDungs.FirstOrDefault(u => u.TaiKhoan == userName);
                if (user != null)
                {
                    soLuong = _context.GioHangs
                        .Where(g => g.NguoiDungId == user.Id)
                        .Sum(g => g.SoLuong) ?? 0;
                }
            }
            return View(soLuong);
        }
    }
}