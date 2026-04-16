using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nau_Coffee_API.Dtos;
using Nau_Coffee_API.Dtos.Nau_Coffee_API.Dtos;
using Nau_Coffee_API.Models;

namespace Nau_Coffee_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SanPhamController : ControllerBase
    {
        private readonly CoffeeAppDb6Context _context;

        public SanPhamController(CoffeeAppDb6Context context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SanPhamDto>>> GetSanPhams()
        {
            var result = await _context.SanPhams
                .Include(sp => sp.DanhMuc)
                .Select(sp => new SanPhamDto
                {
                    Id = sp.Id,
                    TenSanPham = sp.TenSanPham,
                    MoTa = sp.MoTa,
                    HinhAnh = sp.HinhAnh,
                    DanhMucId = (int)sp.DanhMucId,
                    TenDanhMuc = sp.DanhMuc.TenDanhMuc,
                    GiaThapNhat = (int?)_context.SanPhamChiTiets
                        .Where(ct => ct.SanPhamId == sp.Id)
                        .OrderBy(ct => ct.Gia)
                        .Select(ct => ct.Gia)
                        .FirstOrDefault()
                })
                .ToListAsync();

            return result;
        }



        // GET: api/SanPham/5
        // GET: api/SanPham/5
        [HttpGet("{id}")]
        public async Task<ActionResult<SanPhamDetailDto>> GetSanPham(int id)
        {
            var sp = await _context.SanPhams
                      
                .Include(sp => sp.DanhMuc)
                .FirstOrDefaultAsync(sp => sp.Id == id);

            if (sp == null)
                return NotFound();

            var giaThapNhat = await _context.SanPhamChiTiets
                .Where(ct => ct.SanPhamId == id && ct.Gia != null)
                .OrderBy(ct => ct.Gia)
                .Select(ct => ct.Gia)
                .FirstOrDefaultAsync();

            var dto = new SanPhamDetailDto
            {
                Id = sp.Id,
                TenSanPham = sp.TenSanPham,
                MoTa = sp.MoTa,
                HinhAnh = sp.HinhAnh,
                DanhMucId = sp.DanhMucId,
                TenDanhMuc = sp.DanhMuc?.TenDanhMuc,
                GiaThapNhat = giaThapNhat.HasValue ? (int?)giaThapNhat.Value : null
            };

            return dto;
        }


        // POST: api/SanPham
        [HttpPost]
        public async Task<ActionResult<SanPham>> PostSanPham(SanPham sp)
        {
            _context.SanPhams.Add(sp);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetSanPham), new { id = sp.Id }, sp);
        }

        // PUT: api/SanPham/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSanPham(int id, SanPham sp)
        {
            if (id != sp.Id)
                return BadRequest();

            _context.Entry(sp).State = EntityState.Modified;

            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.SanPhams.Any(e => e.Id == id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        // DELETE: api/SanPham/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSanPham(int id)
        {
            var sp = await _context.SanPhams.FindAsync(id);
            if (sp == null)
                return NotFound();

            _context.SanPhams.Remove(sp);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("search-detail")]
        public async Task<ActionResult<IEnumerable<object>>> SearchSanPhamDetail([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return BadRequest("Vui lòng nhập từ khóa tìm kiếm.");

            var results = await _context.SanPhams
                .Where(sp => sp.TenSanPham.Contains(keyword))
                .OrderBy(sp => sp.TenSanPham)
                .Select(sp => new
                {
                    sp.Id,
                    sp.TenSanPham,
                    sp.HinhAnh
                })
                .Take(10)
                .ToListAsync();

            return Ok(results);
        }

    }
}
