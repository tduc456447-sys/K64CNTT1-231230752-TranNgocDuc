using System;
using System.Collections.Generic;

namespace K64CNTT1_231230752_TranNgocDuc.Models;

public partial class BinhLuan
{
    public int Id { get; set; }

    public int SanPhamId { get; set; }

    public string HoTen { get; set; } = null!;

    public string NoiDung { get; set; } = null!;

    public DateTime? NgayBinhLuan { get; set; }

    public int? Rating { get; set; }

    public bool? TrangThai { get; set; }

    public virtual SanPham SanPham { get; set; } = null!;
}
