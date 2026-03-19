using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UsuariosAPI.Models
{
   
        public class Producto
        {
            // 'Id': Propiedad que actúa como la Llave Primaria (Primary Key) de la tabla.
            // Por convención, al ser 'int' y llamarse 'Id', el sistema la hace autoincremental.
            public int Id { get; set; }

            // [Required]: Atributo de validación que indica que el nombre es obligatorio (NOT NULL en la BD).
            [Required]
            public string Nombre { get; set; }

            // [Required]: Indica que el precio es obligatorio. 
            // El tipo 'decimal' se utiliza para manejar valores monetarios con precisión.
            [Required]
            public decimal Precio { get; set; }

            // 'Stock': Propiedad entera que representa la cantidad disponible de este producto en el inventario.
            public int Stock { get; set; }

            // 'IdProveedor': Propiedad que almacena el ID del proveedor relacionado. 
            // Funciona como la columna de Llave Foránea (Foreign Key) en la base de datos.
            public int IdProveedor { get; set; }

            // 'IdCategoria': Propiedad que almacena el ID de la categoría a la que pertenece el producto.
            // Es la columna física que vincula este producto con una categoría específica.
            public int IdCategoria { get; set; }

            // [ForeignKey]: Atributo que le indica explícitamente a Entity Framework que la propiedad 
            // 'IdProveedor' es la llave que conecta este objeto con la entidad 'Proveedor'.
            [ForeignKey("IdProveedor")]
            // 'Proveedor?': Propiedad de navegación. Permite acceder a los datos del proveedor 
            // desde el objeto producto (ej: producto.Proveedor.Nombre). El '?' indica que puede ser nulo.
            public Proveedor? Proveedor { get; set; }

            // [ForeignKey]: Vincula la propiedad 'IdCategoria' como la llave foránea de la relación con Categoría.
            [ForeignKey("IdCategoria")]
            // 'Categoria?': Propiedad de navegación que permite obtener la información completa de la categoría
            // asociada a este producto mediante una relación de "Muchos a Uno".
            public Categoria? Categoria { get; set; }
        }
    }
