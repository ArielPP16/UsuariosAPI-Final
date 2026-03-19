using System.Text.Json; // Permite trabajar con JSON
using UsuariosAPI.Models; // Importa el modelo Usuario

namespace UsuariosAPI.Services
{
    public class LogService
    {
        // Ruta del archivo donde se guardará el log
        private readonly string _rutaArchivo = "Logs/usuarios_log.txt";

        // Método para guardar un usuario en el archivo log
        public void GuardarLog(Usuario usuario)
        {
            try
            {
                // Convertimos el objeto usuario a formato JSON
                string json = JsonSerializer.Serialize(usuario);

                // Verificamos si el archivo existe
                if (!File.Exists(_rutaArchivo))
                {
                    // Si no existe, lo crea y escribe el primer registro
                    File.WriteAllText(_rutaArchivo, json + Environment.NewLine);
                }
                else
                {
                    // Si ya existe, agrega el nuevo usuario sin borrar los anteriores
                    File.AppendAllText(_rutaArchivo, json + Environment.NewLine);
                }
            }
            catch (Exception ex)
            {
                // Manejo de errores en caso de que falle la escritura
                Console.WriteLine("Error al escribir el log: " + ex.Message);
            }
        }

        // Método para leer todos los logs
        public List<string> LeerLogs()
        {
            try
            {
                // Si el archivo no existe, devuelve lista vacía
                if (!File.Exists(_rutaArchivo))
                {
                    return new List<string>();
                }

                // Lee todas las líneas del archivo
                var lineas = File.ReadAllLines(_rutaArchivo);

                // Retorna cada línea (cada usuario en JSON)
                return lineas.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al leer logs: " + ex.Message);
                return new List<string>();
            }
        }
    }
}