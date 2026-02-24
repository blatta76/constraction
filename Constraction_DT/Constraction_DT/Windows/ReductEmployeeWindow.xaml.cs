using Constraction_DT.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Runtime.Remoting.Contexts;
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
    /// Логика взаимодействия для ReductEmployeeWindow.xaml
    /// </summary>
    public partial class ReductEmployeeWindow : Window
    {

        private ConstructionDBEntities _context;
        private Employees _employees;
        public ReductEmployeeWindow(ConstructionDBEntities context, object o, EmployeeAdminWindow employeeAdminWindow)
        {
            InitializeComponent();

            _employees = (o as Button).DataContext as Employees;
            _context = context;

            DataContext = _employees;
        }




        private void Button_Click(object sender, RoutedEventArgs e)
        {
            _context.SaveChanges();
            MessageBox.Show("Изменения сохранены.");
            this.Close();

        }
    }
}
