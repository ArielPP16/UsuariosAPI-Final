using System.Security.Cryptography;
using System.Text;

namespace UsuariosAPI.Helpers
// Espacio de nombres implícito (o el que corresponda a tu carpeta de utilidades).
{
    // 'public static class': Una clase estática que no necesita ser instanciada (no usas "new") para usar sus métodos. 
    // Su función es proveer herramientas globales, en este caso, de seguridad.
    public static class HashHelper
    {
        // 'ComputeSha256Hash': Método que recibe una cadena de texto (como una contraseña) y la convierte en un código irreversible (Hash).
        // 'static string': Devuelve el resultado en formato de texto.
        public static string ComputeSha256Hash(string rawData)
        {
            // 'using': Asegura que el objeto 'sha256' se destruya y libere la memoria correctamente al terminar el proceso.
            // 'SHA256.Create()': Crea una instancia del algoritmo de cifrado seguro SHA-256.
            using (SHA256 sha256 = SHA256.Create())
            {
                // 'Encoding.UTF8.GetBytes': Convierte el texto plano (rawData) en un arreglo de bytes, ya que el algoritmo solo procesa datos binarios.
                // 'ComputeHash': Realiza el cálculo matemático para generar el hash único a partir de esos bytes.
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));

                // 'StringBuilder': Una clase eficiente para construir cadenas de texto largas sin consumir mucha memoria.
                StringBuilder builder = new StringBuilder();

                // 'for': Recorre cada uno de los bytes generados por el algoritmo de hash.
                //for (int i = 0; i < bytes.Length; i++)
                foreach (byte b in bytes)
                {
                    // '.ToString("x2")': Convierte cada byte en su representación hexadecimal (base 16).
                    // El formato "x2" asegura que cada byte tenga siempre 2 caracteres (minúsculas).
                    //builder.Append(bytes[i].ToString("x2"));
                    builder.Append(b.ToString("x2"));
                }

                // Devuelve la cadena final de 64 caracteres hexadecimales que representa la contraseña cifrada.
                return builder.ToString();
            }
        }
    }
}
