using AuthAPI.Data;
using AuthAPI.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuthAPI.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetProductos()
        {
            var productos = await _context.Productos.ToListAsync();
            return Ok(productos);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProducto([FromBody] ProductoNuevoDto productoNuevoDto)
        {
            if (string.IsNullOrEmpty(productoNuevoDto.Nombre) || productoNuevoDto.Costo <= 0)
            {
                return BadRequest("Nombre y Costo son obligatorios y Costo debe ser mayor que cero.");
            }
            var producto = new Models.Producto
            {
                Nombre = productoNuevoDto.Nombre,
                Costo = productoNuevoDto.Costo,
                Descripcion = productoNuevoDto.Descripcion
            };
            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();
            return Ok(producto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProducto(int id, [FromBody] ProductoNuevoDto productoNuevoDto)
        {
            if (string.IsNullOrEmpty(productoNuevoDto?.Nombre) || productoNuevoDto.Costo <= 0)
            {
                return BadRequest("Nombre y costo son obligatorios");
            }
            var productoExistente = await _context.Productos.FirstOrDefaultAsync(p => p.Id == id);
            if (productoExistente == null) return NotFound($"No se encontro el producto con id: {id}");

            productoExistente.Nombre = productoNuevoDto.Nombre;
            productoExistente.Descripcion = productoNuevoDto.Descripcion;
            productoExistente.Costo = productoNuevoDto.Costo;

            await _context.SaveChangesAsync();
            return Ok(productoExistente);

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProducto(int id)
        {
            var productoExistente = await _context.Productos.FirstOrDefaultAsync(p => p.Id == id);
            if (productoExistente == null) return NotFound($"No se encontro el producto con id: {id}");
            _context.Productos.Remove(productoExistente);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Producto eliminado exitosamente" });
        }

    }
}