using System;
using System.Collections.Generic;
using System.Data;
using System.Windows;
using DiplomAutoService.DAL;

namespace DiplomAutoService.Views
{
    public partial class CreateOrderWindow : Window
    {
        private ClientRepository clientRepo = new ClientRepository();
        private CarRepository carRepo = new CarRepository();
        private UserRepository userRepo = new UserRepository();
        private ServiceRepository serviceRepo = new ServiceRepository();
        private SparePartRepository partRepo = new SparePartRepository();
        private OrderRepository orderRepo = new OrderRepository();

        public CreateOrderWindow()
        {
            InitializeComponent();
            dpPlannedDate.SelectedDate = DateTime.Today;
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                var clientsTable = clientRepo.GetAllClients();
                var clientList = new List<KeyValuePair<int, string>>();
                foreach (DataRow row in clientsTable.Rows)
                {
                    int id = Convert.ToInt32(row["Id"]);
                    string name = $"{row["LastName"]} {row["FirstName"]}";
                    clientList.Add(new KeyValuePair<int, string>(id, name));
                }
                cmbClients.ItemsSource = clientList;
                cmbClients.DisplayMemberPath = "Value";
                cmbClients.SelectedValuePath = "Key";

                var mastersTable = userRepo.GetAllMasters();
                var masterList = new List<KeyValuePair<int, string>>();
                foreach (DataRow row in mastersTable.Rows)
                {
                    int id = Convert.ToInt32(row["Id"]);
                    string name = row["FullName"].ToString();
                    masterList.Add(new KeyValuePair<int, string>(id, name));
                }
                cmbMasters.ItemsSource = masterList;
                cmbMasters.DisplayMemberPath = "Value";
                cmbMasters.SelectedValuePath = "Key";

                cmbCars.IsEnabled = false;

                var services = serviceRepo.GetAllServices();
                lstServices.ItemsSource = services.DefaultView;



                var parts = partRepo.GetAllSpareParts();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void cmbClients_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (cmbClients.SelectedItem == null) return;

            var selected = (System.Collections.Generic.KeyValuePair<int, string>)cmbClients.SelectedItem;
            int clientId = selected.Key;

            try
            {
                var carsTable = carRepo.GetCarsByClient(clientId);
                var carList = new List<KeyValuePair<int, string>>();

                MessageBox.Show($"Найдено авто: {carsTable.Rows.Count}");

                foreach (DataRow row in carsTable.Rows)
                {
                    int id = Convert.ToInt32(row["Id"]);
                    string carInfo = $"{row["Brand"]} {row["Model"]} ({row["LicensePlate"]})";
                    carList.Add(new KeyValuePair<int, string>(id, carInfo));
                }

                cmbCars.ItemsSource = carList;
                cmbCars.DisplayMemberPath = "Value";
                cmbCars.SelectedValuePath = "Key";
                cmbCars.IsEnabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки авто: " + ex.Message);
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cmbClients.SelectedItem == null)
            {
                MessageBox.Show("Выберите клиента");
                return;
            }
            if (cmbCars.SelectedItem == null)
            {
                MessageBox.Show("Выберите автомобиль");
                return;
            }
            if (cmbMasters.SelectedItem == null)
            {
                MessageBox.Show("Выберите мастера");
                return;
            }

            int clientId = ((KeyValuePair<int, string>)cmbClients.SelectedItem).Key;
            int carId = ((KeyValuePair<int, string>)cmbCars.SelectedItem).Key;
            int masterId = ((KeyValuePair<int, string>)cmbMasters.SelectedItem).Key;
            DateTime plannedDate = dpPlannedDate.SelectedDate ?? DateTime.Today;

            string orderNumber = $"З-{DateTime.Now:yyyyMMdd-HHmmss}";

            try
            {
                int orderId = orderRepo.AddOrder(orderNumber, clientId, carId, masterId, plannedDate);
                MessageBox.Show($"Заказ {orderNumber} создан!");
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}