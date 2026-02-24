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
    /// Логика взаимодействия для ClientWindow.xaml
    /// </summary>
    public partial class ClientWindow : Window
    {

        private ConstructionDBEntities _context;
        private Clients _client;
        public ClientWindow(ConstructionDBEntities context, Clients client)
        {
            InitializeComponent();
            _context = context;
            _client = client;
            LoadObjects();
        }
        private void LoadObjects()
        {
            var objects = _context.ConstructionObjects
                .Where(o => o.ClientId == _client.Id)
                .ToList();
            cmbObjects.ItemsSource = objects;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!Validate())
                return;

            try
            {
                var contract = new Contracts
                {
                    ClientId = _client.Id,
                    ObjectId = (cmbObjects.SelectedItem as ConstructionObjects)?.Id ?? 0,
                    ContractNumber = $"CN-{DateTime.Now.Year}-{_context.Contracts.Count() + 1:D4}",
                    ContractType = (cmbType.SelectedItem as ComboBoxItem)?.Content.ToString(),
                    Amount = decimal.Parse(txtAmount.Text),
                    AdvancePayment = string.IsNullOrEmpty(txtAdvance.Text) ? 0 : decimal.Parse(txtAdvance.Text),
                    StartDate = dpStartDate.SelectedDate.Value,  // Добавлено .Value
                    EndDate = dpEndDate.SelectedDate.Value,      // Добавлено .Value
                    PaymentStatus = "Ожидается",
                    Status = "На рассмотрении",
                    CreatedAt = DateTime.Now
                };

                _context.Contracts.Add(contract);
                _context.SaveChanges();

                MessageBox.Show("Контракт успешно создан!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool Validate()
        {
            if (cmbObjects.SelectedItem == null)
            {
                MessageBox.Show("Выберите объект", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (cmbType.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип контракта", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrEmpty(txtAmount.Text) || decimal.Parse(txtAmount.Text) <= 0)
            {
                MessageBox.Show("Введите корректную сумму", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (dpStartDate.SelectedDate == null || dpEndDate.SelectedDate == null)
            {
                MessageBox.Show("Выберите даты", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (dpStartDate.SelectedDate >= dpEndDate.SelectedDate)
            {
                MessageBox.Show("Дата начала должна быть раньше даты окончания", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}