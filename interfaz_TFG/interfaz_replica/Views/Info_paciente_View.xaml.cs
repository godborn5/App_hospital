using interfaz_replica.Models;
using System;
using System.Net.Http;
using Newtonsoft.Json;
using System.Threading.Tasks;
using System.Windows.Controls;


using interfaz_replica.ViewModels;


namespace interfaz_replica.Views
{
    public partial class Info_paciente_View : UserControl
    {
        public Info_paciente_View()
        {
            InitializeComponent();
        }

        public async Task CargarPacientePorCipaAsync(string cipa)
        {
            var client = new HttpClient();

            var response = await client.GetStringAsync($"https://localhost:7000/api/Medico/paciente/{cipa}");
            var paciente = JsonConvert.DeserializeObject<Paciente>(response);

            this.DataContext = new InfoPacienteViewModel { Paciente = paciente };

            
        }

        public async Task CargarHistorialMedicoPorIdAsync(int id)
        {
            Console.WriteLine("Hola Mundo");
            if (this.DataContext is InfoPacienteViewModel vm)
            {
                var client = new HttpClient();

                var response = await client.GetStringAsync($"https://localhost:7000/api/Medico/historialmedico/{id}");
                var historial = JsonConvert.DeserializeObject<HistorialMedico>(response);

                vm.HistorialMedico = historial;

                client.Dispose(); // Limpieza manual

                // Forzar refresco de bindings
                this.DataContext = null;
                this.DataContext = vm;
            }
        }
    }
}

