using System;
using System.Collections.Generic;

namespace API_medico.Models;

public partial class Paciente
{
    public string Cipa { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string Apellidos { get; set; } = null!;

    public string Direccion { get; set; } = null!;

    public string Edad { get; set; } = null!;

    public string? Telefono { get; set; }

    public string? Email { get; set; }

    public string? Sexo { get; set; }

    public DateOnly? FechaNacimiento { get; set; }

    public int? IdHistorialMedico { get; set; }
}
