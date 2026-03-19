using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UsuariosAPI.Data;
using UsuariosAPI.Models;

// namespace: Define el espacio de nombres para organizar lógicamente las clases de la API.
namespace UsuariosAPI.Controllers
{
    // [Route]: Define el patrón de ruta para acceder al controlador. [controller] se reemplaza por "Proveedors".
    [Route("api/[controller]")]
    // [ApiController]: Atributo que indica que la clase es un controlador de API Web y habilita comportamientos como respuestas automáticas de error 400.
    [ApiController]
    // ControllerBase: Clase base de ASP.NET Core que proporciona métodos para manejar peticiones HTTP (Ok, NotFound, etc.).
    public class ProveedorsController : ControllerBase
    {
        // AppDbContext: Es el objeto que representa la base de datos (Contexto) y permite realizar operaciones CRUD.
        private readonly AppDbContext _context;

        // Constructor: Se utiliza para inyectar la instancia de la base de datos (_context) al controlador.
        public ProveedorsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Proveedors
        // [HttpGet]: Atributo que mapea este método a peticiones HTTP GET (Lectura).
        // async/await: Permite que la tarea se ejecute de forma asíncrona, liberando recursos del servidor mientras espera a la DB.
        // Task<ActionResult<...>>: Representa una operación asíncrona que devolverá un resultado de acción con una lista de proveedores.
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Proveedor>>> GetProveedores()
        {
            // ToListAsync: Método asíncrono de Entity Framework que recupera todos los registros de la tabla Proveedores.
            return await _context.Proveedores.ToListAsync();
        }

        // GET: api/Proveedors/5
        // [HttpGet("{id}")]: Define una ruta que acepta un parámetro 'id' (ej. api/Proveedors/5).
        [HttpGet("{id}")]
        public async Task<ActionResult<Proveedor>> GetProveedor(int id)
        {
            // FindAsync: Busca de forma eficiente un único registro por su clave primaria (ID).
            var proveedor = await _context.Proveedores.FindAsync(id);

            // Validación: Si el proveedor no existe en la base de datos, devuelve un estado 404 (NotFound).
            if (proveedor == null)
            {
                return NotFound();
            }

            // Retorna el objeto proveedor encontrado con un estado 200 (OK).
            return proveedor;
        }

        // PUT: api/Proveedors/5
        // [HttpPut]: Define una petición de actualización total de un recurso existente.
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProveedor(int id, Proveedor proveedor)
        {
            // Verifica que el ID de la URL sea el mismo que el ID del objeto enviado en el cuerpo de la petición.
            if (id != proveedor.Id)
            {
                return BadRequest(); // Error 400
            }

            // Entry().State: Informa a Entity Framework que este objeto ya existe pero ha sido modificado.
            _context.Entry(proveedor).State = EntityState.Modified;

            try
            {
                // Guarda los cambios de la actualización en la base de datos.
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Captura errores si dos personas intentan editar el mismo registro al mismo tiempo.
                if (!ProveedorExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw; // Lanza el error si es un problema diferente a la existencia.
                }
            }

            // Devuelve 204 (NoContent), indicando que la operación fue exitosa pero no hay contenido que devolver.
            return NoContent();
        }

        // POST: api/Proveedors
        // [HttpPost]: Método para crear nuevos registros en la base de datos.
        [HttpPost]
        public async Task<ActionResult<Proveedor>> PostProveedor(Proveedor proveedor)
        {
            // Add: Agrega el nuevo objeto al contexto de la base de datos.
            _context.Proveedores.Add(proveedor);
            // Guarda permanentemente el nuevo proveedor en la tabla SQL.
            await _context.SaveChangesAsync();

            // CreatedAtAction: Devuelve un estado 201 (Created) y añade un encabezado "Location" con la ruta para ver el nuevo recurso.
            return CreatedAtAction("GetProveedor", new { id = proveedor.Id }, proveedor);
        }

        // DELETE: api/Proveedors/5
        // [HttpDelete]: Método para eliminar un registro específico.
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProveedor(int id)
        {
            // Primero busca si el proveedor existe.
            var proveedor = await _context.Proveedores.FindAsync(id);
            if (proveedor == null)
            {
                return NotFound();
            }

            // Remove: Marca el registro para ser borrado.
            _context.Proveedores.Remove(proveedor);
            // Ejecuta la eliminación física en la base de datos.
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // Método privado de apoyo: Usa 'Any' para verificar rápidamente si existe al menos un proveedor con ese ID.
        private bool ProveedorExists(int id)
        {
            return _context.Proveedores.Any(e => e.Id == id);
        }
    }
}
