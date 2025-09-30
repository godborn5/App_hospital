using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using interfaz_replica.ViewModels;
using Newtonsoft.Json;

namespace interfaz_replica.Views
{
    public partial class CIPA : UserControl
    {
        private static readonly HttpClient httpClient = new HttpClient();
        public static string cipaIngresado;

        public CIPA()
        {
            InitializeComponent();
        }

        private async void BuscarCipa_Click(object sender, RoutedEventArgs e)
        {
            

            if (string.IsNullOrEmpty(CipaInput.Text.Trim()))
            {
                MostrarMensaje("Introduce un CIPA.");
                return;
            }

            try
            {
                                                                
                var response = await httpClient.GetStringAsync("https://localhost:7000/api/Medico/cipas-pacientes");

                //ejemplo cipa: "MD0123456789"
                 List<string> listaCipas = JsonConvert.DeserializeObject<List<string>>(response);

                if (listaCipas.Contains(CipaInput.Text.Trim()))


                {

                    cipaIngresado = CipaInput.Text.Trim();


                    //tip: a que apunta datacontext si no lo hemos asignado en esta clase? -->En WPF, la propiedad DataContext se hereda automáticamente por el árbol visual. Eso significa que si una ventana (MainWindow) tiene un DataContext, todos los elementos hijos (como los UserControl) heredan ese contexto, a menos que explícitamente lo sobrescribas, como habías hecho antes.

                    if (this.DataContext is MainViewModel vm)
                    {

                        vm.CipaSeleccionado = cipaIngresado; // guarda el cipa en el ViewMode
                        
                        vm.IsPacienteSeleccionado = true; // <- activa la visibilidad
                    }
                }
                else
                {
                    MostrarMensaje("❌ CIPA no encontrado.");
                }
            }
            catch
            {
                MostrarMensaje("⚠️ Error al conectar con la API.");
            }
        }

        private void MostrarMensaje(string mensaje)
        {
            ResultadoText.Text = mensaje;
            ResultadoText.Visibility = Visibility.Visible;
        }
    }
}
