using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nau_Coffee_API.Models;

namespace Nau_Coffee_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DanhMucController : ControllerBase
    {
        private readonly CoffeeAppDb6Context _context;

        public DanhMucController(CoffeeAppDb6Context context)
        {
            _context = context;
        }

        // GET: api/DanhMuc
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DanhMuc>>> GetDanhMucs()
        {
            return await _context.DanhMucs.ToListAsync();
        }

        // GET: api/DanhMuc/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DanhMuc>> GetDanhMuc(int id)
        {
            var danhMuc = await _context.DanhMucs.FindAsync(id);
            if (danhMuc == null)
                return NotFound();

            return danhMuc;
        }

        // POST: api/DanhMuc
     
        // PUT: api/DanhMuc/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDanhMuc(int id, DanhMuc dm)
        {
            if (id != dm.Id)
                return BadRequest();

            _context.Entry(dm).State = EntityState.Modified;

            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.DanhMucs.Any(e => e.Id == id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        // DELETE: api/DanhMuc/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDanhMuc(int id)
        {
            var dm = await _context.DanhMucs.FindAsync(id);
            if (dm == null)
                return NotFound();

            _context.DanhMucs.Remove(dm);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
