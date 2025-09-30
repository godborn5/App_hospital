using interfaz_replica.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace interfaz_replica.ViewModels
{
    public class InfoPacienteViewModel
    {
        public Paciente Paciente { get; set; }
        public HistorialMedico HistorialMedico { get; set; }
    }
}
