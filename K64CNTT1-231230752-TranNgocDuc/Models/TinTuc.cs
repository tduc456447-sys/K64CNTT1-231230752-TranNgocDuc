using System;
using System.Collections.Generic;

namespace K64CNTT1_231230752_TranNgocDuc.Models;

public partial class TinTuc
{
    public int Id { get; set; }

    public string? TieuDe { get; set; }

    public string? NoiDung { get; set; }

    public string? HinhAnh { get; set; }

    public DateTime? NgayDang { get; set; }

    public bool? TrangThai { get; set; }

    public bool? IsDeleted { get; set; }

    public string? MoTaNgan { get; set; }
}
