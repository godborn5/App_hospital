using interfaz_replica.Models;
using interfaz_replica.Views;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace interfaz_replica.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private UserControl _currentView;
        public UserControl CurrentView
        {
            get => _currentView;
            set
            {
                _currentView = value;
                OnPropertyChanged(nameof(CurrentView));
            }
        }


        private bool _isPacienteSeleccionado;
        public bool IsPacienteSeleccionado
        {
            get => _isPacienteSeleccionado;
            set
            {
                if (_isPacienteSeleccionado != value)
                {
                    _isPacienteSeleccionado = value;
                    OnPropertyChanged(nameof(IsPacienteSeleccionado));
                }
            }
        }


        private string _cipaSeleccionado;
        public string CipaSeleccionado
        {
            get => _cipaSeleccionado;
            set
            {
                if (_cipaSeleccionado != value)
                {
                    _cipaSeleccionado = value;
                    OnPropertyChanged(nameof(CipaSeleccionado));
                }
            }
        }



        public ICommand ShowPrescripcionesViewCommand { get; }
        public ICommand Show_informacion_pacienteCommand { get; }
        public ICommand ShowPacientesViewCommand { get; }
        public ICommand ShowCrearPrescripcionesViewCommand { get; }
        public ICommand ShowCitasViewCommand { get; }
        public ICommand ShowInicioViewCommand { get; }
        public ICommand ShowMedicamentosViewCommand { get; }
        public ICommand ShowVerCalendarioViewCommand { get; }
        public ICommand ShowCitashoyViewCommand { get; }
        public MainViewModel()
        {
            ShowPrescripcionesViewCommand = new RelayCommand(ShowPrescripcionesView);
            ShowPacientesViewCommand = new RelayCommand(ShowPaciente_CIPA);
            Show_informacion_pacienteCommand = new RelayCommand_generico<string>(ShowPaciente_informacion);
            ShowCrearPrescripcionesViewCommand = new RelayCommand(Show_crear_prescripciones);
            ShowCitasViewCommand = new RelayCommand(ShowCitas_view);
            ShowInicioViewCommand = new RelayCommand(ShowMainView);
            ShowMedicamentosViewCommand = new RelayCommand(Show_medicamentos);
            ShowVerCalendarioViewCommand = new RelayCommand(ShowPacientesatendidos);
            ShowCitashoyViewCommand = new RelayCommand(ShowCitashoyView);
            // Esta es ahora la vista por defecto
            CurrentView = new MainView();
        }

        private void ShowPrescripcionesView()
        {
            CurrentView = new CustomerView();
        }


        private void ShowPaciente_CIPA()
        {

            CurrentView = new CIPA();
        }

        private async void ShowPaciente_informacion(string cipaIngresado)
        {
            var vista = new Info_paciente_View();
            await vista.CargarPacientePorCipaAsync(cipaIngresado); // Aquí cargamos los datos
            CurrentView = vista;

            if (vista.DataContext is InfoPacienteViewModel vm && vm.Paciente?.IdHistorialMedico != null)
            {
                await vista.CargarHistorialMedicoPorIdAsync(vm.Paciente.IdHistorialMedico.Value);
            }

            CurrentView = vista;
        }

        private void Show_crear_prescripciones()
        {
            if (CIPA.cipaIngresado == null)
            {
                MessageBox.Show("No has introducido ningun CIPA.");
            }
            else
            {
                CurrentView = new CrearPrescripciones();

            }

           
        }

        private void ShowCitas_view()
        {

            var vista = new CitasView();
            CurrentView = vista;

        }


        private void ShowMainView()
        {

            CurrentView = new MainView();
        }

        private void Show_medicamentos()
        {



            CurrentView = new Medicamentos();
        }

        private void ShowPacientesatendidos()
        {

            CurrentView = new PacientesAtendidos();


        }


        private void ShowCitashoyView()
        {

            CurrentView = new CitasHoyView();

        }


    }
}
