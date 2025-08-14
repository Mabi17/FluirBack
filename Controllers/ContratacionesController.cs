using AuthAPI.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuthAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContratacionesController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ContratacionesController(AppDbContext context)
        {
            _context = context;
        }

        //[Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetContrataciones()
        {
            var contrataciones = await _context.Contrataciones.ToListAsync();
            return Ok(contrataciones);
        }

    }
}
