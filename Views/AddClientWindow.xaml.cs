using System;
using System.Windows;
using DiplomAutoService.DAL;

namespace DiplomAutoService.Views
{
    public partial class AddClientWindow : Window
    {
        private ClientRepository clientRepo = new ClientRepository();
        private CarRepository carRepo = new CarRepository();

        public AddClientWindow()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtLastName.Text))
                {
                    MessageBox.Show("Введите фамилию", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (string.IsNullOrEmpty(txtFirstName.Text))
                {
                    MessageBox.Show("Введите имя", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                clientRepo.AddClient(
                    txtLastName.Text,
                    txtFirstName.Text,
                    txtPhone.Text,
                    txtEmail.Text
                );

                int clientId = clientRepo.GetLastClientId();

                if (!string.IsNullOrEmpty(txtBrand.Text) && !string.IsNullOrEmpty(txtModel.Text))
                {
                    carRepo.AddCar(
                        clientId,
                        txtBrand.Text,
                        txtModel.Text,
                        txtLicensePlate.Text,
                        0 
                    );
                }

                MessageBox.Show("Клиент и автомобиль добавлены", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}