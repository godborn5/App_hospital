using System;
using System.Collections.Generic;

namespace API_medico.Models;

public partial class HistorialMedico
{
    public int IdHistorialMedico { get; set; }

    public string? EnfermedadesCronicas { get; set; }

    public string? Alergias { get; set; }

    public string? CirugiasPrevias { get; set; }

    public string? GrupoSanguineo { get; set; }

    public string? MedicamentosActuales { get; set; }

    public bool? VacunacionActualizada { get; set; }

    public DateOnly? FechaUltimaVacuna { get; set; }
}
