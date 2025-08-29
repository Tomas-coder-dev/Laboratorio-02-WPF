using System.Windows;

namespace Laboratorio
{
    public partial class MenuWindow : Window
    {
        public MenuWindow()
        {
            InitializeComponent();
        }

        private void CerrarSesion_Click(object sender, RoutedEventArgs e)
        {
            MainWindow login = new MainWindow();
            login.Show();
            this.Close();
        }

        private void IngresosButton_Click(object sender, RoutedEventArgs e)
        {
            // Abre la ventana de ingresos
            var ingresoWindow = new IngresoWindow();
            ingresoWindow.Owner = this; // Opcional, ventana modal
            ingresoWindow.ShowDialog();
        }
    }
}