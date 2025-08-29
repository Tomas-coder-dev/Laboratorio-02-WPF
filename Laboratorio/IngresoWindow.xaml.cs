using System.Windows;
using System.Windows.Controls;

namespace Laboratorio
{
    public partial class IngresoWindow : Window
    {
        public IngresoWindow()
        {
            InitializeComponent();
        }

        private void RegistrarButton_Click(object sender, RoutedEventArgs e)
        {
            // Obtiene los valores ingresados
            string tipoDocumento = (TipoDocumentoComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "";
            string numeroDocumento = NumeroDocumentoTextBox.Text;
            string placa = PlacaTextBox.Text;
            string turno = (TurnoComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "";
            string nombreConductor = NombreConductorTextBox.Text;
            string nombreCliente = NombreClienteTextBox.Text;
            string fecha = FechaIngresoPicker.SelectedDate?.ToString("yyyy-MM-dd") ?? "";
            string hora = HoraIngresoTextBox.Text;
            string pesoIngreso = PesoIngresoTextBox.Text;

            // Validación básica
            if (string.IsNullOrWhiteSpace(tipoDocumento) ||
                string.IsNullOrWhiteSpace(numeroDocumento) ||
                string.IsNullOrWhiteSpace(placa) ||
                string.IsNullOrWhiteSpace(turno) ||
                string.IsNullOrWhiteSpace(nombreConductor) ||
                string.IsNullOrWhiteSpace(nombreCliente) ||
                string.IsNullOrWhiteSpace(fecha) ||
                string.IsNullOrWhiteSpace(hora) ||
                string.IsNullOrWhiteSpace(pesoIngreso))
            {
                MessageBox.Show("Todos los campos son obligatorios.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Aquí podrías guardar los datos, por ahora solo muestra un mensaje
            MessageBox.Show("Ingreso registrado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);

            // Opcional: Limpiar campos o cerrar ventana
            // this.Close();
        }
    }
}