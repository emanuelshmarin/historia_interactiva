using Microsoft.Maui.Storage; // Necesario para FileSystem
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using historia_interactiva.Clases;

namespace historia_interactiva.Servicios
{
    public class HistoriaServicio
    {
        public async Task<List<Escena>> CargarHistoriaAsync()
        {
            try
            {
                // 1. Abre el archivo que está en Resources/Raw/escenas.json
                using var stream = await FileSystem.OpenAppPackageFileAsync("historia_completa.json");

                // 2. Lee todo el texto
                using var reader = new StreamReader(stream);
                string json = await reader.ReadToEndAsync();

                // 3. Convierte el JSON a una lista de Escena
                var opciones = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true // Para que no importe mayúsculas/minúsculas
                };

                var listaEscenas = JsonSerializer.Deserialize<List<Escena>>(json, opciones);

                // 4. Si todo sale bien, devuelve la lista. Si no, devuelve una lista vacía.
                return listaEscenas ?? new List<Escena>();
            }
            catch (Exception ex)
            {
                // Si hay error (ej: archivo no encontrado), devolvemos lista vacía
                // Más adelante podrías mostrar una alerta
                return new List<Escena>();
            }
        }
    }
}