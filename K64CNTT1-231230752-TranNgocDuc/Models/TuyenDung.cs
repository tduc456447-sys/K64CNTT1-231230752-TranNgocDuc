using System;
using System.Collections.Generic;

namespace K64CNTT1_231230752_TranNgocDuc.Models;

public partial class TuyenDung
{
    public int Id { get; set; }

    public string TieuDe { get; set; } = null!;

    public string? ViTri { get; set; }

    public string? MucLuong { get; set; }

    public string? DiaDiem { get; set; }

    public DateTime? HanNop { get; set; }

    public string? MoTaNgan { get; set; }

    public string? NoiDung { get; set; }

    public string? HinhAnh { get; set; }

    public bool? TrangThai { get; set; }
}
