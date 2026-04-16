using System;
using System.Collections.Generic;

namespace Nau_Coffee_API.Models;

public partial class GioHang
{
    public int Id { get; set; }

    public int? NguoiDungId { get; set; }

    public int? SanPhamChiTietId { get; set; }

    public int? SoLuong { get; set; }

    public int? SanPhamId { get; set; }

    public int? SizeId { get; set; }

    public int? LuongDuongId { get; set; }

    public virtual ICollection<GioHangTopping> GioHangToppings { get; set; } = new List<GioHangTopping>();

    public virtual LuongDuong? LuongDuong { get; set; }

    public virtual NguoiDung? NguoiDung { get; set; }

    public virtual SanPham? SanPham { get; set; }

    public virtual SanPhamChiTiet? SanPhamChiTiet { get; set; }

    public virtual Size? Size { get; set; }
}
