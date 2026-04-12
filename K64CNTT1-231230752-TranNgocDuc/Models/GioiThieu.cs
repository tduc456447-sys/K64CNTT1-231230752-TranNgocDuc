using System;
using System.Collections.Generic;

namespace K64CNTT1_231230752_TranNgocDuc.Models;

public partial class GioiThieu
{
    public int Id { get; set; }

    public string? TieuDe { get; set; }

    public string? NoiDung { get; set; }

    public string? HinhAnh { get; set; }

    public DateTime? CreatedAt { get; set; }
}
