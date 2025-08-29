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

            if ((usuario == "admin" && contraseña == "1234") ||
                (usuario == "fabricio" && contraseña == "fabricio"))
            {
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