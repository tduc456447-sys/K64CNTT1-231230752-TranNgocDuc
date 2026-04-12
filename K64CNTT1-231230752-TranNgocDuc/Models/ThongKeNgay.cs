using System;
using System.Collections.Generic;

namespace K64CNTT1_231230752_TranNgocDuc.Models;

public partial class ThongKeNgay
{
    public DateOnly Ngay { get; set; }

    public decimal? DoanhThu { get; set; }

    public int? SoDon { get; set; }

    public int? SoSanPhamBan { get; set; }
}
