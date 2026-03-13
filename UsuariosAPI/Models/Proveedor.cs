using System.ComponentModel.DataAnnotations;

namespace UsuariosAPI.Models
{
    public class Proveedor
    {
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; }

        public string Contacto { get; set; }

        public ICollection<Producto>? Productos { get; set; }
    }
}