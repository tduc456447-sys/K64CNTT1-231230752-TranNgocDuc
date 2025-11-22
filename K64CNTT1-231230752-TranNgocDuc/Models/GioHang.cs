using System;
using System.Collections.Generic;

namespace K64CNTT1_231230752_TranNgocDuc.Models;

public partial class GioHang
{
    public int Id { get; set; }

    public int? NguoiDungId { get; set; }

    public int? SanPhamId { get; set; }

    public int? SoLuong { get; set; }

    public DateTime? NgayThem { get; set; }

    public virtual NguoiDung? NguoiDung { get; set; }

    public virtual SanPham? SanPham { get; set; }
}
