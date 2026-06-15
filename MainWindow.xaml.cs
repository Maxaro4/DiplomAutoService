using System.Windows;
using DiplomAutoService.Models;
using DiplomAutoService.Views;
using System.Windows.Controls;
using System.Windows.Media;

namespace DiplomAutoService
{
    public partial class MainWindow : Window
    {
        private User currentUser;

        public MainWindow(User user)
        {
            InitializeComponent();
            currentUser = user;

            lblUserInfo.Text = $"Пользователь: {user.FullName} | Роль: {user.RoleName}";
            lblWelcome.Text = $"Добро пожаловать, {user.FullName}!";


            switch (user.RoleName)
            {
                case "Администратор":
                    menuOrders.Visibility = Visibility.Visible;
                    menuStock.Visibility = Visibility.Visible;
                    menuClients.Visibility = Visibility.Visible;
                    menuReports.Visibility = Visibility.Visible;
                    menuSchedule.Visibility = Visibility.Visible;
                    menuUsers.Visibility = Visibility.Visible;
                    break;

                case "Мастер":
                    menuOrders.Visibility = Visibility.Visible;
                    menuStock.Visibility = Visibility.Collapsed;
                    menuClients.Visibility = Visibility.Collapsed;
                    menuReports.Visibility = Visibility.Collapsed;
                    menuSchedule.Visibility = Visibility.Collapsed;
                    menuUsers.Visibility = Visibility.Collapsed;
                    break;

                case "Кладовщик":
                    menuOrders.Visibility = Visibility.Collapsed;
                    menuStock.Visibility = Visibility.Visible;
                    menuClients.Visibility = Visibility.Collapsed;
                    menuReports.Visibility = Visibility.Collapsed;
                    menuSchedule.Visibility = Visibility.Collapsed;
                    menuUsers.Visibility = Visibility.Collapsed;
                    break;
            }
        }

        private void Orders_Click(object sender, RoutedEventArgs e)
        {
            lblStatus.Text = "Открыт раздел: Заказы";
            OrdersWindow ordersWindow = new OrdersWindow(currentUser);
            ordersWindow.Owner = this;
            ordersWindow.ShowDialog();
        }

        private void Stock_Click(object sender, RoutedEventArgs e)
        {
            lblStatus.Text = "Открыт раздел: Склад";
            StockWindow stockWindow = new StockWindow(currentUser);
            stockWindow.Owner = this;
            stockWindow.ShowDialog();
        }

        private void Clients_Click(object sender, RoutedEventArgs e)
        {
            lblStatus.Text = "Открыт раздел: Клиенты";
            ClientsWindow clientsWindow = new ClientsWindow();
            clientsWindow.Owner = this;
            clientsWindow.ShowDialog();
        }

        private void Reports_Click(object sender, RoutedEventArgs e)
        {
            lblStatus.Text = "Открыт раздел: Отчёты";
            ReportsWindow reportsWindow = new ReportsWindow();
            reportsWindow.Owner = this;
            reportsWindow.ShowDialog();
        }

        private void Schedule_Click(object sender, RoutedEventArgs e)
        {
            lblStatus.Text = "Открыт раздел: Планирование";
            ScheduleWindow scheduleWindow = new ScheduleWindow();
            scheduleWindow.Owner = this;
            scheduleWindow.ShowDialog();
        }

        private void Users_Click(object sender, RoutedEventArgs e)
        {
            lblStatus.Text = "Открыт раздел: Пользователи";
            UsersWindow usersWindow = new UsersWindow();
            usersWindow.Owner = this;
            usersWindow.ShowDialog();
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Выйти из системы?", "Подтверждение",
                                         MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                LoginWindow login = new LoginWindow();
                login.Show();
                this.Close();
            }
        }
    }
}