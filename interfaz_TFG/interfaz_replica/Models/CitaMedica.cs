using System;

namespace interfaz_replica.Models
{
    public class CitaMedica
    {
        public int IdCita { get; set; }

        public string CIPAPaciente { get; set; }

        public string IdMedico { get; set; }

        public DateTime FechaHora { get; set; }

        public string Motivo { get; set; }

        public string Estado { get; set; }

        public string Observaciones { get; set; }

        public int? DuracionEstimadaMin { get; set; }
    }
}
