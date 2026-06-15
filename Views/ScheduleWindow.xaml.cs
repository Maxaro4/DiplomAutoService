using System;
using System.Data;
using System.Windows;
using DiplomAutoService.DAL;

namespace DiplomAutoService.Views
{
    public partial class ScheduleWindow : Window
    {
        private OrderRepository orderRepo = new OrderRepository();
        private UserRepository userRepo = new UserRepository();
        private DataTable allOrders;

        public ScheduleWindow()
        {
            InitializeComponent();
            dpDate.SelectedDate = DateTime.Today;
            LoadMasters();
            LoadAllOrders();
        }

        private void LoadMasters()
        {
            try
            {
                DataTable masters = userRepo.GetAllMasters();

                cmbMasters.Items.Clear();

                foreach (DataRow row in masters.Rows)
                {
                    string fullName = row["FullName"].ToString();
                    int id = Convert.ToInt32(row["Id"]);

                    var item = new { Id = id, Name = fullName };
                    cmbMasters.Items.Add(item);
                }

                cmbMasters.DisplayMemberPath = "Name";
                cmbMasters.SelectedValuePath = "Id";

                if (cmbMasters.Items.Count == 0)
                {
                    MessageBox.Show("Нет мастеров в базе данных. Добавьте мастера.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки мастеров: " + ex.Message);
            }
        }

        private void LoadAllOrders()
        {
            allOrders = orderRepo.GetAllOrders();
            dgOrders.ItemsSource = allOrders.DefaultView;
        }

        private void LoadOrdersByMaster(int masterId)
        {
            DataTable orders = orderRepo.GetOrdersByMaster(masterId);
            dgOrders.ItemsSource = orders.DefaultView;
        }

        private void cmbMasters_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (cmbMasters.SelectedValue != null && cmbMasters.SelectedValue is int)
            {
                int masterId = (int)cmbMasters.SelectedValue;
                LoadOrdersByMaster(masterId);
            }
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            if (cmbMasters.SelectedValue != null && cmbMasters.SelectedValue is int)
            {
                int masterId = (int)cmbMasters.SelectedValue;
                LoadOrdersByMaster(masterId);
            }
            else
            {
                LoadAllOrders();
            }
            MessageBox.Show("Список обновлён", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnAssignMaster_Click(object sender, RoutedEventArgs e)
        {
            if (dgOrders.SelectedItem == null)
            {
                MessageBox.Show("Выберите заказ", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cmbMasters.SelectedValue == null)
            {
                MessageBox.Show("Выберите мастера", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var row = (DataRowView)dgOrders.SelectedItem;
                int orderId = Convert.ToInt32(row["Id"]);
                int masterId = (int)cmbMasters.SelectedValue;
                string orderNumber = row["OrderNumber"].ToString();

                var result = MessageBox.Show($"Назначить мастера на заказ №{orderNumber}?",
                                             "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    orderRepo.AssignMaster(orderId, masterId);
                    RefreshCurrentView();
                    MessageBox.Show("Мастер успешно назначен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при назначении мастера: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnChangeDate_Click(object sender, RoutedEventArgs e)
        {
            if (dgOrders.SelectedItem == null)
            {
                MessageBox.Show("Выберите заказ", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (dpDate.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var row = (DataRowView)dgOrders.SelectedItem;
                int orderId = Convert.ToInt32(row["Id"]);
                string orderNumber = row["OrderNumber"].ToString();
                DateTime newDate = dpDate.SelectedDate.Value;

                var result = MessageBox.Show($"Изменить дату заказа №{orderNumber} на {newDate:dd.MM.yyyy}?",
                                             "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    orderRepo.UpdatePlannedDate(orderId, newDate);
                    RefreshCurrentView();
                    MessageBox.Show("Дата успешно изменена", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при изменении даты: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RefreshCurrentView()
        {
            if (cmbMasters.SelectedValue != null && cmbMasters.SelectedValue is int)
            {
                int masterId = (int)cmbMasters.SelectedValue;
                LoadOrdersByMaster(masterId);
            }
            else
            {
                LoadAllOrders();
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}