using AuthAPI.Data;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuthAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsuarioProductoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsuarioProductoController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("producto-usuario")]
        public async Task<IActionResult> GetProductoUsuario([FromQuery] string idUsuario)
        {
            if (string.IsNullOrEmpty(idUsuario))
            {
                return BadRequest("Debe proporcionar un idUsuario válido.");
            }

            var relacion = await _context.UsuarioProductos
                .Include(up => up.Producto)
                .FirstOrDefaultAsync(up => up.UsuarioId == idUsuario);

            if (relacion == null)
            {
                return NotFound("Producto no encontrado para este usuario");
            }

            return Ok(new
            {
                relacion.Producto.Id,
                relacion.Producto.Nombre,
                relacion.Producto.Costo,
                relacion.Producto.Descripcion
            });
        }

    }
}
