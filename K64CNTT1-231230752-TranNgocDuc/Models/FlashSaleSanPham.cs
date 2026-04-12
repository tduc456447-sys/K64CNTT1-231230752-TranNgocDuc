using System;
using System.Collections.Generic;

namespace K64CNTT1_231230752_TranNgocDuc.Models;

public partial class FlashSaleSanPham
{
    public int FlashSaleId { get; set; }

    public int SanPhamId { get; set; }

    public decimal? GiaGiam { get; set; }

    public int? SoLuongSale { get; set; }

    public virtual FlashSale FlashSale { get; set; } = null!;

    public virtual SanPham SanPham { get; set; } = null!;
}
