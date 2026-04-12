using System;
using System.Collections.Generic;

namespace K64CNTT1_231230752_TranNgocDuc.Models;

public partial class FlashSale
{
    public int Id { get; set; }

    public string? Ten { get; set; }

    public DateTime? ThoiGianBatDau { get; set; }

    public DateTime? ThoiGianKetThuc { get; set; }

    public virtual ICollection<FlashSaleSanPham> FlashSaleSanPhams { get; set; } = new List<FlashSaleSanPham>();
}
