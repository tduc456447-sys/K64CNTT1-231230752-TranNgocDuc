using System;
using System.Collections.Generic;

namespace K64CNTT1_231230752_TranNgocDuc.Models;

public partial class ThanhToan
{
    public int Id { get; set; }

    public int? DonHangId { get; set; }

    public string? PhuongThuc { get; set; }

    public string? TrangThai { get; set; }

    public string? MaGiaoDich { get; set; }

    public decimal? SoTien { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual DonHang? DonHang { get; set; }
}
