using System;
using System.Collections.Generic;

namespace K64CNTT1_231230752_TranNgocDuc.Models;

public partial class HangSanXuat
{
    public int Id { get; set; }

    public string TenHang { get; set; } = null!;

    public string? HinhAnh { get; set; }

    public virtual ICollection<SanPham> SanPhams { get; set; } = new List<SanPham>();
}
