using interfaz_replica.Models;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace interfaz_replica.Views
{
    public partial class Medicamentos : UserControl
    {
        private int paginaActual = 1;
        private const int tamanoPagina = 20;

        private bool estaBuscando = false;
        private string textoBusqueda = "";

        public Medicamentos()
        {
            InitializeComponent();
            Loaded += async (s, e) => await CargarMedicamentos();
        }

        private async Task CargarMedicamentos()
        {
            using (var client = new HttpClient())
            {
                try
                {
                    string url = $"https://localhost:7000/api/Medicamentos/prescribibles?page={paginaActual}&pageSize={tamanoPagina}";

                    var response = await client.GetAsync(url);
                    if (!response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Error al obtener medicamentos.");
                        return;
                    }

                    var json = await response.Content.ReadAsStringAsync();
                    var respuesta = JsonConvert.DeserializeObject<ResultadoMedicamentos>(json);

                    if (respuesta != null)
                    {
                        MedicamentosDataGrid.ItemsSource = respuesta.Medicamentos;
                        PaginaTextBlock.Text = $"Página {paginaActual}";
                        AnteriorButton.IsEnabled = paginaActual > 1;
                        SiguienteButton.IsEnabled = respuesta.Medicamentos.Count == tamanoPagina;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private async Task BuscarMedicamentos(string texto)
        {
            using (var client = new HttpClient())
            {
                try
                {
                    string url = $"https://localhost:7000/api/Medicamentos/buscar?texto={Uri.EscapeDataString(texto)}&page={paginaActual}&pageSize={tamanoPagina}";

                    var response = await client.GetAsync(url);
                    if (!response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Error al buscar medicamentos.");
                        return;
                    }

                    var json = await response.Content.ReadAsStringAsync();
                    var respuesta = JsonConvert.DeserializeObject<ResultadoMedicamentos>(json);

                    if (respuesta != null)
                    {
                        MedicamentosDataGrid.ItemsSource = respuesta.Medicamentos;
                        PaginaTextBlock.Text = $"Página {paginaActual}";
                        AnteriorButton.IsEnabled = paginaActual > 1;
                        SiguienteButton.IsEnabled = respuesta.Medicamentos.Count == tamanoPagina;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private async void BuscarButton_Click(object sender, RoutedEventArgs e)
        {
            paginaActual = 1;
            textoBusqueda = BuscarTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(textoBusqueda))
            {
                estaBuscando = false;
                await CargarMedicamentos();
            }
            else
            {
                estaBuscando = true;
                await BuscarMedicamentos(textoBusqueda);
            }
        }

        private async void AnteriorButton_Click(object sender, RoutedEventArgs e)
        {
            if (paginaActual > 1)
            {
                paginaActual--;

                if (estaBuscando)
                    await BuscarMedicamentos(textoBusqueda);
                else
                    await CargarMedicamentos();
            }
        }

        private async void SiguienteButton_Click(object sender, RoutedEventArgs e)
        {
            paginaActual++;

            if (estaBuscando)
                await BuscarMedicamentos(textoBusqueda);
            else
                await CargarMedicamentos();
        }
    }
}
