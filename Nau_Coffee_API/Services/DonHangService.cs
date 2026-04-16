using Microsoft.EntityFrameworkCore;
using Nau_Coffee_API.Dtos;
using Nau_Coffee_API.Models;

namespace Nau_Coffee_API.Services
{
    public class DonHangService
    {
        private readonly CoffeeAppDb6Context _context;

        public DonHangService(CoffeeAppDb6Context context)
        {
            _context = context;
        }

        public async Task<bool> CheckoutDonHangAsync(DonHangCheckoutDTO dto)
        {
            var gioHangs = await _context.GioHangs
                .Include(g => g.SanPhamChiTiet)
                .Include(g => g.GioHangToppings)
                .Where(g => g.NguoiDungId == dto.NguoiDungId)
                .ToListAsync();

            if (!gioHangs.Any()) return false;

            var donHang = new DonHang
            {
                NguoiDungId = dto.NguoiDungId,
                NgayDat = DateTime.Now,
                TrangThai = "Chờ xác nhận",
                DiaChiGiaoHang = dto.DiaChiGiaoHang,
                PhuongThucThanhToan = dto.PhuongThucThanhToan,
                GhiChu = dto.GhiChu,
                TongTien = 0,
            };

            _context.DonHangs.Add(donHang);
            await _context.SaveChangesAsync();

            decimal tongTien = 0;

            foreach (var item in gioHangs)
            {
                var giaSanPham = item.SanPhamChiTiet?.Gia ?? 0;
                var soLuong = item.SoLuong ?? 1;

                var toppingIds = item.GioHangToppings.Select(t => t.ToppingId).ToList();
                var toppings = await _context.Toppings.Where(t => toppingIds.Contains(t.Id)).ToListAsync();
                var tongTopping = toppings.Sum(t => t.Gia ?? 0);

                var donGia = (giaSanPham + tongTopping) * soLuong;
                tongTien += donGia;

                var chiTiet = new ChiTietDonHang
                {
                    DonHangId = donHang.Id,
                    SanPhamChiTietId = item.SanPhamChiTietId,
                    SoLuong = soLuong,
                    DonGia = donGia
                };

                _context.ChiTietDonHangs.Add(chiTiet);
                await _context.SaveChangesAsync();

                foreach (var topping in item.GioHangToppings)
                {
                    var chiTietTopping = new ChiTietDonHangTopping
                    {
                        ChiTietDonHangId = chiTiet.Id,
                        ToppingId = topping.ToppingId
                    };
                    _context.ChiTietDonHangToppings.Add(chiTietTopping);
                }
            }

            // Xóa toàn bộ giỏ hàng
            _context.GioHangToppings.RemoveRange(
                _context.GioHangToppings.Where(x => gioHangs.Select(g => g.Id).Contains(x.GioHangId)));

            _context.GioHangs.RemoveRange(gioHangs);

            donHang.TongTien = tongTien;
            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<List<DonHangDTO>> GetDonHangsByNguoiDungAsync(int nguoiDungId)
        {
            var donHangs = await _context.DonHangs
                .Include(d => d.ChiTietDonHangs)
                    .ThenInclude(ct => ct.SanPhamChiTiet)
                        .ThenInclude(spct => spct.SanPham)
                .Include(d => d.ChiTietDonHangs)
                    .ThenInclude(ct => ct.SanPhamChiTiet)
                        .ThenInclude(spct => spct.Size)
                .Include(d => d.ChiTietDonHangs)
                    .ThenInclude(ct => ct.SanPhamChiTiet)
                        .ThenInclude(spct => spct.LuongDuong)
                .Include(d => d.ChiTietDonHangs)
                    .ThenInclude(ct => ct.ChiTietDonHangToppings)
                        .ThenInclude(ctt => ctt.Topping)
                .Where(d => d.NguoiDungId == nguoiDungId)
                .OrderByDescending(d => d.NgayDat)
                .ToListAsync();

            var result = donHangs.Select(d => new DonHangDTO
            {
                Id = d.Id,
                NgayDat = d.NgayDat,
                TrangThai = d.TrangThai,
                TongTien = d.TongTien,
                DiaChiGiaoHang = d.DiaChiGiaoHang,
                PhuongThucThanhToan = d.PhuongThucThanhToan,
                GhiChu = d.GhiChu,
                ChiTietDonHangs = d.ChiTietDonHangs.Select(ct => new ChiTietDonHangDTO
                {
                    TenSanPham = ct.SanPhamChiTiet?.SanPham?.TenSanPham ?? "",
                    HinhAnh = ct.SanPhamChiTiet?.SanPham?.HinhAnh,
                    TenSize = ct.SanPhamChiTiet?.Size?.TenSize,
                    TenLuongDuong = ct.SanPhamChiTiet?.LuongDuong?.TenLuongDuong,
                    SoLuong = ct.SoLuong ?? 1,
                    DonGia = ct.DonGia ?? 0,
                    Toppings = ct.ChiTietDonHangToppings.Select(t => t.Topping.TenTopping).ToList()
                }).ToList()
            }).ToList();

            return result;
        }

    }

}
