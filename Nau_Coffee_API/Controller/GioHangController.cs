using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nau_Coffee_API.Dtos;
using Nau_Coffee_API.Models;

namespace Nau_Coffee_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GioHangController : ControllerBase
    {
        private readonly CoffeeAppDb6Context _context;

        public GioHangController(CoffeeAppDb6Context context)
        {
            _context = context;
        }

        [HttpGet("ByNguoiDung/{nguoiDungId}")]
        public async Task<ActionResult<IEnumerable<object>>> GetGioHangByNguoiDung(int nguoiDungId)
        {
            var gioHangItems = await _context.GioHangs
                .Where(g => g.NguoiDungId == nguoiDungId)
                .Include(g => g.SanPham)
                .Include(g => g.Size)
                .Include(g => g.LuongDuong)
                .Include(g => g.SanPhamChiTiet)
                .Include(g => g.GioHangToppings)
                    .ThenInclude(gt => gt.Topping)
                .ToListAsync();

            var result = gioHangItems.Select(g => new
            {
                g.Id,
                g.SanPhamId,
                TenSanPham = g.SanPham?.TenSanPham,
                HinhAnh = g.SanPham?.HinhAnh,
                g.SizeId,
                TenSize = g.Size?.TenSize,
                g.LuongDuongId,
                TenLuongDuong = g.LuongDuong?.TenLuongDuong,
                g.SoLuong,
                g.SanPhamChiTietId,
                GiaSanPham = g.SanPhamChiTiet?.Gia ?? 0,

                // ✅ Danh sách topping trả về
                Toppings = g.GioHangToppings.Select(gt => new
                {
                    gt.Topping.Id,
                    gt.Topping.TenTopping,
                    gt.Topping.Gia
                }).ToList()
            });

            return Ok(result);
        }


        //[HttpPost("AddToCart")]
        //public async Task<IActionResult> AddToCart([FromBody] AddToCartRequest request)
        //{
        //    // 1. Tìm SanPhamChiTiet phù hợp
        //    var sanPhamChiTiet = await _context.SanPhamChiTiets.FirstOrDefaultAsync(s =>
        //        s.SanPhamId == request.SanPhamId &&
        //        s.SizeId == request.SizeId &&
        //        s.LuongDuongId == request.LuongDuongId
        //    );

        //    if (sanPhamChiTiet == null)
        //    {
        //        return BadRequest("Không tìm thấy SanPhamChiTiet phù hợp.");
        //    }

        //    // 2. Tạo bản ghi giỏ hàng
        //    var gioHang = new GioHang
        //    {
        //        NguoiDungId = request.NguoiDungId,
        //        SanPhamId = request.SanPhamId,
        //        SizeId = request.SizeId,
        //        LuongDuongId = request.LuongDuongId,
        //        SanPhamChiTietId = sanPhamChiTiet.Id,
        //        SoLuong = request.SoLuong
        //    };

        //    _context.GioHangs.Add(gioHang);
        //    await _context.SaveChangesAsync(); // Lưu để lấy Id

        //    // 3. Thêm topping nếu có
        //    if (request.ToppingIds != null && request.ToppingIds.Any())
        //    {
        //        foreach (var toppingId in request.ToppingIds)
        //        {
        //            _context.GioHangToppings.Add(new GioHangTopping
        //            {
        //                GioHangId = gioHang.Id,
        //                ToppingId = toppingId
        //            });
        //        }
        //        await _context.SaveChangesAsync();
        //    }

        //    return Ok(new { message = "Đã thêm vào giỏ hàng", gioHangId = gioHang.Id });
        //}
        [HttpPost("AddToCart")]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartRequest request)
        {
            var sanPhamChiTiet = await _context.SanPhamChiTiets.FirstOrDefaultAsync(s =>
                s.SanPhamId == request.SanPhamId &&
                s.SizeId == request.SizeId &&
                s.LuongDuongId == request.LuongDuongId
            );

            // 1. Kiểm tra sản phẩm đã tồn tại trong giỏ chưa (không xét topping)
            var gioHangList = await _context.GioHangs
      .Include(g => g.GioHangToppings)
      .Where(g =>
          g.NguoiDungId == request.NguoiDungId &&
          g.SanPhamId == request.SanPhamId &&
          g.SizeId == request.SizeId &&
          g.LuongDuongId == request.LuongDuongId &&
          g.SanPhamChiTietId == sanPhamChiTiet.Id
      )
      .ToListAsync();

            var existingItem = gioHangList.FirstOrDefault(g =>
                AreToppingsSame(request.ToppingIds, g.GioHangToppings.ToList())
            );


            if (existingItem != null)
            {
                // Nếu đã có thì cộng thêm số lượng
                existingItem.SoLuong += request.SoLuong;
                await _context.SaveChangesAsync();
                return Ok(new { message = "Đã cập nhật số lượng", gioHangId = existingItem.Id });
            }

            // 2. Tạo mới nếu chưa có
            var gioHang = new GioHang
            {
                NguoiDungId = request.NguoiDungId,
                SanPhamId = request.SanPhamId,
                SizeId = request.SizeId,
                LuongDuongId = request.LuongDuongId,
                SanPhamChiTietId = sanPhamChiTiet?.Id,
                SoLuong = request.SoLuong
            };
            _context.GioHangs.Add(gioHang);
            await _context.SaveChangesAsync();

            // 3. Thêm topping nếu có
            if (request.ToppingIds != null && request.ToppingIds.Any())
            {
                foreach (var toppingId in request.ToppingIds)
                {
                    _context.GioHangToppings.Add(new GioHangTopping
                    {
                        GioHangId = gioHang.Id,
                        ToppingId = toppingId
                    });
                }
                await _context.SaveChangesAsync();
            }

            return Ok(new { message = "Đã thêm vào giỏ hàng", gioHangId = gioHang.Id });
        }
        private bool AreToppingsSame(List<int> toppings1, List<GioHangTopping> toppings2)
        {
            if ((toppings1 == null || !toppings1.Any()) && (toppings2 == null || !toppings2.Any()))
                return true;

            if (toppings1 == null || toppings2 == null || toppings1.Count != toppings2.Count)
                return false;

            var ids1 = toppings1.OrderBy(x => x).ToList();
            var ids2 = toppings2.Select(t => t.ToppingId).OrderBy(x => x).ToList();

            return ids1.SequenceEqual(ids2);
        }


        [HttpDelete("DeleteByNguoiDung/{nguoiDungId}")]
        public async Task<IActionResult> DeleteCartByNguoiDung(int nguoiDungId)
        {
            // Lấy danh sách tất cả sản phẩm giỏ hàng theo người dùng
            var gioHangItems = await _context.GioHangs
                .Where(g => g.NguoiDungId == nguoiDungId)
                .Include(g => g.GioHangToppings) // Include topping nếu có
                .ToListAsync();

            if (!gioHangItems.Any())
            {
                return NotFound("Không có sản phẩm nào trong giỏ hàng của người dùng.");
            }

            // Xóa topping trước (nếu có)
            foreach (var item in gioHangItems)
            {
                _context.GioHangToppings.RemoveRange(item.GioHangToppings);
            }

            // Xóa sản phẩm trong giỏ
            _context.GioHangs.RemoveRange(gioHangItems);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Đã xóa toàn bộ giỏ hàng của người dùng." });
        }
        [HttpPut("UpdateSoLuong/{gioHangId}")]
        public async Task<IActionResult> UpdateSoLuong(int gioHangId, [FromBody] int newSoLuong)
        {
            var item = await _context.GioHangs.FindAsync(gioHangId);
            if (item == null)
                return NotFound();

            item.SoLuong = newSoLuong;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Đã cập nhật số lượng" });
        }
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> DeleteCartItem(int id)
        {
            var gioHang = await _context.GioHangs.FindAsync(id);
            if (gioHang == null) return NotFound();

            var toppings = _context.GioHangToppings.Where(t => t.GioHangId == id);
            _context.GioHangToppings.RemoveRange(toppings);
            _context.GioHangs.Remove(gioHang);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Đã xóa sản phẩm khỏi giỏ hàng" });
        }


    }
}