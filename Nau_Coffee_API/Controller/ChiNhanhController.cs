using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nau_Coffee_API.Models;

namespace Nau_Coffee_API.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChiNhanhController : ControllerBase
    {
        private readonly CoffeeAppDb6Context _context;

        public ChiNhanhController(CoffeeAppDb6Context context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAllChiNhanh()
        {
            var list = _context.ChiNhanhs
                .Where(c => c.KinhDo.HasValue && c.ViDo.HasValue)
                .Select(c => new
                {
                    id = c.Id,
                    name = c.TenChiNhanh,
                    address = c.DiaChi,
                    latitude = c.ViDo,
                    longitude = c.KinhDo
                })
                .ToList();

            return Ok(list);
        }
    }
}