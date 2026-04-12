using System;
using System.Collections.Generic;

namespace K64CNTT1_231230752_TranNgocDuc.Models;

public partial class SanPham
{
    public int Id { get; set; }

    public string TenSp { get; set; } = null!;

    public int? HangSanXuatId { get; set; }

    public string? HinhAnh { get; set; }

    public decimal GiaGoc { get; set; }

    public decimal GiaBan { get; set; }

    public int? SoLuongTon { get; set; }

    public string? ManHinh { get; set; }

    public string? Hdh { get; set; }

    public string? CameraSau { get; set; }

    public string? CameraTruoc { get; set; }

    public string? Cpu { get; set; }

    public string? Ram { get; set; }

    public string? DungLuongPin { get; set; }

    public string? MoTa { get; set; }

    public DateTime? NgayTao { get; set; }

    public bool? IsDeleted { get; set; }

    public virtual ICollection<AnhSanPham> AnhSanPhams { get; set; } = new List<AnhSanPham>();

    public virtual ICollection<BinhLuan> BinhLuans { get; set; } = new List<BinhLuan>();

    public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();

    public virtual ICollection<FlashSaleSanPham> FlashSaleSanPhams { get; set; } = new List<FlashSaleSanPham>();

    public virtual ICollection<GioHang> GioHangs { get; set; } = new List<GioHang>();

    public virtual HangSanXuat? HangSanXuat { get; set; }

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
}
