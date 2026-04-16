using System;
using System.Collections.Generic;

namespace Nau_Coffee_API.Models;

public partial class Topping
{
    public int Id { get; set; }

    public string? TenTopping { get; set; }

    public decimal? Gia { get; set; }

    public virtual ICollection<ChiTietDonHangTopping> ChiTietDonHangToppings { get; set; } = new List<ChiTietDonHangTopping>();

    public virtual ICollection<GioHangTopping> GioHangToppings { get; set; } = new List<GioHangTopping>();

    public virtual ICollection<SanPhamChiTiet> SanPhamChiTiets { get; set; } = new List<SanPhamChiTiet>();
}
