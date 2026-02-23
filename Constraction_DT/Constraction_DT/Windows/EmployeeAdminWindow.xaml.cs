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
    /// Логика взаимодействия для EmployeeAdminWindow.xaml
    /// </summary>
    public partial class EmployeeAdminWindow : Window

    {
        private readonly ConstructionDBEntities _context = new ConstructionDBEntities();
        private Employees _employees;
        public EmployeeAdminWindow()
        {
            InitializeComponent();
            DGEmpl.ItemsSource = _context.Employees.ToList();
        }

        private void reduct_Click(object sender, RoutedEventArgs e)
        {
            
        }
    }
}
