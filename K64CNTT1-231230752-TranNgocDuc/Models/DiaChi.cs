using System;
using System.Collections.Generic;

namespace K64CNTT1_231230752_TranNgocDuc.Models;

public partial class DiaChi
{
    public int Id { get; set; }

    public int? NguoiDungId { get; set; }

    public string? DiaChi1 { get; set; }

    public bool? IsDefault { get; set; }

    public virtual NguoiDung? NguoiDung { get; set; }
}
