using System;
using System.Data;
using System.Windows;
using DiplomAutoService.DAL;
using DiplomAutoService.Models;

namespace DiplomAutoService.Views
{
    public partial class OrdersWindow : Window
    {
        private OrderRepository orderRepo = new OrderRepository();
        private User currentUser;
        private DataTable ordersData;

        public OrdersWindow(User user)
        {
            InitializeComponent();
            currentUser = user;
            if (currentUser.RoleName != "Администратор")
            {
                 btnAddOrder.Visibility = Visibility.Collapsed;
                 btnStatus.Visibility = Visibility.Collapsed;
            }

            try
            {
                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке заказов: " + ex.Message);
            }
        }

        private void LoadOrders()
        {
            try
            {
                if (currentUser.RoleName == "Мастер")
                {
                    ordersData = orderRepo.GetOrdersByMaster(currentUser.Id);
                }
                else
                {
                    ordersData = orderRepo.GetAllOrders();
                }

                dgOrders.ItemsSource = ordersData.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка в LoadOrders: " + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadOrders();
        }

        private void btnAddOrder_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var createOrderWindow = new CreateOrderWindow();
                createOrderWindow.Owner = this;
                var result = createOrderWindow.ShowDialog();

                if (result == true)
                {
                    LoadOrders();
                    MessageBox.Show("Заказ успешно создан", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при открытии окна создания заказа: " + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnStatus_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dgOrders.SelectedItem == null)
                {
                    MessageBox.Show("Выберите заказ");
                    return;
                }

                var row = (DataRowView)dgOrders.SelectedItem;
                int orderId = int.Parse(row["Id"].ToString());
                string currentStatus = row["StatusName"].ToString();

                string newStatus = "";
                if (currentStatus == "Принят")
                    newStatus = "В работе";
                else if (currentStatus == "В работе")
                    newStatus = "Выполнен";
                else if (currentStatus == "Выполнен")
                    newStatus = "Выдан";
                else
                    newStatus = "Принят";  

                var result = MessageBox.Show($"Изменить статус заказа {row["OrderNumber"]} с '{currentStatus}' на '{newStatus}'?",
                                             "Подтверждение", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                {
                    int statusId = newStatus switch
                    {
                        "Принят" => 1,
                        "В работе" => 2,
                        "Выполнен" => 3,
                        "Выдан" => 4,
                        _ => 1
                    };
                    orderRepo.UpdateOrderStatus(orderId, statusId);
                    LoadOrders();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при изменении статуса: " + ex.Message);
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}