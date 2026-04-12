using System;
using System.Collections.Generic;

namespace K64CNTT1_231230752_TranNgocDuc.Models;

public partial class LichSuXem
{
    public int Id { get; set; }

    public int? NguoiDungId { get; set; }

    public int? SanPhamId { get; set; }

    public DateTime? ThoiGian { get; set; }
}
