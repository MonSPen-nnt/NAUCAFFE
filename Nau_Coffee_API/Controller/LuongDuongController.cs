using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nau_Coffee_API.Models;

namespace Nau_Coffee_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LuongDuongController : ControllerBase
    {
        private readonly CoffeeAppDb6Context _context;

        public LuongDuongController(CoffeeAppDb6Context context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LuongDuong>>> GetAll()
        {
            return await _context.LuongDuongs.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LuongDuong>> Get(int id)
        {
            var duong = await _context.LuongDuongs.FindAsync(id);
            if (duong == null)
                return NotFound();

            return duong;
        }

        [HttpPost]
        public async Task<ActionResult<LuongDuong>> Post(LuongDuong model)
        {
            _context.LuongDuongs.Add(model);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = model.Id }, model);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, LuongDuong model)
        {
            if (id != model.Id)
                return BadRequest();

            _context.Entry(model).State = EntityState.Modified;
            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.LuongDuongs.Any(e => e.Id == id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var duong = await _context.LuongDuongs.FindAsync(id);
            if (duong == null)
                return NotFound();

            _context.LuongDuongs.Remove(duong);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
