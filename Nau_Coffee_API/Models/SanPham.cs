using System;
using System.Collections.Generic;

namespace Nau_Coffee_API.Models;

public partial class SanPham
{
    public int Id { get; set; }

    public string? TenSanPham { get; set; }

    public string? MoTa { get; set; }

    public string? HinhAnh { get; set; }

    public int? DanhMucId { get; set; }
   
    public virtual DanhMuc? DanhMuc { get; set; }

    public virtual ICollection<GiamGium> GiamGia { get; set; } = new List<GiamGium>();

    public virtual ICollection<GioHang> GioHangs { get; set; } = new List<GioHang>();

    public virtual ICollection<SanPhamChiTiet> SanPhamChiTiets { get; set; } = new List<SanPhamChiTiet>();
}
