using System;
using System.Collections.Generic;

namespace Blazor.Server.Models;

public partial class Alumno
{
    public int Codigoalumno { get; set; }

    public string Nombre { get; set; } = null!;

    public string Genero { get; set; } = null!;

    public DateTime Fechanacimiento { get; set; } = DateTime.Now;

    public string Telefono { get; set; } = null!;

    public double Latitud { get; set; }

    public double Longitud { get; set; }
}
