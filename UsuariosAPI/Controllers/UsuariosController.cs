using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UsuariosAPI.Data;
using UsuariosAPI.Helpers;
using UsuariosAPI.Models;
using UsuariosAPI.Services;


namespace UsuariosAPI.Controllers
{
    // [Route]: Establece la URL base del controlador usando el nombre de la clase (api/Usuarios).
    [Route("api/[controller]")]
    // [ApiController]: Habilita comportamientos de API, como la validación automática del cuerpo de la petición (Body).
    [ApiController]
    // [Authorize]: Atributo de seguridad. Indica que TODOS los métodos de esta clase requieren un Token JWT válido para ser usados.
    [Authorize]
    // ControllerBase: Proporciona la infraestructura básica para manejar peticiones y respuestas HTTP.
    public class UsuariosController : ControllerBase
    {
        // _context: Instancia del AppDbContext para interactuar con las tablas de la base de datos SQL.
        private readonly AppDbContext _context;
        // _logService: Instancia de un servicio personalizado para manejar el registro de actividades en archivos externos.
        private readonly LogService _logService;

        // Constructor: Recibe mediante Inyección de Dependencias tanto el contexto de BD como el servicio de Logs.
        public UsuariosController(AppDbContext context, LogService logService)
        {
            _context = context;
            _logService = logService;
        }

        // [AllowAnonymous]: Excepción de seguridad. Permite que CUALQUIER persona acceda a este método (necesario para registrarse sin estar logueado).
        // [HttpPost]: Define que este método crea un nuevo recurso.
        [HttpPost]
        public async Task<ActionResult<Usuario>> PostUsuario(Usuario usuario)
        {
            // HashHelper: Encripta la contraseña usando SHA256 antes de guardarla, para que no sea visible en texto plano en la BD.
            usuario.Password = HashHelper.ComputeSha256Hash(usuario.Password);

            // _context.Usuarios.Add: Agrega el objeto usuario al seguimiento del contexto de Entity Framework.
            _context.Usuarios.Add(usuario);
            // await ... SaveChangesAsync: Ejecuta la inserción en la base de datos de forma asíncrona.
            await _context.SaveChangesAsync();

            // _logService.GuardarLog: Llama al servicio para escribir los datos del nuevo usuario en un archivo de texto (Log).
            _logService.GuardarLog(usuario);

            // CreatedAtAction: Retorna un estado 201 (Creado) y la ubicación para consultar el usuario recién creado.
            return CreatedAtAction("GetUsuario", new { id = usuario.Id }, usuario);
        }

        // [HttpGet]: Atributo para obtener la lista completa de registros. Requiere Token por el [Authorize] de la clase.
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Usuario>>> GetUsuarios()
        {
            // ToListAsync: Recupera todos los usuarios de la base de datos de manera asíncrona.
            return await _context.Usuarios.ToListAsync();
        }

        // [HttpGet("{id}")]: Busca un usuario específico mediante su ID pasado en la URL.
        [HttpGet("{id}")]
        public async Task<ActionResult<Usuario>> GetUsuario(int id)
        {
            // FindAsync: Busca el registro por su clave primaria.
            var usuario = await _context.Usuarios.FindAsync(id);

            // Validación: Si no existe el usuario, retorna un error 404 (NotFound).
            if (usuario == null)
                return NotFound();

            return usuario;
        }

        // [HttpDelete("{id}")]: Elimina un usuario de la base de datos según su ID.
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUsuario(int id)
        {
            // Primero busca si el usuario existe para poder borrarlo.
            var usuario = await _context.Usuarios.FindAsync(id);

            if (usuario == null)
                return NotFound();

            // Remove: Marca el registro para eliminación.
            _context.Usuarios.Remove(usuario);
            // SaveChangesAsync: Confirma la eliminación en la base de datos física.
            await _context.SaveChangesAsync();

            // NoContent: Retorna un estado 204, éxito total pero sin cuerpo de respuesta.
            return NoContent();
        }

        // [HttpGet("logs")]: Ruta personalizada (api/Usuarios/logs) para leer el historial de registros guardados.
        [HttpGet("logs")]
        public IActionResult ObtenerLogs()
        {
            // Llama al método del servicio para leer el contenido del archivo de texto.
            var logs = _logService.LeerLogs();

            // Si la lista de logs devuelta está vacía, informa al cliente.
            if (logs.Count == 0)
            {
                return NotFound("No hay logs disponibles");
            }

            // Ok(logs): Retorna la lista de logs encontrados con un estado 200.
            return Ok(logs);
        }
    }
}
