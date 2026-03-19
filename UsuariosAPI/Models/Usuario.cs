using System.ComponentModel.DataAnnotations;

namespace UsuariosAPI.Models
{
    // 'public class Usuario': Define la entidad principal que representa a un usuario en el sistema.
    // Esta clase mapea directamente a la tabla "Usuarios" en la base de datos SQL Server.
    public class Usuario
    {
        // 'Id': Propiedad que actúa como la Llave Primaria (Primary Key). 
        // Entity Framework la reconoce automáticamente como un campo entero autoincremental.
        public int Id { get; set; }

        // [Required]: Atributo de validación que indica que el nombre no puede ser nulo o estar vacío.
        // [MaxLength(100)]: Limita la longitud del texto a 100 caracteres en la base de datos (nvarchar(100)).
        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; }

        // [Required]: Indica que el campo de correo es obligatorio.
        // [EmailAddress]: Valida automáticamente que el texto ingresado tenga un formato de correo válido (ej: usuario@dominio.com).
        [Required]
        [EmailAddress]
        public string Correo { get; set; }

        // [Required]: La contraseña es un campo obligatorio para la creación de la cuenta.
        // [MinLength(6)]: Valida que la contraseña tenga al menos 6 caracteres por razones de seguridad.
        [Required]
        [MinLength(6)]
        public string Password { get; set; }

        // [Required]: Indica que la fecha de nacimiento es obligatoria.
        // 'DateTime': Tipo de dato que almacena tanto la fecha como la hora en formato de sistema.
        [Required]
        public DateTime FechaNacimiento { get; set; }
    }
}
