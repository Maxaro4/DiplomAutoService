using System.Windows;
using DiplomAutoService.DAL;
using DiplomAutoService.Models;

namespace DiplomAutoService.Views
{
    public partial class LoginWindow : Window
    {
        private AuthService authService = new AuthService();

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Введите логин и пароль";
                return;
            }

            User user = authService.Authenticate(login, password);

            if (user != null)
            {
                MainWindow mainWindow = new MainWindow(user);
                mainWindow.Show();
                this.Close();
            }
            else
            {
                lblError.Text = "Неверный логин или пароль";
                txtPassword.Clear();
            }
        }
    }
}