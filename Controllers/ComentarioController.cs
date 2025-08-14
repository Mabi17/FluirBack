using AuthAPI.Data;
using AuthAPI.DTOs;
using AuthAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuthAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ComentarioController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ComentarioController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> PostComentario([FromBody] ComentarioDto comentarioDto)
        {
            var usuario = await _context.Users.FirstOrDefaultAsync(u => u.Id == comentarioDto.UsuarioId);

            if (usuario == null)
            {
                return NotFound($"No se encontró un usuario con ID {comentarioDto.UsuarioId}");
            }
            var comentario = new Comentario
            {
                UsuarioId = usuario.Id,
                Texto = comentarioDto.Texto,
                Fecha = DateTime.UtcNow
            };
            _context.Comentarios.Add(comentario);
            await _context.SaveChangesAsync();
            return Ok(comentario);
        }

        [HttpGet]
        public async Task<IActionResult> GetComentarios()
        {
            var comentarios = await _context.Comentarios
                .Include(c => c.Usuario)
                .OrderByDescending(c => c.Fecha)
                .Select(c => new
                {
                    c.Id,
                    UsuarioNombre = c.Usuario.UserName,
                    c.Texto,
                    c.Fecha
                })
                .ToListAsync();

            return Ok(comentarios);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteComentario(int id)
        {
            var comentario = await _context.Comentarios.FindAsync(id);
            if (comentario == null)
            {
                return NotFound($"No se encontró un comentario con ID {id}");
            }
            _context.Comentarios.Remove(comentario);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
