using System;
using System.Collections.Generic;

namespace K64CNTT1_231230752_TranNgocDuc.Models;

public partial class AnhSanPham
{
    public int Id { get; set; }

    public int? SanPhamId { get; set; }

    public string UrlAnh { get; set; } = null!;

    public int? ThuTu { get; set; }

    public virtual SanPham? SanPham { get; set; }
}
