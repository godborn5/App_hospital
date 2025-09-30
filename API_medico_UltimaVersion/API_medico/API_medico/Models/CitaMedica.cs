using System;
using System.Collections.Generic;

namespace API_medico.Models;

public partial class CitaMedica
{
    public int IdCita { get; set; }

    public string Cipapaciente { get; set; } = null!;

    public string IdMedico { get; set; } = null!;

    public DateTime FechaHora { get; set; }

    public string? Motivo { get; set; }

    public string Estado { get; set; } = null!;

    public string? Observaciones { get; set; }

    public int? DuracionEstimadaMin { get; set; }
}
