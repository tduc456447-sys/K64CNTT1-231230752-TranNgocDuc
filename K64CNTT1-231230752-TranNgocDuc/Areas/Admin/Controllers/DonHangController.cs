using K64CNTT1_231230752_TranNgocDuc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace K64CNTT1_231230752_TranNgocDuc.Areas.Admin.Controllers
{
    [Area("admin")]
    [Route("admin/donhang")]
    public class DonHangController : Controller
    {
        private readonly N04banDienThoaiContext db;
        public DonHangController(N04banDienThoaiContext context) => db = context;

        // DANH SÁCH ĐƠN HÀNG (Phân trang + Lọc IsDelete)
        [Route("")]
        [Route("index")]
        public IActionResult Index(int? page)
        {
            int pageSize = 10;
            int pageNumber = page ?? 1;

            // QUAN TRỌNG: Chỉ lấy đơn chưa xóa (IsDelete != true)
            var query = db.DonHangs
                .Include(x => x.NguoiDung)
                .Where(x => x.IsDelete != true)
                .OrderByDescending(x => x.NgayDat);

            int totalItems = query.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            var orders = query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = totalPages;

            return View(orders);
        }

        // CHI TIẾT ĐƠN HÀNG
        [Route("details/{id}")]
        [HttpGet]
        public IActionResult Details(int id)
        {
            var donHang = db.DonHangs
                .Include(d => d.NguoiDung)
                .Include(d => d.ChiTietDonHangs)
                .ThenInclude(ct => ct.SanPham)
                .FirstOrDefault(x => x.Id == id && x.IsDelete != true);

            if (donHang == null) return NotFound();
            return View(donHang);
        }

        // CHỈNH SỬA TRẠNG THÁI ĐƠN HÀNG
        [Route("edit/{id}")]
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var donHang = db.DonHangs.FirstOrDefault(x => x.Id == id && x.IsDelete != true);
            if (donHang == null) return NotFound();
            return View(donHang);
        }

        [Route("edit/{id}")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DonHang donHang)
        {
            if (id != donHang.Id) return NotFound();

            // Loại bỏ validate NguoiDung vì mình chỉ cập nhật trạng thái
            ModelState.Remove("NguoiDung");

            if (ModelState.IsValid)
            {
                var oldOrder = await db.DonHangs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
                if (oldOrder == null) return NotFound();

                // Giữ nguyên các thông tin không được phép sửa từ Admin (Ngày đặt, Tổng tiền, User)
                donHang.NgayDat = oldOrder.NgayDat;
                donHang.TongTien = oldOrder.TongTien;
                donHang.NguoiDungId = oldOrder.NguoiDungId;
                donHang.IsDelete = oldOrder.IsDelete;

                db.DonHangs.Update(donHang);
                await db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(donHang);
        }

        [HttpGet]
        [Route("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var order = await db.DonHangs
                .Include(x => x.NguoiDung)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (order == null) return NotFound();

            return View(order);
        }

        [HttpPost, ActionName("Delete")]
        [Route("delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var order = await db.DonHangs.FindAsync(id);
            if (order != null)
            {
                order.IsDelete = true;
                db.Update(order);
                await db.SaveChangesAsync();
                TempData["Success"] = "Đã chuyển đơn hàng vào thùng rác!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}