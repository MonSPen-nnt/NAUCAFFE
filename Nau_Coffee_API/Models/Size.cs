using System;
using System.Collections.Generic;

namespace Nau_Coffee_API.Models;

public partial class Size
{
    public int Id { get; set; }

    public string? TenSize { get; set; }

    public double? GiaCoBan { get; set; }

    public virtual ICollection<GioHang> GioHangs { get; set; } = new List<GioHang>();

    public virtual ICollection<SanPhamChiTiet> SanPhamChiTiets { get; set; } = new List<SanPhamChiTiet>();
}
