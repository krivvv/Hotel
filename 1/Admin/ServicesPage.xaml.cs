using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using BLL.DTO;
using _1.Admin.ViewModels;
using System;

namespace _1.Admin
{
    public partial class ServicesPage : Page
    {
        private readonly ServicesViewModel _viewModel;

        public ServicesPage(UserDTO currentUser)
        {
            try
            {
                InitializeComponent();

                // Создаем ViewModel и передаем пользователя
                _viewModel = new ServicesViewModel(currentUser);
                DataContext = _viewModel;

                Loaded += (s, e) => _viewModel.LoadServices();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации страницы: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            try
            {
                if (sender is TextBox textBox && textBox.Text == "Поиск по названию")
                {
                    textBox.Text = "";
                    textBox.Foreground = Brushes.Black;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в GotFocus: {ex.Message}");
            }
        }

        private void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            try
            {
                if (sender is TextBox textBox && string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.Text = "Поиск по названию";
                    textBox.Foreground = Brushes.Gray;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в LostFocus: {ex.Message}");
            }
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                // Проверяем, что ViewModel инициализирован
                if (_viewModel == null) return;

                if (sender is ComboBox comboBox && comboBox.SelectedItem is ComboBoxItem selectedItem)
                {
                    _viewModel.SelectedStatusFilter = selectedItem.Tag?.ToString() ?? "all";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в ComboBox_SelectionChanged: {ex.Message}");
            }
        }

        private void DataGridRow_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            try
            {
                // Проверяем, что ViewModel инициализирован
                if (_viewModel == null || _viewModel.EditServiceCommand == null) return;

                if (sender is DataGridRow row && row.DataContext is ServiceDTO service)
                {
                    if (_viewModel.EditServiceCommand.CanExecute(service))
                    {
                        _viewModel.EditServiceCommand.Execute(service);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в DataGridRow_MouseDoubleClick: {ex.Message}");
            }
        }
    }
}