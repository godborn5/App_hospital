using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows;
using Newtonsoft.Json;
using interfaz_replica.Models;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Linq;

namespace interfaz_replica.Views
{
    public partial class PacientesAtendidos : UserControl
    {
        private string idMedico = "MED005"; // Cambia esto según tu médico actual
        private HttpClient _client = new HttpClient();
        private Dictionary<DateTime, int> _totalesPorFecha = new Dictionary<DateTime, int>();
        // Para guardar las fechas con citas realizadas y el total (opcional para tooltips o marcar)
        private List<CitaRealizadaPorDia> _resumenCitasPorDia;

        public PacientesAtendidos()
        {
            InitializeComponent();
            Loaded += PacientesAtendidos_Loaded;
            CalendarControl.SelectedDatesChanged += CalendarControl_SelectedDatesChanged;
        }

        private async void PacientesAtendidos_Loaded(object sender, RoutedEventArgs e)
        {
            await CargarResumenCitasPorDia();
        }

        // Modelo para deserializar resumen
        private class CitaRealizadaPorDia
        {
            public DateTime Fecha { get; set; }
            public int Total { get; set; }
        }


        private async Task CargarResumenCitasPorDia()
        {
            try
            {
                var url = $"https://localhost:7000/api/Medico/citas-realizadas-por-dia/{idMedico}";
                var response = await _client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    _resumenCitasPorDia = JsonConvert.DeserializeObject<List<CitaRealizadaPorDia>>(json);

                    // Construimos el diccionario
                    _totalesPorFecha = _resumenCitasPorDia.ToDictionary(
                        x => x.Fecha.Date,
                        x => x.Total);

                    // Refresca el calendario para que actualice el estilo
                    CalendarControl.DisplayDateChanged += (s, e) => ActualizarTooltipsYColores();
                    CalendarControl.SelectedDatesChanged += (s, e) => ActualizarTooltipsYColores();


                    CalendarControl.Loaded += CalendarControl_Loaded;


                    // Si quieres, refresca también manualmente
                    CalendarControl.InvalidateVisual();
                }
                else
                {
                    MessageBox.Show("Error cargando resumen de citas: " + response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error crítico: " + ex.Message);
            }
        }


        private async void CalendarControl_SelectedDatesChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedDate = CalendarControl.SelectedDate;
            if (selectedDate.HasValue)
            {
                await CargarCitasPorFecha(selectedDate.Value);
            }
        }

        private async Task CargarCitasPorFecha(DateTime fecha)
        {
            try
            {
                // Solo la fecha en formato yyyy-MM-dd
                var fechaStr = fecha.ToString("yyyy-MM-dd");
                var url = $"https://localhost:7000/api/Medico/citas-realizadas/{idMedico}/{fechaStr}";
                var response = await _client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var citasDelDia = JsonConvert.DeserializeObject<List<CitaMedica>>(json);

                    CitasDataGrid.ItemsSource = citasDelDia;
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    // No hay citas ese día, limpiamos el DataGrid
                    CitasDataGrid.ItemsSource = null;
                    MessageBox.Show("No hay pacientes atendidos en esta fecha.");
                }
                else
                {
                    MessageBox.Show("Error cargando citas del día: " + response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error crítico: " + ex.Message);
            }
        }


        private void CalendarControl_Loaded(object sender, RoutedEventArgs e)
        {
            ActualizarTooltipsYColores();
        }

        private void ActualizarTooltipsYColores()
        {
            Calendar calendar = CalendarControl;

            calendar.Dispatcher.InvokeAsync(() =>
            {
                var dayButtons = FindVisualChildren<CalendarDayButton>(calendar);
                foreach (var btn in dayButtons)
                {
                    if (btn.DataContext is DateTime fecha)
                    {
                        // Restaurar fondo y contenido por defecto
                        btn.ClearValue(Button.BackgroundProperty);
                        btn.ClearValue(Button.ToolTipProperty);
                        btn.Content = fecha.Day.ToString(); // Mostrar solo el día

                        // Si hay datos, aplicar estilo especial
                        if (_totalesPorFecha.TryGetValue(fecha.Date, out int total))
                        {
                            btn.ToolTip = $"Citas atendidas: {total}";
                            btn.Background = new SolidColorBrush(Color.FromArgb(150, 0, 128, 0)); // verde translúcido
                            btn.Content = $"{fecha.Day} ({total})";
                        }
                    }

                }
            });
        }

        public static IEnumerable<T> FindVisualChildren<T>(DependencyObject depObj) where T : DependencyObject
        {
            if (depObj != null)
            {
                for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
                {
                    DependencyObject child = VisualTreeHelper.GetChild(depObj, i);
                    if (child != null && child is T)
                    {
                        yield return (T)child;
                    }

                    foreach (T childOfChild in FindVisualChildren<T>(child))
                    {
                        yield return childOfChild;
                    }
                }
            }
        }


    }



}
