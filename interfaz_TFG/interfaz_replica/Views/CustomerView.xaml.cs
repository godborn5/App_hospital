using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Controls;
using Newtonsoft.Json;
using interfaz_replica.Models;
using System.Windows;

namespace interfaz_replica.Views
{
    public partial class CustomerView : UserControl
    {
        public CustomerView()
        {
            InitializeComponent();
            Loaded += CustomerView_Loaded;
        }

        private async void CustomerView_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            await CargarPrescripcionesPorCipaAsync();
        }

        private async Task CargarPrescripcionesPorCipaAsync()
        {
            try
            {
                string cipa = CIPA.cipaIngresado; // Usamos el CIPA ingresado previamente

                if (string.IsNullOrEmpty(cipa))
                {
                    System.Windows.MessageBox.Show("CIPA no válido o no ingresado.");
                    return;
                }

                using (HttpClient client = new HttpClient())
                {
                    var url = $"https://localhost:7000/api/Medico/prescripciones/paciente/{cipa}";
                    var response = await client.GetAsync(url);

                    if (response.IsSuccessStatusCode)
                    {
                        string json = await response.Content.ReadAsStringAsync();
                        List<VerPrescripcion> prescripciones = JsonConvert.DeserializeObject<List<VerPrescripcion>>(json);
                        PrescripcionesGrid.ItemsSource = prescripciones;
                    }
                    else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        System.Windows.MessageBox.Show($"No se encontraron prescripciones para el paciente con CIPA {cipa}.");
                        PrescripcionesGrid.ItemsSource = null;
                    }
                    else
                    {
                        System.Windows.MessageBox.Show("Error al obtener los datos: " + response.StatusCode);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show("Error de conexión: " + ex.Message);
            }
        }
        private async Task CargarPrescripcionesPorCipaYEstadoAsync()
        {
            try
            {
                string cipa = CIPA.cipaIngresado; // Tu variable con el CIPA
                if (string.IsNullOrEmpty(cipa))
                {
                    System.Windows.MessageBox.Show("CIPA no válido o no ingresado.");
                    return;
                }

                if (EstadoComboBox.SelectedItem == null)
                {
                    System.Windows.MessageBox.Show("Por favor, selecciona un estado.");
                    return;
                }

                string estadoSeleccionado = (EstadoComboBox.SelectedItem as ComboBoxItem).Content.ToString();

                using (HttpClient client = new HttpClient())
                {
                    var url = $"https://localhost:7000/api/Medico/prescripciones/paciente/{cipa}/estado/{estadoSeleccionado.ToLower()}";
                    var response = await client.GetAsync(url);

                    if (response.IsSuccessStatusCode)
                    {
                        string json = await response.Content.ReadAsStringAsync();
                        List<VerPrescripcion> prescripciones = JsonConvert.DeserializeObject<List<VerPrescripcion>>(json);
                        PrescripcionesGrid.ItemsSource = prescripciones;
                    }
                    else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        System.Windows.MessageBox.Show($"No se encontraron prescripciones para el paciente con CIPA {cipa} y estado {estadoSeleccionado}.");
                        PrescripcionesGrid.ItemsSource = null;
                    }
                    else
                    {
                        System.Windows.MessageBox.Show("Error al obtener los datos: " + response.StatusCode);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show("Error de conexión: " + ex.Message);
            }
        }
        private async void FiltrarPorCipaYEstado_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            if (EstadoComboBox.SelectedItem == null)
            {
                System.Windows.MessageBox.Show("Por favor, selecciona un estado.");
                return;
            }

            string estadoSeleccionado = (EstadoComboBox.SelectedItem as ComboBoxItem).Content.ToString();

            if (estadoSeleccionado.Equals("Todos", StringComparison.OrdinalIgnoreCase))
            {
                // Si está "Todos", cargamos sin filtro de estado
                await CargarPrescripcionesPorCipaAsync();
            }
            else
            {
                // Si no, filtramos por estado y CIPA
                await CargarPrescripcionesPorCipaYEstadoAsync();
            }
        }

        private async void CrearReceta_Click(object sender, RoutedEventArgs e)
        {
            var seleccion = PrescripcionesGrid.SelectedItem as VerPrescripcion;
            if (seleccion == null)
            {
                MessageBox.Show("Selecciona una prescripción primero.");
                return;
            }

            // Extraer datos
            int? idPrescripcion = seleccion.idPrescripcion;
            
            string cipa = seleccion.cipaPaciente;
            string nombreComercial = seleccion.nombreComercial;

            // Aquí creas y muestras el UserControl de RecetaView
            var recetaView = new RecetaView();

            // Opcional: cargar datos en RecetaView
            // Aquí debes pasar también el número de colegiado del médico (puedes obtenerlo como necesites)
            string numeroColegiado = Login.numeroColegialo; // <-- reemplaza esto según tu contexto

            _ = recetaView.CargarRecetaAsync(cipa, idPrescripcion, numeroColegiado);

            var recetaWindow = new RecetaWindow();
            await recetaWindow.RecetaControl.CargarRecetaAsync(cipa, idPrescripcion.Value, numeroColegiado);


            recetaWindow.ShowDialog();
        }


    }
}
