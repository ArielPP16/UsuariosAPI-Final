using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using UsuariosAPI.Data;
using UsuariosAPI.Helpers;
using UsuariosAPI.Models;

namespace UsuariosAPI.Controllers
{
    // Define la ruta base para las acciones del controlador y habilita características específicas de los controladores de API
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        // Campos privados para el contexto de la base de datos y la configuración de la aplicación
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        // Constructor que inicializa los campos con las instancias proporcionadas a través de la inyección de dependencias
        public AuthController(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // Acción que maneja las solicitudes POST a la ruta api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginModel login)
        {
            // Calcula el hash SHA-256 de la contraseña proporcionada utilizando HashHelper
            var hash = HashHelper.ComputeSha256Hash(login.Password);

            // Busca en la base de datos un usuario que coincida con el correo electrónico y la contraseña hasheada
            var user = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Correo == login.Correo && u.Password == hash);

            // Si no se encuentra el usuario, devuelve una respuesta Unauthorized con el mensaje "Credenciales incorrectas"
            if (user == null)
                return Unauthorized("Credenciales incorrectas");

            // Si se encuentra el usuario, genera un JWT utilizando el método GenerateToken
            var token = GenerateToken(user);

            // Devuelve el token en una respuesta Ok
            return Ok(new { token });
        }

        // Acción que maneja las solicitudes POST a la ruta api/auth/refresh
        [HttpPost("refresh")]
        public IActionResult RefreshToken()
        {
            var authHeader = Request.Headers["Authorization"].ToString();

            // 1. Validar que exista el header
            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
                return Unauthorized("Token no proporcionado o mal formado");

            var token = authHeader.Replace("Bearer ", "");

            var handler = new JwtSecurityTokenHandler();

            // 2. Validar formato del token
            if (!handler.CanReadToken(token))
                return Unauthorized("Token inválido");

            try
            {
                var jwtToken = handler.ReadJwtToken(token);

                var newToken = GenerateToken(new Usuario
                {
                    Id = int.Parse(jwtToken.Claims.First(x => x.Type == ClaimTypes.NameIdentifier).Value),
                    Correo = jwtToken.Claims.First(x => x.Type == ClaimTypes.Email).Value
                });

                return Ok(new { token = newToken });
            }
            catch
            {
                return Unauthorized("Error al procesar el token");
            }
        }
        /*[HttpPost("refresh")]
        public IActionResult RefreshToken()
        {
            // Obtiene el token JWT de los encabezados de la solicitud, específicamente del encabezado Authorization
            var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");

            // Si el token está vacío o nulo, devuelve una respuesta Unauthorized
            if (string.IsNullOrEmpty(token))
                return Unauthorized();

            // Utiliza JwtSecurityTokenHandler para leer y analizar el token JWT
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);

            // Genera un nuevo JWT utilizando el método GenerateToken con la información extraída
            var newToken = GenerateToken(new Usuario
            {
                Id = int.Parse(jwtToken.Claims.First(x => x.Type == "nameid").Value),
                Correo = jwtToken.Claims.First(x => x.Type == "email").Value
            });

            // Devuelve el nuevo token en una respuesta Ok
            return Ok(new { token = newToken });
        }*/

        // Método privado que genera un JWT para un usuario específico
        private string GenerateToken(Usuario user)
        {
            // Obtiene la configuración de JWT desde _config.GetSection("Jwt")
            var jwtSettings = _config.GetSection("Jwt");

            // Crea una clave de seguridad simétrica utilizando la clave secreta definida en la configuración
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings["Key"])
            );

            // Define las credenciales de firma utilizando la clave y el algoritmo HMAC SHA-256
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // Crea una lista de afirmaciones (claims) que incluyen el ID de usuario y el correo electrónico
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Correo)
            };

            // Crea un objeto JwtSecurityToken con la información de configuración, las afirmaciones, una fecha de expiración y las credenciales de firma
            var token = new JwtSecurityToken(
                jwtSettings["Issuer"],
                jwtSettings["Audience"],
                claims,
                expires: DateTime.Now.AddMinutes(60),
                signingCredentials: credentials
            );

            // Devuelve el token JWT como una cadena utilizando JwtSecurityTokenHandler().WriteToken(token)
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}