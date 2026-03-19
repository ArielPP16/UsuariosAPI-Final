using System.ComponentModel.DataAnnotations;

namespace UsuariosAPI.Models
// Espacio de nombres que agrupa los modelos de datos de la aplicación.
{
    // 'public class Categoria': Define la clase (entidad) que representa una categoría en el sistema.
    // Esta clase se mapeará como una tabla en la base de datos a través de Entity Framework.
    public class Categoria
    {
        // 'Id': Propiedad que actúa como la Llave Primaria (Primary Key) de la tabla.
        // Al ser de tipo 'int', Entity Framework la configura automáticamente como autoincremental.
        public int Id { get; set; }

        // [Required]: Atributo de validación (Data Annotation) que indica que este campo es obligatorio.
        // En la base de datos, esto se traduce como una columna NOT NULL.
        [Required]
        // 'Nombre': Almacena el nombre de la categoría (ej: "Electrónica", "Ropa").
        public string Nombre { get; set; }

        // 'ICollection<Producto>?': Define una propiedad de navegación de tipo interfaz.
        // Representa una relación de "Uno a Muchos": Una categoría puede tener una colección de muchos productos.
        // El símbolo '?' indica que la colección puede ser nula (opcional) al inicializar el objeto.
        public ICollection<Producto>? Productos { get; set; }
    }
}
