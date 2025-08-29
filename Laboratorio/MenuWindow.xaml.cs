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
            // Mostrar el login (MainWindow) y cerrar el menú
            MainWindow login = new MainWindow();
            login.Show();
            this.Close();
        }
    }
}