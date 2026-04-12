using System;
using System.Collections.Generic;

namespace K64CNTT1_231230752_TranNgocDuc.Models;

public partial class GiaoHang
{
    public int Id { get; set; }

    public int? DonHangId { get; set; }

    public string? TenNguoiNhan { get; set; }

    public string? Sdt { get; set; }

    public string? DiaChi { get; set; }

    public string? TrangThai { get; set; }

    public DateTime? NgayGiaoDuKien { get; set; }

    public DateTime? NgayGiaoThucTe { get; set; }

    public virtual DonHang? DonHang { get; set; }
}
