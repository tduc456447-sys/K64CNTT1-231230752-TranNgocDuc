using K64CNTT1_231230752_TranNgocDuc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ClosedXML.Excel;
using System.IO;

namespace K64CNTT1_231230752_TranNgocDuc.Areas.Admin.Controllers
{
    [Area("admin")]
    [Route("admin")]
    public class HomeAdminController : Controller
    {
        private readonly N04banDienThoaiContext db;

        public HomeAdminController(N04banDienThoaiContext context)
        {
            db = context;
        }

        [Route("")]
        [Route("index")]
        public async Task<IActionResult> Index(string type = "month")
        {
            int trangThaiHoanThanh = 2; 

            ViewBag.TongDoanhThu = await db.DonHangs
                .Where(d => d.TrangThai == trangThaiHoanThanh)
                .SumAsync(d => (decimal?)d.TongTien) ?? 0;
            ViewBag.SoDonHang = await db.DonHangs.CountAsync();
            ViewBag.SoKhachHang = await db.NguoiDungs.CountAsync();
            ViewBag.SoSanPham = await db.SanPhams.CountAsync();

            var labels = new List<string>();
            var values = new List<decimal>();

            if (type == "day")
            {
                var startDate = DateTime.Now.Date.AddDays(-6);
                for (int i = 0; i < 7; i++)
                {
                    var date = startDate.AddDays(i);
                    labels.Add(date.ToString("dd/MM"));
                    values.Add(await db.DonHangs
                        .Where(d => d.NgayDat.Value.Date == date && d.TrangThai == trangThaiHoanThanh)
                        .SumAsync(d => (decimal?)d.TongTien) ?? 0);
                }
            }
            else
            {
                var currentMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                var startDate = currentMonth.AddMonths(-11);

                for (int i = 0; i < 12; i++)
                {
                    var month = startDate.AddMonths(i);
                    labels.Add("Tháng " + month.Month + "/" + month.Year);
                    values.Add(await db.DonHangs
                        .Where(d => d.NgayDat.Value.Month == month.Month &&
                                    d.NgayDat.Value.Year == month.Year &&
                                    d.TrangThai == trangThaiHoanThanh)
                        .SumAsync(d => (decimal?)d.TongTien) ?? 0);
                }
            }

            ViewBag.ChartLabels = labels;
            ViewBag.ChartValues = values;
            ViewBag.SelectedType = type;
            ViewBag.TopProducts = await db.ChiTietDonHangs
        .Include(ct => ct.SanPham)
        .GroupBy(ct => new { ct.SanPhamId, ct.SanPham.TenSp, ct.SanPham.HinhAnh })
        .Select(g => new {
            TenSp = g.Key.TenSp,
            HinhAnh = g.Key.HinhAnh,
            SoLuong = g.Sum(x => x.SoLuong),
            DoanhThu = g.Sum(x => x.SoLuong * x.DonGia)
        })
        .OrderByDescending(x => x.SoLuong)
        .Take(5)
        .ToListAsync();

            return View();
        }

        [Route("danhmucsanpham")]
        public IActionResult DanhMucSanPham(int? page, string search, int? hangId)
        {
            int pageSize = 10; 
            int pageNumber = page == null || page < 1 ? 1 : page.Value;

            var query = db.SanPhams.Include(x => x.HangSanXuat).AsNoTracking().AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(x => x.TenSp.Contains(search));
            }
            if (hangId.HasValue)
            {
                query = query.Where(x => x.HangSanXuatId == hangId);
            }
            int totalItems = query.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);
            var products = query
                .OrderByDescending(x => x.Id) 
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = totalPages;
            ViewBag.CurrentSearch = search;
            ViewBag.CurrentHangId = hangId;

            ViewBag.HangSanXuatId = new SelectList(db.HangSanXuats.ToList(), "Id", "TenHang", hangId);

            return View(products);
        }

        [Route("ExportExcel")]
        public async Task<IActionResult> ExportExcel()
        {
            var data = await db.DonHangs.Include(d => d.NguoiDung)
                .Where(d => d.IsDelete != true)
                .OrderByDescending(d => d.NgayDat)
                .ToListAsync();

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Danh sách đơn hàng");
                var currentRow = 1;

                worksheet.Cell(currentRow, 1).Value = "Mã Đơn";
                worksheet.Cell(currentRow, 2).Value = "Khách Hàng";
                worksheet.Cell(currentRow, 3).Value = "Ngày Đặt";
                worksheet.Cell(currentRow, 4).Value = "Tổng Tiền";
                worksheet.Cell(currentRow, 5).Value = "Trạng Thái";

                worksheet.Row(1).Style.Font.Bold = true;
                foreach (var item in data)
                {
                    currentRow++;
                    worksheet.Cell(currentRow, 1).Value = item.Id;
                    worksheet.Cell(currentRow, 2).Value = item.NguoiDung?.HoTen;
                    worksheet.Cell(currentRow, 3).Value = item.NgayDat.ToString();
                    worksheet.Cell(currentRow, 4).Value = item.TongTien;
                    worksheet.Cell(currentRow, 5).Value = item.TrangThai == 2 ? "Hoàn thành" : "Khác";
                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "BaoCaoDoanhThu.xlsx");
                }
            }
        }

        [Route("ThemSanPham")]
        [HttpGet]
        public IActionResult ThemSanPham()
        {
            ViewBag.HangSanXuatId = new SelectList(db.HangSanXuats.ToList(), "Id", "TenHang");
            return View();
        }

        [Route("ThemSanPham")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThemSanPham(SanPham sanPham, IFormFile AnhDaiDien)
        {
            if (ModelState.IsValid)
            {
                if (AnhDaiDien != null)
                {
                    string filename = Guid.NewGuid().ToString() + Path.GetExtension(AnhDaiDien.FileName);
                    string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", filename);
                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        await AnhDaiDien.CopyToAsync(stream);
                    }
                    sanPham.HinhAnh = filename;
                }

                db.SanPhams.Add(sanPham);
                await db.SaveChangesAsync();
                return RedirectToAction("DanhMucSanPham");
            }
            ViewBag.HangSanXuatId = new SelectList(db.HangSanXuats.ToList(), "Id", "TenHang", sanPham.HangSanXuatId);
            return View(sanPham);
        }
        [Route("SuaSanPham")]
        [HttpGet]
        public IActionResult SuaSanPham(int id)
        {
            var sanPham = db.SanPhams.Find(id);
            if (sanPham == null) return NotFound();

            ViewBag.HangSanXuatId = new SelectList(db.HangSanXuats.ToList(), "Id", "TenHang", sanPham.HangSanXuatId);
            return View(sanPham);
        }

        [Route("SuaSanPham")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(SanPham sanPham, IFormFile AnhDaiDien)
        {
            ModelState.Remove("HangSanXuat"); 
            ModelState.Remove("HinhAnh");      
            ModelState.Remove("AnhDaiDien");

            if (ModelState.IsValid)
            {
                try
                {
                    var oldItem = db.SanPhams.AsNoTracking().FirstOrDefault(x => x.Id == sanPham.Id);

                    if (AnhDaiDien != null)
                    {
                        string filename = Guid.NewGuid().ToString() + Path.GetExtension(AnhDaiDien.FileName);
                        string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", filename);
                        using (var stream = new FileStream(path, FileMode.Create))
                        {
                            await AnhDaiDien.CopyToAsync(stream);
                        }
                        sanPham.HinhAnh = filename;
                    }
                    else
                    {
                        if (oldItem != null)
                        {
                            sanPham.HinhAnh = oldItem.HinhAnh;
                        }
                    }

                    db.SanPhams.Update(sanPham);
                    await db.SaveChangesAsync();

                    return RedirectToAction("DanhMucSanPham");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi khi lưu: " + ex.Message);
                }
            }

            ViewBag.HangSanXuatId = new SelectList(db.HangSanXuats.ToList(), "Id", "TenHang", sanPham.HangSanXuatId);
            return View(sanPham);
        }
        [Route("ChiTietSanPham")]
        [HttpGet]
        public IActionResult ChiTietSanPham(int id)
        {
            var sanPham = db.SanPhams.Include(x => x.HangSanXuat).FirstOrDefault(x => x.Id == id);
            if (sanPham == null) return NotFound();
            return View(sanPham);
        }
        [Route("XoaSanPham")]
        [HttpGet]
        public IActionResult XoaSanPham(int id)
        {
            var sanPham = db.SanPhams.Include(x => x.HangSanXuat).FirstOrDefault(x => x.Id == id);
            if (sanPham == null) return NotFound();
            return View(sanPham);
        }

        [Route("XoaSanPham")]
        [HttpPost, ActionName("XoaSanPham")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XoaSanPhamConfirmed(int id)
        {
            var sanPham = await db.SanPhams.FindAsync(id);
            if (sanPham != null)
            {
                db.SanPhams.Remove(sanPham);
                await db.SaveChangesAsync();
            }
            return RedirectToAction("DanhMucSanPham");
        }
    }
}