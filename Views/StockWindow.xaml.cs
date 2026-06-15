using System;
using System.Data;
using System.Windows;
using DiplomAutoService.DAL;
using DiplomAutoService.Models;

namespace DiplomAutoService.Views
{
    public partial class StockWindow : Window
    {
        private SparePartRepository repo = new SparePartRepository();
        private User currentUser;

        public StockWindow(User user)
        {
            InitializeComponent();
            currentUser = user;
            LoadAllParts();
        }

        private void LoadAllParts()
        {
            dgParts.ItemsSource = repo.GetAllSpareParts().DefaultView;
        }

        private void LoadLowStock()
        {
            dgParts.ItemsSource = repo.GetLowStockParts().DefaultView;
        }

        private void LoadReservedParts()
        {
            dgParts.ItemsSource = repo.GetReservedParts().DefaultView;
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadAllParts();
        }

        private void btnShowLow_Click(object sender, RoutedEventArgs e)
        {
            LoadLowStock();
        }

        private void btnShowReserved_Click(object sender, RoutedEventArgs e)
        {
            LoadReservedParts();
        }

        private void btnIncome_Click(object sender, RoutedEventArgs e)
        {
            if (dgParts.SelectedItem == null)
            {
                MessageBox.Show("Выберите запчасть", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var row = (DataRowView)dgParts.SelectedItem;
            int id = Convert.ToInt32(row["Id"]);
            string name = row["Name"].ToString();

            string input = Microsoft.VisualBasic.Interaction.InputBox(
                $"Введите количество для прихода:\n{name}", "Приход товара", "1");

            if (int.TryParse(input, out int qty) && qty > 0)
            {
                repo.AddStock(id, qty);
                LoadAllParts();
                MessageBox.Show($"Добавлено {qty} шт. товара {name}", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnOutcome_Click(object sender, RoutedEventArgs e)
        {
            if (dgParts.SelectedItem == null)
            {
                MessageBox.Show("Выберите запчасть", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var row = (DataRowView)dgParts.SelectedItem;
            int id = Convert.ToInt32(row["Id"]);
            string name = row["Name"].ToString();

            int available = 0;
            if (row.Row.Table.Columns.Contains("AvailableStock"))
                available = Convert.ToInt32(row["AvailableStock"]);
            else
                available = Convert.ToInt32(row["CurrentStock"]);

            string input = Microsoft.VisualBasic.Interaction.InputBox(
                $"Введите количество для расхода:\n{name}\nДоступно: {available}", "Расход товара", "1");

            if (int.TryParse(input, out int qty) && qty > 0)
            {
                if (repo.RemoveStock(id, qty))
                {
                    LoadAllParts();
                    MessageBox.Show($"Списано {qty} шт. товара {name}", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show($"Недостаточно товара! Доступно: {available}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnReserve_Click(object sender, RoutedEventArgs e)
        {
            if (dgParts.SelectedItem == null)
            {
                MessageBox.Show("Выберите запчасть", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var row = (DataRowView)dgParts.SelectedItem;
            int id = Convert.ToInt32(row["Id"]);
            string name = row["Name"].ToString();

            int available = 0;
            if (row.Row.Table.Columns.Contains("AvailableStock"))
                available = Convert.ToInt32(row["AvailableStock"]);
            else
                available = Convert.ToInt32(row["CurrentStock"]);

            string input = Microsoft.VisualBasic.Interaction.InputBox(
                $"Введите количество для резерва:\n{name}\nДоступно: {available}", "Резерв товара", "1");

            if (int.TryParse(input, out int qty) && qty > 0)
            {
                if (repo.ReservePart(id, qty))
                {
                    LoadAllParts();
                    MessageBox.Show($"Зарезервировано {qty} шт. товара {name}", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show($"Недостаточно товара! Доступно: {available}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnUnreserve_Click(object sender, RoutedEventArgs e)
        {
            if (dgParts.SelectedItem == null)
            {
                MessageBox.Show("Выберите запчасть", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var row = (DataRowView)dgParts.SelectedItem;
            int id = Convert.ToInt32(row["Id"]);
            string name = row["Name"].ToString();

            int reserved = 0;
            if (row.Row.Table.Columns.Contains("ReservedStock"))
                reserved = Convert.ToInt32(row["ReservedStock"]);

            if (reserved == 0)
            {
                MessageBox.Show($"Товар {name} не имеет активного резерва", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            string input = Microsoft.VisualBasic.Interaction.InputBox(
                $"Введите количество для снятия резерва:\n{name}\nВ резерве: {reserved}", "Снятие резерва", reserved.ToString());

            if (int.TryParse(input, out int qty) && qty > 0 && qty <= reserved)
            {
                repo.UnreservePart(id, qty);
                LoadAllParts();
                MessageBox.Show($"Снят резерв {qty} шт. товара {name}", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else if (qty > reserved)
            {
                MessageBox.Show($"Нельзя снять больше, чем в резерве!\nВ резерве: {reserved} шт.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCommit_Click(object sender, RoutedEventArgs e)
        {
            if (dgParts.SelectedItem == null)
            {
                MessageBox.Show("Выберите запчасть", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var row = (DataRowView)dgParts.SelectedItem;
            int id = Convert.ToInt32(row["Id"]);
            string name = row["Name"].ToString();

            int reserved = 0;
            if (row.Row.Table.Columns.Contains("ReservedStock"))
                reserved = Convert.ToInt32(row["ReservedStock"]);

            if (reserved == 0)
            {
                MessageBox.Show($"Товар {name} не имеет активного резерва для подтверждения", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show(
                $"Подтвердить резерв для {name}?\n\n" +
                $"Будет списано со склада: {reserved} шт.\n" +
                $"Резерв будет очищен.",
                "Подтверждение резерва",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                if (repo.CommitReservation(id, reserved))
                {
                    LoadAllParts();
                    MessageBox.Show($"Резерв подтверждён!\nСписано {reserved} шт. товара {name}", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Ошибка при подтверждении резерва", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnAddPart_Click(object sender, RoutedEventArgs e)
        {
            string partNumber = Microsoft.VisualBasic.Interaction.InputBox("Артикул:", "Новая запчасть");
            if (string.IsNullOrEmpty(partNumber)) return;

            string name = Microsoft.VisualBasic.Interaction.InputBox("Наименование:", "Новая запчасть");
            if (string.IsNullOrEmpty(name)) return;

            string minStockInput = Microsoft.VisualBasic.Interaction.InputBox("Мин. остаток (порог дефицита):", "Новая запчасть", "5");
            if (!int.TryParse(minStockInput, out int minStock)) minStock = 5;

            string priceInput = Microsoft.VisualBasic.Interaction.InputBox("Цена:", "Новая запчасть", "100");
            if (!decimal.TryParse(priceInput, out decimal price)) price = 0;

            try
            {
                repo.AddSparePart(partNumber, name, minStock, price);
                LoadAllParts();
                MessageBox.Show("Запчасть добавлена", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при добавлении: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void btnDeletePart_Click(object sender, RoutedEventArgs e)
        {
            if (dgParts.SelectedItem == null)
            {
                MessageBox.Show("Выберите запчасть для удаления", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var row = (DataRowView)dgParts.SelectedItem;
            int id = Convert.ToInt32(row["Id"]);
            string name = row["Name"].ToString();
            string partNumber = row["PartNumber"].ToString();

            var result = MessageBox.Show(
                $"Вы действительно хотите удалить запчасть?\n\n" +
                $"Артикул: {partNumber}\n" +
                $"Наименование: {name}\n\n" +
                $"ВНИМАНИЕ! Будут также удалены:\n" +
                $"- Все уведомления о дефиците по этой запчасти\n\n" +
                $"Это действие необратимо!",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    repo.DeleteSparePart(id);
                    LoadAllParts();
                    MessageBox.Show($"Запчасть \"{name}\" успешно удалена", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}