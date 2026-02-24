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
    /// Логика взаимодействия для ReductProjectWindow.xaml
    /// </summary>
    public partial class ReductProjectWindow : Window
    {
        private ConstructionDBEntities _context;
        private Projects _projects;
        public ReductProjectWindow(ConstructionDBEntities context, object o, ProjectAdminWindow progectAdminWindow)
        { 
            InitializeComponent();
            _projects = (o as Button).DataContext as Projects;
            _context = context;
            DataContext = _projects;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            _context.SaveChanges();
            MessageBox.Show("Изменения сохранены.");
            this.Close();
        }
    }
}
