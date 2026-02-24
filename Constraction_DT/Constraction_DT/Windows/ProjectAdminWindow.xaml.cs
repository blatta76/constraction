using Constraction_DT.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;
using System.Xml.Linq;

namespace Constraction_DT.Windows
{
    /// <summary>
    /// Логика взаимодействия для ProjectAdminWindow.xaml
    /// </summary>
    public partial class ProjectAdminWindow : Window
    {
        private readonly ConstructionDBEntities _context = new ConstructionDBEntities();
        private Projects _projects;
        public ProjectAdminWindow()
        {
            InitializeComponent();
            DGPro.ItemsSource = _context.Projects.ToList();
        }

        private void reduct_Click(object sender, RoutedEventArgs e)
        {
            ReductProjectWindow reductProjectWindow = new ReductProjectWindow(_context, sender, this);
            reductProjectWindow.ShowDialog();
        }
    }
}
