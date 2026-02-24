using Constraction_DT.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Логика взаимодействия для EmployeeWindow.xaml
    /// </summary>
    public partial class EmployeeWindow : Window
    {
        private ConstructionDBEntities _context;
        private Employees _employee;
        private ObservableCollection<Requests> _tasks;
        public EmployeeWindow(ConstructionDBEntities context, Employees employee)
        {
            InitializeComponent();
            _context = context;
            _employee = employee;

            DataContext = _employee;
            LoadTasks();
        }

        private void LoadTasks()
        {
            // Загружаем задачи сотрудника
            var tasks = _context.Requests
                .Where(r => r.AssignedEmployeeId == _employee.Id)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();

            _tasks = new ObservableCollection<Requests>(tasks);
            dgTasks.ItemsSource = _tasks;
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            _context.Entry(_employee).Reload();
            LoadTasks();
            DataContext = null;
            DataContext = _employee;
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}