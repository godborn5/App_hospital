using interfaz_replica.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Windows;
using System.Windows.Input;
using System.Windows.Controls;

namespace interfaz_replica.Views
{
    public partial class CrearPrescripciones : UserControl
    {
        public CrearPrescripciones()
        {
            InitializeComponent();
        }
        public ObservableCollection<string> sugerenciasMedicamentos { get; set; } = new ObservableCollection<string>();


        private async void CrearPrescripcion_Click(object sender, RoutedEventArgs e)
        {
            // Validar campos obligatorios
            if (
                string.IsNullOrWhiteSpace(MedicamentoComboBox.Text) ||
                string.IsNullOrWhiteSpace(DosisTextBox.Text) ||
                FechaFinalPicker.SelectedDate == null ||
                EstadoComboBox.SelectedItem == null ||
                (FrecuenciaComboBox.SelectedItem == null && string.IsNullOrWhiteSpace(FrecuenciaComboBox.Text))
            )
            {
                MessageBox.Show("Por favor, completa todos los campos requeridos.", "Campos incompletos", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Validar dosis
            if (DosisTextBox.Text.Length < 2)
            {
                MessageBox.Show("La dosis ingresada es muy corta o inválida.", "Dosis inválida", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var regexDosis = new System.Text.RegularExpressions.Regex(@"^\d+(\.\d+)?\s*(mg|ml|cápsula|cápsulas|inhalación|comprimido|comprimidos)?$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (!regexDosis.IsMatch(DosisTextBox.Text.Trim()))
            {
                MessageBox.Show("Formato de dosis no reconocido. Ejemplos válidos: '500 mg', '1 cápsula', '10 ml'.", "Dosis inválida", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (FechaFinalPicker.SelectedDate < DateTime.Today)
            {
                MessageBox.Show("La fecha final no puede ser anterior a hoy.", "Fecha inválida", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var frecuencia = ((ComboBoxItem)FrecuenciaComboBox.SelectedItem)?.Content?.ToString() ?? FrecuenciaComboBox.Text.Trim();

            var frecuenciasPermitidas = new List<string> { "Diaria", "Cada 6 horas", "Cada 8 horas", "Cada 12 horas", "Semanal" };

            if (!frecuenciasPermitidas.Any(f => f.Equals(frecuencia, StringComparison.OrdinalIgnoreCase)))
            {
                var result = MessageBox.Show($"La frecuencia '{frecuencia}' no es común. ¿Deseas continuar?", "Frecuencia no estándar", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.No)
                {
                    return;
                }
            }

            string nombreMedicamento = MedicamentoComboBox.Text.Trim();
            var client = new HttpClient { BaseAddress = new Uri("https://localhost:7000/") };

            try
            {
                // Obtener código ATC por nombre comercial
                var idResponse = await client.GetAsync($"api/Medicamentos/id-por-nombre?nombre={Uri.EscapeDataString(nombreMedicamento)}");
                if (!idResponse.IsSuccessStatusCode)
                {
                    MessageBox.Show("No se encontró el código ATC para el medicamento seleccionado.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var idJson = await idResponse.Content.ReadAsStringAsync();
                dynamic idData = JsonConvert.DeserializeObject(idJson);
                string idMedicamento = idData?.id;

                if (string.IsNullOrWhiteSpace(idMedicamento))
                {
                    MessageBox.Show("El medicamento seleccionado no tiene un código ATC válido.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Verificar si el medicamento está comercializado
                var checkResponse = await client.GetAsync($"api/Medicamentos/{idMedicamento}");
                if (!checkResponse.IsSuccessStatusCode)
                {
                    MessageBox.Show("El medicamento no existe. Verifica el código obtenido.", "Medicamento no encontrado", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var checkJson = await checkResponse.Content.ReadAsStringAsync();
                dynamic medicamentoData = JsonConvert.DeserializeObject(checkJson);

                if (medicamentoData.comercializado.ToString().ToUpper() == "NO")
                {
                    MessageBox.Show("El medicamento no está comercializado. No puede recetarse.", "No comercializado", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Obtener el principio activo
                var principioResponse = await client.GetAsync($"api/Medicamentos/principio-activo/{idMedicamento}");
                if (!principioResponse.IsSuccessStatusCode)
                {
                    MessageBox.Show("No se pudo obtener el principio activo del medicamento.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                var principioJson = await principioResponse.Content.ReadAsStringAsync();
                dynamic principioData = JsonConvert.DeserializeObject(principioJson);
                string principioActivo = principioData?.principioActivo;



                // Consultar efectos secundarios desde OpenFDA
                using (var fdaClient = new HttpClient())
                {
                    try
                    {
                        string fdaUrl = $"https://api.fda.gov/drug/event.json?search=patient.drug.openfda.substance_name:\"{Uri.EscapeDataString(principioActivo)}\"&limit=5";
                        var fdaResponse = await fdaClient.GetAsync(fdaUrl);

                        if (fdaResponse.IsSuccessStatusCode)
                        {
                            var fdaJson = await fdaResponse.Content.ReadAsStringAsync();
                            dynamic fdaData = JsonConvert.DeserializeObject(fdaJson);

                            var efectos = new HashSet<string>();

                            foreach (var result in fdaData.results)
                            {
                                foreach (var reaction in result.patient.reaction)
                                {
                                    string efecto = reaction.reactionmeddrapt?.ToString();
                                    if (!string.IsNullOrEmpty(efecto))
                                        efectos.Add(efecto);
                                }
                            }

                            if (efectos.Count > 0)
                            {
                                string mensaje = $"¡AVISO!\nEste medicamento contiene el principio activo:\n\n{principioActivo}\n\nY puede causar los siguientes efectos secundarios:\n\n- {string.Join("\n- ", efectos.Take(10))}\n\n¿Deseas continuar con la prescripción?";

                                var respuestaUsuario = MessageBox.Show(mensaje, "Efectos secundarios (OpenFDA)", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                                if (respuestaUsuario != MessageBoxResult.Yes)
                                    return;
                            }
                        }
                        // Si la API no devuelve resultados, simplemente continúa sin mostrar advertencia
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("No se pudieron consultar los efectos secundarios desde OpenFDA.\nSe continuará sin advertencia.\n\n" + ex.Message, "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }


              

                if (string.IsNullOrWhiteSpace(principioActivo))
                {
                    MessageBox.Show("El principio activo está vacío o no se ha podido leer.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

               

                // Crear prescripción
                var prescripcion = new Prescripcion
                {
                    cipaPaciente = CIPA.cipaIngresado,
                    idMedico = "MED005",
                    idMedicamento = idMedicamento,
                    nombreComercial = nombreMedicamento,
                    frecuencia = frecuencia,
                    dosis = DosisTextBox.Text.Trim(),
                    fechaFinal = FechaFinalPicker.SelectedDate?.ToString("yyyy-MM-dd"),
                    estado = ((ComboBoxItem)EstadoComboBox.SelectedItem)?.Content?.ToString(),
                    observaciones = ObservacionesTextBox.Text.Trim()
                };

                var json = JsonConvert.SerializeObject(prescripcion);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync("api/Medico/prescripciones", content);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Prescripción creada correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                    LimpiarCampos();
                }
                else
                {
                    var errorResponse = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Error al crear la prescripción:\n" + errorResponse, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión: " + ex.Message, "Excepción", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                client.Dispose();
            }
        }





        private async void MedicamentoComboBox_KeyUp(object sender, KeyEventArgs e)
        {
            string texto = MedicamentoComboBox.Text;

            if (string.IsNullOrWhiteSpace(texto) || texto.Length < 3)
            {
                sugerenciasMedicamentos.Clear();
                MedicamentoComboBox.IsDropDownOpen = false;
                return;
            }

            var client = new HttpClient { BaseAddress = new Uri("https://localhost:7000/") };

            try
            {
                var response = await client.GetAsync($"api/Medicamentos/medicamentos/buscar?nombre={Uri.EscapeDataString(texto)}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var lista = JArray.Parse(json).ToObject<List<string>>();

                    sugerenciasMedicamentos.Clear();

                    foreach (var item in lista.Distinct()) // evitar duplicados
                        sugerenciasMedicamentos.Add(item);

                    MedicamentoComboBox.IsDropDownOpen = sugerenciasMedicamentos.Any();
                }
            }
            catch
            {
                // Manejar excepción si quieres (p. ej. no mostrar dropdown)
            }
        }

        private void MedicamentoComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MedicamentoComboBox.SelectedItem != null)
            {
                MedicamentoComboBox.Text = MedicamentoComboBox.SelectedItem.ToString();
                MedicamentoComboBox.IsDropDownOpen = false;
            }
        }


        private void LimpiarCampos()
        {
            MedicamentoComboBox.Text = "";
            FrecuenciaComboBox.SelectedItem = null;
            FrecuenciaComboBox.Text = ""; // Por si el usuario escribió algo personalizado
            DosisTextBox.Text = "";
            FechaFinalPicker.SelectedDate = null;
            EstadoComboBox.SelectedItem = null;
            ObservacionesTextBox.Text = "";
        }


    }
}
