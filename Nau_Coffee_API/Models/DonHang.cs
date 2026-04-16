using System;
using System.Collections.Generic;

namespace Nau_Coffee_API.Models;

public partial class DonHang
{
    public int Id { get; set; }

    public int? NguoiDungId { get; set; }

    public DateTime? NgayDat { get; set; }

    public string? TrangThai { get; set; }

    public decimal? TongTien { get; set; }

    public string? DiaChiGiaoHang { get; set; }

    public string? PhuongThucThanhToan { get; set; }

    public string? GhiChu { get; set; }

    public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();

    public virtual NguoiDung? NguoiDung { get; set; }
}
