using Microsoft.EntityFrameworkCore;
using UsuariosAPI.Models;


namespace UsuariosAPI.Data
{
    // AppDbContext: Es la clase principal que actúa como unidad de trabajo. 
    // Hereda de 'DbContext', que es el corazón de Entity Framework Core para la comunicación con la base de datos.
    public class AppDbContext : DbContext
    {
        // Constructor: Recibe 'DbContextOptions', que contiene la configuración de la conexión (como la cadena de conexión y el motor SQL).
        // 'base(options)': Pasa estas configuraciones a la clase padre (DbContext) para inicializarla.
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // DbSet<T>: Representa una colección de todas las entidades en el contexto, o que se pueden consultar desde la base de datos.
        // Cada 'DbSet' se mapea directamente a una tabla física en la base de datos SQL.

        // DbSet para la tabla 'Usuarios': Permite realizar consultas LINQ y operaciones CRUD sobre los usuarios.
        public DbSet<Usuario> Usuarios { get; set; }

        // DbSet para la tabla 'Productos': Representa la tabla donde se almacenan los artículos del sistema.
        public DbSet<Producto> Productos { get; set; }

        // DbSet para la tabla 'Proveedores': Mapea la entidad Proveedor a su tabla correspondiente en la BD.
        public DbSet<Proveedor> Proveedores { get; set; }

        // DbSet para la tabla 'Categorias': Permite gestionar las categorías de los productos en la base de datos.
        public DbSet<Categoria> Categorias { get; set; }
    }
}
