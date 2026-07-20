using System;
using System.Collections.Generic;
using System.Text;

namespace historia_interactiva.Servicios
{
    internal class GuardadoServicio
    {
        private string rutaArchivo;

        public GuardadoServicio()
        {
            rutaArchivo = Path.Combine(
                FileSystem.AppDataDirectory,
                "partida.txt"
            );
        }


        public void GuardarEscena(int idEscena)
        {
            File.WriteAllText(
                rutaArchivo,
                idEscena.ToString()
            );
        }


        public int CargarEscena()
        {
            if (File.Exists(rutaArchivo))
            {
                string texto = File.ReadAllText(rutaArchivo);

                if (int.TryParse(texto, out int id))
                {
                    return id;
                }
            }

            // Si no existe partida, empieza desde la escena 0
            return 0;
        }

    }
}
