using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nau_Coffee_API.Models;

namespace Nau_Coffee_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChiTietSanPhamController : ControllerBase
    {
        private readonly CoffeeAppDb6Context _context;

        public ChiTietSanPhamController(CoffeeAppDb6Context context)
        {
            _context = context;
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSanPhamById(int id)
        {
            var sp = await _context.SanPhams
                .Include(x => x.DanhMuc)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (sp == null) return NotFound();

            return Ok(sp);
        }
        [HttpPost("TaoChiTiet")]
        public async Task<IActionResult> TaoChiTiet(SanPhamChiTiet model)
        {
            if (model.SanPhamId == null || model.SizeId == null || model.LuongDuongId == null)
                return BadRequest("Vui lòng chọn đầy đủ size, lượng đường");

            // Optional: kiểm tra xem chi tiết đã tồn tại chưa
            var existed = await _context.SanPhamChiTiets.FirstOrDefaultAsync(x =>
                x.SanPhamId == model.SanPhamId &&
                x.SizeId == model.SizeId &&
                x.LuongDuongId == model.LuongDuongId &&
                x.ToppingId == model.ToppingId
            );

            if (existed != null)
                return Ok(existed); // Đã có thì trả lại ID

            _context.SanPhamChiTiets.Add(model);
            await _context.SaveChangesAsync();

            return Ok(model);
        }
        [HttpGet("BySanPham/{id}")]
        public async Task<IActionResult> GetChiTietBySanPham(int id)
        {
            var result = await _context.SanPhamChiTiets
                .Where(ct => ct.SanPhamId == id)
                .Select(ct => new {
                    ct.Id,
                    ct.SanPhamId,
                    ct.SizeId,
                    ct.ToppingId,
                    ct.LuongDuongId,
                    ct.Gia
                }).ToListAsync();

            return Ok(result);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> PutChiTietSanPham(int id, SanPhamChiTiet updated)
        {
            var chiTiet = await _context.SanPhamChiTiets.FindAsync(id);
            if (chiTiet == null) return NotFound();

            // Cập nhật các trường cần thay đổi
            chiTiet.SizeId = updated.SizeId;
            chiTiet.ToppingId = updated.ToppingId;
            chiTiet.LuongDuongId = updated.LuongDuongId;
            chiTiet.Gia = updated.Gia; // có thể tính lại nếu cần

            await _context.SaveChangesAsync();
            return Ok(chiTiet);
        }
        [HttpPost("TaoBienThe")]
        public async Task<IActionResult> TaoBienThe(int sanPhamId)
        {
            // Kiểm tra sản phẩm có tồn tại không
            var sanPham = await _context.SanPhams.FindAsync(sanPhamId);
            if (sanPham == null)
            {
                return NotFound($"Sản phẩm với ID {sanPhamId} không tồn tại.");
            }

            // Lấy dữ liệu liên quan
            var sizes = await _context.Sizes.ToListAsync();
            var duongs = await _context.LuongDuongs.ToListAsync();
            var toppings = await _context.Toppings.ToListAsync();

            // Kiểm tra dữ liệu có đủ để tạo biến thể không
            if (!sizes.Any() || !duongs.Any() || !toppings.Any())
            {
                return BadRequest("Cần có đủ Size, Lượng Đường và Topping để tạo biến thể.");
            }

            int bienTheTaoMoi = 0;

            foreach (var size in sizes)
            {
                foreach (var duong in duongs)
                {
                    foreach (var topping in toppings)
                    {
                        var exist = await _context.SanPhamChiTiets.AnyAsync(x =>
                            x.SanPhamId == sanPhamId &&
                            x.SizeId == size.Id &&
                            x.LuongDuongId == duong.Id &&
                            x.ToppingId == topping.Id
                        );

                        if (!exist)
                        {
                            var newChiTiet = new SanPhamChiTiet
                            {
                                SanPhamId = sanPhamId,
                                SizeId = size.Id,
                                LuongDuongId = duong.Id,
                                ToppingId = topping.Id,
                                Gia = 35000 + (size.Id == 2 ? 5000 : 0) + (topping.Gia ?? 0)
                            };

                            _context.SanPhamChiTiets.Add(newChiTiet);
                            bienTheTaoMoi++;
                        }
                    }
                }
            }

            if (bienTheTaoMoi == 0)
            {
                return Ok("Không có biến thể mới nào được tạo (có thể đã tồn tại hết).");
            }

            await _context.SaveChangesAsync();
            return Ok($"Tạo {bienTheTaoMoi} biến thể thành công cho sản phẩm có ID {sanPhamId}.");
        }
        [HttpDelete("BySanPham/{sanPhamId}")]
        public async Task<IActionResult> DeleteAllChiTietBySanPham(int sanPhamId)
        {
            var chiTiets = await _context.SanPhamChiTiets
                .Where(c => c.SanPhamId == sanPhamId)
                .ToListAsync();

            if (!chiTiets.Any())
                return NotFound(new { message = "Không có biến thể nào để xóa." });

            _context.SanPhamChiTiets.RemoveRange(chiTiets);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Đã xóa {chiTiets.Count} biến thể." });
        }



    }
}
