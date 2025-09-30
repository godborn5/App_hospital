using System;
using System.Windows;
using System.Windows.Input;
using System.Net.Http;
using Newtonsoft.Json;

using System.Threading.Tasks;
using System.Collections.Generic;

namespace interfaz_replica
{
    /// <summary>
    /// Lógica de interacción para Login.xaml
    /// </summary>
    public partial class Login : Window
    {
        public Login()
        {
            InitializeComponent();
        }
        public static string numeroColegialo;
        // Permite mover la ventana al arrastrarla
        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                this.DragMove();
        }

        // Cierra la ventana
        private void btn_Cerrar(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        // Minimiza la ventana
        private void btn_Minimizar(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        
        private async void BTN_entrar_Click(object sender, RoutedEventArgs e)
        {
             numeroColegialo = Txt_id.Text;
            string password = Txt_contraseña.Password;
            // Primero obtenemos la lista de números colegiales
            List<string> numerosColegialos = await ObtenerNumerosColegialosAsync();

            // Simulamos la validación de usuario y contraseña
            if (numerosColegialos.Contains(numeroColegialo) && password == "1234")
            {
                MainWindow main = new MainWindow();
                main.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("ID o contraseña incorrectos", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        //ejemplo de numerocolegialo:"280134567"
        public async Task<List<string>> ObtenerNumerosColegialosAsync()
                        
        {
            string url = "https://localhost:7000/api/Medico/numeroscolegialos";

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    HttpResponseMessage response = await client.GetAsync(url);
                    response.EnsureSuccessStatusCode();

                    string jsonString = await response.Content.ReadAsStringAsync();

                    // Deserializar el JSON a una lista de strings
                    List<string> listaNumeros = JsonConvert.DeserializeObject<List<string>>(jsonString);

                    return listaNumeros;
                }
                catch (Exception ex)
                {
                    // Aquí puedes manejar errores, por ejemplo loguear
                    MessageBox.Show("Error al obtener datos: " + ex.Message);
                    return new List<string>();
                }
            }
        }





    }
}
