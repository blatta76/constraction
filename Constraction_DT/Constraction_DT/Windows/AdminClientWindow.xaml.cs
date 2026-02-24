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
    /// Логика взаимодействия для AdminClientWindow.xaml
    /// </summary>
    public partial class AdminClientWindow : Window
    {
        private readonly ConstructionDBEntities _context = new ConstructionDBEntities();
        private Clients _client;
        public AdminClientWindow()
        {
            InitializeComponent();
            DGCli.ItemsSource = _context.Clients.ToList();
        }
    }
}
