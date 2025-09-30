using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace interfaz_replica.Models
{
    public class VerPrescripcion
    {
        //[JsonIgnore]
        public int? idPrescripcion { get; set; }


        public string fechaInicio { get; set; }

        public string observaciones { get; set; }
        public string cipaPaciente { get; set; }
        public string idMedico { get; set; }
        public string idMedicamento { get; set; }
        public string frecuencia { get; set; }
        public string dosis { get; set; }
        public string fechaFinal { get; set; }
        public string estado { get; set; }
        public string nombreComercial { get; set; }
    }

}
