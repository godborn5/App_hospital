using interfaz_replica.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace interfaz_replica.Views
{
    public partial class CitasHoyView : UserControl
    {
        private readonly string idMedico = "MED005"; // Ajusta según tu lógica
        private readonly HttpClient _client = new HttpClient();

        public CitasHoyView()
        {
            InitializeComponent();
            Loaded += CitasHoyView_Loaded;
        }

        private async void CitasHoyView_Loaded(object sender, RoutedEventArgs e)
        {
            await CargarCitasDeHoy();
        }

        private async Task CargarCitasDeHoy()
        {
            try
            {
                string fechaHoy = DateTime.Now.ToString("yyyy-dd-MM");
                var url = $"https://localhost:7000/api/Medico/citas-por-fecha?idMedico={idMedico}&fecha={fechaHoy}";

                Console.WriteLine($"Fetching appointments from: {url}");

                var response = await _client.GetAsync(url);

                Console.WriteLine($"Response status: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Raw response: {json}");

                    var citasHoy = JsonConvert.DeserializeObject<List<CitaMedica>>(json);

                    if (citasHoy?.Count > 0)
                    {
                        CitasHoyDataGrid.ItemsSource = citasHoy;
                    }
                    else
                    {
                        CitasHoyDataGrid.ItemsSource = null;
                        MessageBox.Show("No hay citas programadas para hoy.");
                    }
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Error al cargar las citas: {response.StatusCode}\n{errorContent}");
                }
            }
            catch (HttpRequestException httpEx)
            {
                MessageBox.Show($"Error de conexión: {httpEx.Message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}");
            }
        }
    }
}
