using interfaz_replica.ViewModels;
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
    /// Lógica de interacción para MainView.xaml
    /// </summary>
    public partial class MainView : UserControl
    {
        public MainView()
        {
            InitializeComponent();
        }


        private void crearPrescripcion_Click(object sender, RoutedEventArgs e)
        {

            if (this.DataContext is MainViewModel vm && vm.ShowCrearPrescripcionesViewCommand.CanExecute(null))
            {
                vm.ShowCrearPrescripcionesViewCommand.Execute(null);
            }


        }
    }
}
