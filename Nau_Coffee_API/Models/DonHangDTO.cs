namespace Nau_Coffee_API.Models
{
    public class DonHangDTO
    {
        public int Id { get; set; }
        public DateTime? NgayDat { get; set; }
        public string? TrangThai { get; set; }
        public decimal? TongTien { get; set; }
        public string? DiaChiGiaoHang { get; set; }
        public string? PhuongThucThanhToan { get; set; }
        public string? GhiChu { get; set; }

        public List<ChiTietDonHangDTO> ChiTietDonHangs { get; set; } = new();
    }

    public class ChiTietDonHangDTO
    {
        public string TenSanPham { get; set; }
        public string? HinhAnh { get; set; }
        public string? TenSize { get; set; }
        public string? TenLuongDuong { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }

        public List<string> Toppings { get; set; } = new();
    }

}
