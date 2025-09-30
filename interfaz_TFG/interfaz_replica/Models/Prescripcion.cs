using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace interfaz_replica.Models
{
    public class Prescripcion
    {
        //clase necesaria para crear una prescripcion, ignoramos esos dos campos ya q nos lo atribuye automaticamente la api y la base de datos
        [JsonIgnore] 
        public int? idPrescripcion { get; set; }

        [JsonIgnore]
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
