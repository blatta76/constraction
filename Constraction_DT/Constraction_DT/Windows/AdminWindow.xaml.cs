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
    /// Логика взаимодействия для AdminWindow.xaml
    /// </summary>
    public partial class AdminWindow : Window
    {
        private readonly ConstructionDBEntities _context = new ConstructionDBEntities();
        public AdminWindow()
        {
            InitializeComponent();
        }

        private void Project_Click(object sender, RoutedEventArgs e)
        {
            ProjectAdminWindow projectAdminWindow = new ProjectAdminWindow();
            projectAdminWindow.Show();
            this.Close();
        }

        private void Employee_Click(object sender, RoutedEventArgs e)
        {
            EmployeeAdminWindow employeeAdminWindow = new EmployeeAdminWindow();
            employeeAdminWindow.Show();
            this.Close();
        }

     

        private void Client_Click(object sender, RoutedEventArgs e)
        {
            var context = new ConstructionDBEntities();
            var newClient = new Clients();  // или данные из формы
            var window = new ClientWindow(context, newClient);
            window.ShowDialog();
        }

     

        private void EnterB_Click(object sender, RoutedEventArgs e)
        {
            EntryWindow entryWindow = new EntryWindow();
            entryWindow.Show();
            this.Close();
        }
    }
}
