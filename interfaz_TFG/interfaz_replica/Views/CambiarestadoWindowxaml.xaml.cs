using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace interfaz_replica.Views
{
    /// <summary>
    /// Lógica de interacción para CambiarestadoWindowxaml.xaml
    /// </summary>
    public partial class CambiarestadoWindowxaml : Window
    {
        public string NuevoEstado { get; private set; }

        public CambiarestadoWindowxaml(string estadoActual)
        {
            InitializeComponent();
            EstadoComboBox.SelectedItem = EstadoComboBox.Items
                .OfType<ComboBoxItem>()
                .FirstOrDefault(i => i.Content.ToString() == estadoActual);
        }

        private void Guardar_Click(object sender, RoutedEventArgs e)
        {
            if (EstadoComboBox.SelectedItem is ComboBoxItem item)
            {
                NuevoEstado = item.Content.ToString();
                DialogResult = true;
            }
        }
    }

}
