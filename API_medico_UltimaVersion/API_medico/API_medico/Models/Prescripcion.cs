using System;
using System.Collections.Generic;

namespace API_medico.Models;

public partial class Prescripcion
{
    public int IdPrescripcion { get; set; }

    public DateOnly FechaInicio { get; set; }

    public string? Observaciones { get; set; }

    public string CipaPaciente { get; set; } = null!;

    public string IdMedico { get; set; } = null!;

    public string IdMedicamento { get; set; } = null!;

    public string Frecuencia { get; set; } = null!;

    public string Dosis { get; set; } = null!;

    public DateOnly? FechaFinal { get; set; }

    public string? Estado { get; set; }

    public string? NombreComercial { get; set; }

    public DateOnly? FechaUltimaDispensacion { get; set; }
}
