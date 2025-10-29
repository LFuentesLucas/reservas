using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BD
{
    public class Nombre
    {
        public string NombrePersona { get; set; }
        public DateTime FechaRegistro { get; set; }

        public Nombre(string nombre, DateTime fecha)
        {
            NombrePersona=nombre;
            FechaRegistro = fecha;

        }
       
    }
}
