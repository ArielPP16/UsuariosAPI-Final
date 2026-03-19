using System.ComponentModel.DataAnnotations;

namespace UsuariosAPI.Models
// Espacio de nombres que agrupa los modelos de datos (entidades) de la API.
{
    // 'public class Proveedor': Define la clase que representa a un proveedor en el sistema.
    // Entity Framework utilizará esta clase para crear y gestionar la tabla "Proveedores" en la base de datos.
    public class Proveedor
    {
        // 'Id': Propiedad que actúa como la Llave Primaria (Primary Key) única de la tabla.
        // Al ser de tipo 'int', el sistema la configura automáticamente como una columna autoincremental.
        public int Id { get; set; }

        // [Required]: Atributo de validación que indica que el nombre del proveedor es obligatorio.
        // En la base de datos SQL, esto genera una columna con la restricción "NOT NULL".
        [Required]
        // 'Nombre': Almacena la razón social o nombre comercial del proveedor.
        public string Nombre { get; set; }

        // 'Contacto': Propiedad de tipo cadena para guardar información de comunicación (teléfono, email o persona de contacto).
        public string Contacto { get; set; }

        // 'ICollection<Producto>?': Representa una propiedad de navegación de tipo interfaz.
        // Define una relación de "Uno a Muchos": Un proveedor puede suministrar una lista (colección) de muchos productos.
        // El símbolo '?' indica que la propiedad es "nullable", permitiendo que la lista sea nula si el proveedor aún no tiene productos asociados.
        public ICollection<Producto>? Productos { get; set; }
    }
}
