using System;
using System.Collections.Generic;

namespace K64CNTT1_231230752_TranNgocDuc.Models;

public partial class DiaChiBaoHanh
{
    public int Id { get; set; }

    public string TenCuaHang { get; set; } = null!;

    public string? DiaChi { get; set; }

    public string? SoDienThoai { get; set; }

    public string? BanDoUrl { get; set; }

    public bool? TrangThai { get; set; }

    public string? MoTaChiTiet { get; set; }

    public virtual ICollection<BaoHanh> BaoHanhs { get; set; } = new List<BaoHanh>();
}
