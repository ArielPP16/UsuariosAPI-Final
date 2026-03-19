using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UsuariosAPI.Data;
using UsuariosAPI.Models;

// Define el espacio de nombres para organizar las clases relacionadas con la API de Usuarios.
namespace UsuariosAPI.Controllers
{
    // [Route]: Define la ruta de acceso. "[controller]" toma automáticamente el nombre de la clase (api/Categorias).
    [Route("api/[controller]")]
    // [ApiController]: Atributo que indica que esta clase es un controlador de API, habilitando validaciones automáticas de modelo.
    public class CategoriasController : ControllerBase
    {
        // '_context': Objeto de la clase AppDbContext que actúa como el puente (ORM) entre el código C# y la base de datos SQL.
        private readonly AppDbContext _context;

        // Constructor: Inyecta la dependencia del contexto de base de datos al momento de crear el controlador.
        public CategoriasController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Categorias
        // [HttpGet]: Indica que este método responde a peticiones de lectura HTTP GET.
        // 'async Task': Define que la operación es asíncrona para no bloquear el hilo de ejecución.
        // 'ActionResult<IEnumerable<Categoria>>': El resultado será una lista de objetos tipo 'Categoria' con un estado HTTP (ej: 200 OK).
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Categoria>>> GetCategorias()
        {
            // 'await': Espera de forma no bloqueante a que la base de datos entregue la lista.
            // 'ToListAsync': Convierte los registros de la tabla Categorias en una lista de C#.
            return await _context.Categorias.ToListAsync();
        }

        // GET: api/Categorias/5
        // [HttpGet("{id}")]: Recibe un parámetro 'id' desde la URL para buscar un registro específico.
        [HttpGet("{id}")]
        public async Task<ActionResult<Categoria>> GetCategoria(int id)
        {
            // 'FindAsync(id)': Busca de manera asíncrona un registro en la base de datos por su clave primaria (ID).
            var categoria = await _context.Categorias.FindAsync(id);

            // Validación: Si el objeto es nulo, devuelve un error 404 (Not Found).
            if (categoria == null)
            {
                return NotFound();
            }

            // Si lo encuentra, devuelve el objeto encontrado.
            return categoria;
        }

        // PUT: api/Categorias/5
        // [HttpPut]: Se utiliza para actualizar/modificar un registro existente.
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCategoria(int id, Categoria categoria)
        {
            // Verifica que el ID de la URL coincida con el ID del objeto enviado en el cuerpo (Body) de la petición.
            if (id != categoria.Id)
            {
                // Devuelve error 400 (Bad Request) si los IDs no coinciden.
                return BadRequest();
            }

            // '_context.Entry': Informa a Entity Framework que el objeto 'categoria' ha sido modificado para que prepare el UPDATE en SQL.
            _context.Entry(categoria).State = EntityState.Modified;

            try
            {
                // 'SaveChangesAsync': Ejecuta la actualización en la base de datos de forma asíncrona.
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Control de errores de concurrencia: si el registro fue borrado o cambiado por otro proceso mientras se editaba.
                if (!CategoriaExists(id))
                {
                    return NotFound();
                }
                else
                {
                    // Lanza la excepción si el error es de otro tipo.
                    throw;
                }
            }

            // Devuelve 204 (No Content), que indica éxito pero sin devolver datos en el cuerpo.
            return NoContent();
        }

        // POST: api/Categorias
        // [HttpPost]: Se utiliza para crear/insertar un nuevo registro.
        [HttpPost]
        public async Task<ActionResult<Categoria>> PostCategoria(Categoria categoria)
        {
            // 'Add': Agrega el nuevo objeto al seguimiento de Entity Framework.
            _context.Categorias.Add(categoria);
            // Guarda los cambios físicamente en la base de datos.
            await _context.SaveChangesAsync();

            // 'CreatedAtAction': Devuelve un código 201 (Created), el objeto creado y la URL donde se puede consultar (GetCategoria).
            return CreatedAtAction("GetCategoria", new { id = categoria.Id }, categoria);
        }

        // DELETE: api/Categorias/5
        // [HttpDelete]: Se utiliza para eliminar un registro.
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategoria(int id)
        {
            // Primero busca el registro por ID.
            var categoria = await _context.Categorias.FindAsync(id);
            if (categoria == null)
            {
                return NotFound();
            }

            // 'Remove': Marca el objeto para ser eliminado.
            _context.Categorias.Remove(categoria);
            // Ejecuta el comando DELETE en la base de datos.
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // Método privado auxiliar: Verifica si existe una categoría con el ID proporcionado.
        // 'Any': Devuelve verdadero (true) o falso (false) según la condición.
        private bool CategoriaExists(int id)
        {
            return _context.Categorias.Any(e => e.Id == id);
        }
    }
}
