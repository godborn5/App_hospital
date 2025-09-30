using System;
using System.Collections.Generic;

namespace API_medico.Models;

public partial class Medico
{
    public string NumeroColegialo { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string Apellidos { get; set; } = null!;

    public string Especialidad { get; set; } = null!;
}
