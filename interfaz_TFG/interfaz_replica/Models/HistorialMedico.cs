using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace interfaz_replica.Models
{
    public class HistorialMedico
    {
        public int IdHistorialMedico { get; set; }
        public string EnfermedadesCronicas { get; set; }
        public string Alergias { get; set; }
        public string CirugiasPrevias { get; set; }
        public string GrupoSanguineo { get; set; }
        public string MedicamentosActuales { get; set; }
        public bool VacunacionActualizada { get; set; }
        public DateTime FechaUltimaVacuna { get; set; }
    }


}
