using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UsuariosAPI.Data;
using UsuariosAPI.Models;

namespace UsuariosAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductoesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Productoes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Producto>>> GetProductos()
        {
            return await _context.Productos.ToListAsync();
        }

        // GET: api/Productoes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Producto>> GetProducto(int id)
        {
            var producto = await _context.Productos.FindAsync(id);

            if (producto == null)
            {
                return NotFound();
            }

            return producto;
        }

        // PUT: api/Productoes/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProducto(int id, Producto producto)
        {
            if (id != producto.Id)
            {
                return BadRequest();
            }

            _context.Entry(producto).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductoExists(id))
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

        // POST: api/Productoes
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Producto>> PostProducto(Producto producto)
        {
            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetProducto", new { id = producto.Id }, producto);
        }

        // DELETE: api/Productoes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProducto(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null)
            {
                return NotFound();
            }

            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("estadisticas")]
        public async Task<IActionResult> Estadisticas()
        {
            var productoMayor = await _context.Productos
                .OrderByDescending(p => p.Precio)
                .FirstOrDefaultAsync();

            var productoMenor = await _context.Productos
                .OrderBy(p => p.Precio)
                .FirstOrDefaultAsync();

            var sumaPrecios = await _context.Productos
                .SumAsync(p => p.Precio);

            var promedioPrecio = await _context.Productos
                .AverageAsync(p => p.Precio);

            return Ok(new
            {
                ProductoMasCaro = productoMayor,
                ProductoMasBarato = productoMenor,
                SumaTotalPrecios = sumaPrecios,
                PrecioPromedio = promedioPrecio
            });
        }

        //Endpoint: productos por categoría
        [HttpGet("categoria/{id}")]
        public async Task<IActionResult> ProductosPorCategoria(int id)
        {
            var productos = await _context.Productos
                .Where(p => p.IdCategoria == id)
                .ToListAsync();

            return Ok(productos);
        }

        //Endpoint: productos por proveedor

        [HttpGet("proveedor/{id}")]
        public async Task<IActionResult> ProductosPorProveedor(int id)
        {
            var productos = await _context.Productos
                .Where(p => p.IdProveedor == id)
                .ToListAsync();

            return Ok(productos);
        }

        //Endpoint: cantidad total de los productos
        [HttpGet("total")]
        public async Task<IActionResult> TotalProductos()
        {
            var total = await _context.Productos.CountAsync();

            return Ok(new { TotalProductos = total });
        }

        private bool ProductoExists(int id)
        {
            return _context.Productos.Any(e => e.Id == id);
        }
    }
}
