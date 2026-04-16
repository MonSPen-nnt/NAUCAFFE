using System;
using System.Collections.Generic;

namespace Nau_Coffee_API.Models;

public partial class GiamGium
{
    public int Id { get; set; }

    public string? TenGiamGia { get; set; }

    public int? PhanTramGiam { get; set; }

    public DateTime? NgayBatDau { get; set; }

    public DateTime? NgayKetThuc { get; set; }

    public int? SanPhamId { get; set; }

    public virtual SanPham? SanPham { get; set; }
}
