using System;
using System.Collections.Generic;

namespace K64CNTT1_231230752_TranNgocDuc.Models;

public partial class DonHang
{
    public int Id { get; set; }

    public int? NguoiDungId { get; set; }

    public DateTime? NgayDat { get; set; }

    public decimal? TongTien { get; set; }

    public string? NguoiNhan { get; set; }

    public string? Sdtnhan { get; set; }

    public string? DiaChiNhan { get; set; }

    public int? TrangThai { get; set; }

    public string? TrangThaiText { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? VoucherId { get; set; }

    public decimal? SoTienGiam { get; set; }

    public bool? IsDelete { get; set; }

    public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();

    public virtual ICollection<GiaoHang> GiaoHangs { get; set; } = new List<GiaoHang>();

    public virtual NguoiDung? NguoiDung { get; set; }

    public virtual ICollection<ThanhToan> ThanhToans { get; set; } = new List<ThanhToan>();

    public virtual Voucher? Voucher { get; set; }
}
