using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blazor.Shared
{
    public class AlumnoDTO
    {
        public int Codigoalumno { get; set; }

        public string Nombre { get; set; } = null;

        public string Genero { get; set; } = null;

        public DateTime Fechanacimiento { get; set; } = DateTime.Now;

        public string Telefono { get; set; } = null;

        public double Latitud { get; set; }

        public double Longitud { get; set; }
    }
}
