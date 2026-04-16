using System;
using System.Collections.Generic;

namespace Nau_Coffee_API.Models;

public partial class NguoiDung
{
    public int Id { get; set; }

    public string? HoTen { get; set; }

    public string? Email { get; set; }

    public string? MatKhau { get; set; }

    public string? SoDienThoai { get; set; }

    public string? VaiTro { get; set; }

    public DateTime? NgayTao { get; set; }

    public string? HinhAnh { get; set; }

    public virtual ICollection<DonHang> DonHangs { get; set; } = new List<DonHang>();

    public virtual ICollection<GioHang> GioHangs { get; set; } = new List<GioHang>();

    public virtual ICollection<ThongBao> ThongBaos { get; set; } = new List<ThongBao>();
}
