using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Controls;
using Newtonsoft.Json;
using interfaz_replica.Models;
using System.Windows;
using Microsoft.Win32;
namespace interfaz_replica.Views
{
    public partial class RecetaView : UserControl
    {
        private readonly HttpClient _httpClient;

        public RecetaView()
        {
            InitializeComponent();
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7000/api/Medico/") // Cambia al base url correcto
            };
        }

        public async Task CargarRecetaAsync(string cipaPaciente, int? idPrescripcion, string numeroColegiadoMedico)
        {
            try
            {
                // Obtener info paciente
                var pacienteResponse = await _httpClient.GetAsync($"paciente/{cipaPaciente}");
                pacienteResponse.EnsureSuccessStatusCode();
                var pacienteJson = await pacienteResponse.Content.ReadAsStringAsync();
                var paciente = JsonConvert.DeserializeObject<Paciente>(pacienteJson);

                // Obtener info prescripcion
                var prescripcionResponse = await _httpClient.GetAsync($"prescripciones/{idPrescripcion}");
                prescripcionResponse.EnsureSuccessStatusCode();
                var prescripcionJson = await prescripcionResponse.Content.ReadAsStringAsync();
                var prescripcion = JsonConvert.DeserializeObject<VerPrescripcion>(prescripcionJson);

                // Obtener info medico
                var medicoResponse = await _httpClient.GetAsync($"nombre-apellidos/{numeroColegiadoMedico}");
                medicoResponse.EnsureSuccessStatusCode();
                var medicoJson = await medicoResponse.Content.ReadAsStringAsync();
                // Medico nombre/apellidos vienen en un objeto anónimo, definimos clase interna para deserializar:
                var medico = JsonConvert.DeserializeObject<Medico>(medicoJson);

                // Rellenar TextBlocks con la información recibida
                CipaText.Text = paciente.Cipa;
                NombrePacienteText.Text = $"{paciente.Nombre} {paciente.Apellidos}";
                MedicoText.Text = $"{medico.Nombre} {medico.Apellidos}";

                MedicamentoText.Text = prescripcion.nombreComercial;
                DosisText.Text = prescripcion.dosis;
                FrecuenciaText.Text = prescripcion.frecuencia;

                FechaInicioText.Text = prescripcion.fechaInicio;
                FechaFinText.Text = prescripcion.fechaFinal;

                ObservacionesText.Text = prescripcion.observaciones;
                
            }
            catch (Exception ex)
            {
                // Manejo de errores, puedes mostrar mensaje o loguear
                Console.WriteLine("Error cargando receta: " + ex.Message);
            }
        }

        private void ExportarPdf_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SaveFileDialog
            {
                Filter = "Archivos PDF (*.pdf)|*.pdf",
                FileName = "Receta.pdf"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    PdfExporter.ExportToPdf(this, dialog.FileName);
                    MessageBox.Show("PDF exportado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show($"Error al exportar PDF:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

    }
}
