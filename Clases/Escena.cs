using System;
using System.Collections.Generic;
using System.Text;

namespace historia_interactiva.Clases
{
    public class Escena
    {
            public int Id { get; set; }

            public TipoEscena Tipo { get; set; }

            //public string Imagen { get; set; }

            public string Personaje { get; set; }

            public string Texto { get; set; }

            public List<Opcion> Opciones { get; set; }
    }
}
