using System;
using System.Collections.Generic;

namespace Nau_Coffee_API.Models;

public partial class SanPhamChiTiet
{
    public int Id { get; set; }

    public int? SanPhamId { get; set; }

    public int? SizeId { get; set; }

    public int? ToppingId { get; set; }

    public int? LuongDuongId { get; set; }

    public decimal? Gia { get; set; }

    public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();

    public virtual ICollection<GioHang> GioHangs { get; set; } = new List<GioHang>();

    public virtual LuongDuong? LuongDuong { get; set; }

    public virtual SanPham? SanPham { get; set; }

    public virtual Size? Size { get; set; }

    public virtual Topping? Topping { get; set; }
}
