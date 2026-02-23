using constraction.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace constraction.windows
{
    /// <summary>
    /// Логика взаимодействия для EntryWindow.xaml
    /// </summary>
    public partial class EntryWindow : Window
    {
        private ConstructionDBEntities _context = new ConstructionDBEntities();
        public EntryWindow()
        {
            InitializeComponent();
        }


        private void BtnOK_Click(object sender, RoutedEventArgs e)
        {
            string login = txtUsername.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль.");
                return;
            }

            try
            {
                using (var context = new ConstructionDBEntities())
                {
                    // 1. Находим пользователя по логину и паролю
                    var user = context.Users
                        .FirstOrDefault(u => u.Username == login && u.Password == password);

                    if (user == null)
                    {
                        MessageBox.Show("Неверный логин или пароль.");
                        return;
                    }

                    // 2. Находим все роли пользователя через UserRoles
                    var userRoles = context.UserRoles
                        .Where(ur => ur.UserId == user.Id)
                        .ToList();

                    if (!userRoles.Any())
                    {
                        MessageBox.Show("У пользователя нет назначенных ролей.");
                        return;
                    }

                    // 3. Получаем первую роль (если нужно несколько — можно сделать выбор)
                    var firstRoleId = userRoles.First().RoleId;

                    var role = context.Roles
                        .FirstOrDefault(r => r.Id == firstRoleId);

                    if (role == null)
                    {
                        MessageBox.Show("Роль не найдена.");
                        return;
                    }

                    // 4. Переход в зависимости от имени роли
                    string roleName = role.Name?.Trim();

                    if (string.Equals(roleName, "admin", StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show("Добро пожаловать, администратор!");
                        var teacherWindow = new AdminWindow();
                        teacherWindow.Show();
                        this.Close();
                    }
                    else if (string.Equals(roleName, "user", StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show("Добро пожаловать!");
                        var showWindow = new MainWindow();
                        showWindow.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show($"Неизвестная роль: {roleName}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка входа: " + ex.Message);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            RegistrationWindow registrationWindow = new RegistrationWindow();
            registrationWindow.Show();
            this.Hide(); // или this.Close(), если не нужно возвращаться
        }
    }
}