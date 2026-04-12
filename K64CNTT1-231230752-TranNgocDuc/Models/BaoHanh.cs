using System;
using System.Collections.Generic;

namespace K64CNTT1_231230752_TranNgocDuc.Models;

public partial class BaoHanh
{
    public int Id { get; set; }

    public string TenGoi { get; set; } = null!;

    public string? ThoiGian { get; set; }

    public string? DoiTuong { get; set; }

    public string? MoTa { get; set; }

    public string? HinhAnh { get; set; }

    public bool? TrangThai { get; set; }

    public int? IdDiaChiBaoHanh { get; set; }

    public virtual DiaChiBaoHanh? IdDiaChiBaoHanhNavigation { get; set; }
}
