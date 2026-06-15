using System.Data;
using System.Windows;
using DiplomAutoService.DAL;

namespace DiplomAutoService.Views
{
    public partial class ClientsWindow : Window
    {
        private ClientRepository repo = new ClientRepository();

        public ClientsWindow()
        {
            InitializeComponent();
            LoadClients();
        }

        private void LoadClients()
        {
            dgClients.ItemsSource = repo.GetAllClients().DefaultView;
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadClients();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            AddClientWindow addWindow = new AddClientWindow();
            addWindow.Owner = this;
            if (addWindow.ShowDialog() == true)
            {
                LoadClients(); 
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}