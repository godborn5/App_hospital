using System;
using System.Collections.Generic;

namespace API_medico.ModelsTerminologia;

public partial class Medicamento
{
    public string NºRegistro { get; set; } = null!;

    public string Medicamento1 { get; set; } = null!;

    public string Laboratorio { get; set; } = null!;

    public DateOnly FechaAut { get; set; }

    public string Estado { get; set; } = null!;

    public DateOnly FechaEstado { get; set; }

    public string CódAtc { get; set; } = null!;

    public string PrincipiosActivos { get; set; } = null!;

    public byte NºPActivos { get; set; }

    public string Comercializado { get; set; } = null!;

    public string TrianguloAmarillo { get; set; } = null!;

    public string Observaciones { get; set; } = null!;

    public string? Sustituible { get; set; }

    public string AfectaConducción { get; set; } = null!;

    public string ProblemasDeSuministro { get; set; } = null!;
}
