using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nau_Coffee_API.Models;

namespace Nau_Coffee_API.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class BanTinController : ControllerBase
    {
        private readonly CoffeeAppDb6Context _context;

        public BanTinController(CoffeeAppDb6Context context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult<BanTin>> PostBanTin(BanTin banTin)
        {
            banTin.NgayTao ??= DateTime.Now; // Nếu chưa có thì tự gán ngày tạo

            _context.BanTins.Add(banTin);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetBanTin), new { id = banTin.Id }, banTin);
        }
        // GET: api/BanTin
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BanTin>>> GetBanTin()
        {
            return await _context.BanTins.ToListAsync();
        }

        // GET: api/BanTin/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BanTin>> GetBanTin(int id)
        {
            var banTin = await _context.BanTins.FindAsync(id);

            if (banTin == null)
            {
                return NotFound();
            }

            return banTin;
        }

        // PUT: api/BanTin/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBanTin(int id, BanTin banTin)
        {
            if (id != banTin.Id)
            {
                return BadRequest();
            }

            _context.Entry(banTin).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BanTinExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/BanTin/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBanTin(int id)
        {
            var banTin = await _context.BanTins.FindAsync(id);
            if (banTin == null)
            {
                return NotFound();
            }

            _context.BanTins.Remove(banTin);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool BanTinExists(int id)
        {
            return _context.BanTins.Any(e => e.Id == id);
        }
    }
}