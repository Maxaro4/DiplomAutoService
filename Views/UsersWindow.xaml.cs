using System;
using System.Data;
using System.Windows;
using DiplomAutoService.DAL;

namespace DiplomAutoService.Views
{
    public partial class UsersWindow : Window
    {
        private UserRepository userRepo = new UserRepository();

        public UsersWindow()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                DataTable users = userRepo.GetAllUsers();
                dgUsers.ItemsSource = users.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки пользователей: " + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadUsers();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string login = Microsoft.VisualBasic.Interaction.InputBox("Введите логин:", "Добавление пользователя");
                if (string.IsNullOrEmpty(login)) return;

                string fullName = Microsoft.VisualBasic.Interaction.InputBox("Введите ФИО:", "Добавление пользователя");
                if (string.IsNullOrEmpty(fullName)) return;

                string password = Microsoft.VisualBasic.Interaction.InputBox("Введите пароль:", "Добавление пользователя");
                if (string.IsNullOrEmpty(password)) return;

                string roleInput = Microsoft.VisualBasic.Interaction.InputBox("Введите роль (1 - Администратор, 2 - Мастер, 3 - Кладовщик):", "Добавление пользователя", "2");
                if (!int.TryParse(roleInput, out int roleId))
                {
                    MessageBox.Show("Неверный номер роли");
                    return;
                }

                string passwordHash = password;

                userRepo.AddUser(login, passwordHash, fullName, roleId);
                LoadUsers();
                MessageBox.Show("Пользователь добавлен");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при добавлении: " + ex.Message);
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dgUsers.SelectedItem == null)
                {
                    MessageBox.Show("Выберите пользователя для редактирования");
                    return;
                }

                var row = (DataRowView)dgUsers.SelectedItem;
                int userId = Convert.ToInt32(row["Id"]);
                string currentLogin = row["Login"].ToString();
                string currentFullName = row["FullName"].ToString();
                string currentRole = row["RoleName"].ToString();

                string newLogin = Microsoft.VisualBasic.Interaction.InputBox("Новый логин:", "Редактирование", currentLogin);
                if (string.IsNullOrEmpty(newLogin)) return;

                string newFullName = Microsoft.VisualBasic.Interaction.InputBox("Новое ФИО:", "Редактирование", currentFullName);
                if (string.IsNullOrEmpty(newFullName)) return;

                string roleInput = Microsoft.VisualBasic.Interaction.InputBox("Новая роль (1 - Администратор, 2 - Мастер, 3 - Кладовщик):", "Редактирование",
                    currentRole == "Администратор" ? "1" : (currentRole == "Мастер" ? "2" : "3"));

                if (!int.TryParse(roleInput, out int roleId))
                {
                    MessageBox.Show("Неверный номер роли");
                    return;
                }

                userRepo.UpdateUser(userId, newLogin, newFullName, roleId, true);
                LoadUsers();
                MessageBox.Show("Пользователь обновлён");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при редактировании: " + ex.Message);
            }
        }

        private void btnResetPassword_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dgUsers.SelectedItem == null)
                {
                    MessageBox.Show("Выберите пользователя");
                    return;
                }

                var row = (DataRowView)dgUsers.SelectedItem;
                int userId = Convert.ToInt32(row["Id"]);
                string userName = row["FullName"].ToString();

                string newPassword = Microsoft.VisualBasic.Interaction.InputBox($"Введите новый пароль для {userName}:", "Сброс пароля", "123");
                if (string.IsNullOrEmpty(newPassword)) return;

                userRepo.ResetPassword(userId, newPassword);
                MessageBox.Show($"Пароль для {userName} изменён");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сбросе пароля: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dgUsers.SelectedItem == null)
                {
                    MessageBox.Show("Выберите пользователя для удаления");
                    return;
                }

                var row = (DataRowView)dgUsers.SelectedItem;
                int userId = Convert.ToInt32(row["Id"]);
                string userName = row["FullName"].ToString();

                var result = MessageBox.Show($"Удалить пользователя {userName}?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    userRepo.DeleteUser(userId);
                    LoadUsers();
                    MessageBox.Show("Пользователь удалён");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при удалении: " + ex.Message);
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}