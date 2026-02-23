using Constraction_DT.Models;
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

namespace Constraction_DT.Windows
{
    /// <summary>
    /// Логика взаимодействия для EntryWindow.xaml
    /// </summary>
    public partial class EntryWindow : Window
    {
        public ConstructionDBEntities _context = new ConstructionDBEntities();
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

                    if (string.Equals(roleName, "Admin", StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show("Добро пожаловать, администратор!");
                        var adminWindow = new AdminWindow();
                        adminWindow.Show();
                        this.Close();
                    }
                    else if (string.Equals(roleName, "Client", StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show("Добро пожаловать!");
                        var clientWindow = new ClientWindow();
                        clientWindow.Show();
                        this.Hide();
                    }
                    else if (string.Equals(roleName, "Employee", StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show("Добрый день работяга!");
                        var employeeWindow = new EmployeeWindow();
                        employeeWindow.Show();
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

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {

        }
    }
}
