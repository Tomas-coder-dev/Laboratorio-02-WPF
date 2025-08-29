using System.Windows;

namespace Laboratorio
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string usuario = UsernameTextBox.Text;
            string contraseña = PasswordBox.Password;

            // Lista de usuarios válidos
            if ((usuario == "admin" && contraseña == "1234") ||
                (usuario == "fabricio" && contraseña == "fabricio"))
            {
                // Login OK, abrir menú principal
                MenuWindow menu = new MenuWindow();
                menu.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}