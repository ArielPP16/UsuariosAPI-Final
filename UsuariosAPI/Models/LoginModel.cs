using System.ComponentModel.DataAnnotations;

namespace UsuariosAPI.Models
// Espacio de nombres que agrupa los modelos de la aplicación.
{
    // 'public class LoginModel': Define una clase de modelo de datos específica para el inicio de sesión.
    // A diferencia de 'Usuario', esta es una clase "DTO" (Data Transfer Object) que solo contiene los campos necesarios para el login.
    public class LoginModel
    {
        // [Required]: Atributo de validación que indica que el campo 'Correo' es obligatorio.
        // Si el cliente envía una petición sin este campo, la API devolverá automáticamente un error 400 (Bad Request).
        [Required]
        // 'Correo': Propiedad de tipo cadena que almacenará el email proporcionado por el usuario en el formulario de login.
        public string Correo { get; set; }

        // [Required]: Atributo que garantiza que la contraseña no puede estar vacía en la petición HTTP.
        [Required]
        // 'Password': Almacena la contraseña en texto plano enviada por el cliente para luego ser procesada (hasheada) en el controlador.
        public string Password { get; set; }
    }
}
