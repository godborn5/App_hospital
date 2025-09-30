using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using interfaz_replica.Models;
using Newtonsoft.Json;

namespace interfaz_replica.Views
{
    public partial class CitasView : UserControl
    {
        private List<CitaMedica> _todasLasCitas = new List<CitaMedica>();
        private string idMedico = "MED005";

        public CitasView()
        {
            InitializeComponent();
            Loaded += async (sender, e) => await CargarCitasDesdeAPI();
        }


        private string cipaPaciente = CIPA.cipaIngresado; // Asume que lo tienes almacenado o lo obtienes de algún login/contexto

        private async Task CargarCitasDesdeAPI()
        {
            if (CitasDataGrid == null || EstadoComboBox == null)
            {
                MessageBox.Show("Controles no inicializados. Revisa el XAML.");
                return;
            }

            using (var client = new HttpClient())
            {
                try
                {
                    var url = $"https://localhost:7000/api/Medico/citas-paciente/{cipaPaciente}/{idMedico}";
                    var response = await client.GetAsync(url);

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        _todasLasCitas = JsonConvert.DeserializeObject<List<CitaMedica>>(json) ?? new List<CitaMedica>();

                        Dispatcher.Invoke(() =>
                        {
                            EstadoComboBox.SelectedIndex = 0; // Selecciona "Todos"
                            CitasDataGrid.ItemsSource = _todasLasCitas;
                        });
                    }
                    else
                    {
                        MessageBox.Show($"Error: {response.StatusCode}");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error crítico: {ex.Message}");
                }
            }
        }


        private void EstadoComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CitasDataGrid == null || _todasLasCitas == null) return;

            var selectedItem = EstadoComboBox.SelectedItem as ComboBoxItem;
            if (selectedItem == null) return;

            var estado = selectedItem.Content.ToString();
            FiltrarYMostrarCitas(estado);
        }

        private void FiltrarYMostrarCitas(string estado)
        {
            var citasFiltradas = estado == "Todos"
                ? _todasLasCitas
                : _todasLasCitas.Where(c => c.Estado?.Equals(estado, StringComparison.OrdinalIgnoreCase) == true)
                               .ToList();

            CitasDataGrid.ItemsSource = citasFiltradas;
        }

        private async void EditarEstado_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is CitaMedica cita)
            {
                var window = new CambiarestadoWindowxaml(cita.Estado);
                if (window.ShowDialog() == true)
                {
                    string nuevoEstado = window.NuevoEstado;
                    if (nuevoEstado != cita.Estado)
                    {
                        await ActualizarEstadoCita(cita.IdCita, nuevoEstado);
                        await CargarCitasDesdeAPI(); // O lo que uses para refrescar
                    }
                }
            }
        }

        private async Task ActualizarEstadoCita(int idCita, string nuevoEstado)
        {
            using (var client = new HttpClient())
            {
                try
                {
                    var url = $"https://localhost:7000/api/Medico/citas/{idCita}/estado";

                    var body = new
                    {
                        estado = nuevoEstado
                    };

                    var json = JsonConvert.SerializeObject(body);
                    var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                    var response = await client.PutAsync(url, content);

                    if (!response.IsSuccessStatusCode)
                    {
                        MessageBox.Show($"Error al actualizar estado de la cita. Código: {response.StatusCode}");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al conectar con la API: " + ex.Message);
                }
            }
        }


    }
}
