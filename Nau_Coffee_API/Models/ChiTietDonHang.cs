using System;
using System.Collections.Generic;

namespace Nau_Coffee_API.Models;

public partial class ChiTietDonHang
{
    public int Id { get; set; }

    public int? DonHangId { get; set; }

    public int? SanPhamChiTietId { get; set; }

    public int? SoLuong { get; set; }

    public decimal? DonGia { get; set; }

    public virtual ICollection<ChiTietDonHangTopping> ChiTietDonHangToppings { get; set; } = new List<ChiTietDonHangTopping>();

    public virtual DonHang? DonHang { get; set; }

    public virtual SanPhamChiTiet? SanPhamChiTiet { get; set; }
}
