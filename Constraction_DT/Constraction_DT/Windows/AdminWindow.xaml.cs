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
        public AdminWindow()
        {
            InitializeComponent();
        }

        private void Project_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Employee_Click(object sender, RoutedEventArgs e)
        {
            EmployeeAdminWindow employeeAdminWindow = new EmployeeAdminWindow();
            employeeAdminWindow.Show();
            this.Close();
        }

     

        private void Client_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
