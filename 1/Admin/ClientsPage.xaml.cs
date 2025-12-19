using _1.ViewModels;
using BLL.DTO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace _1.Admin
{
    public partial class ClientsPage : Page
    {
        private readonly ClientsViewModel _viewModel;

        public ClientsPage(UserDTO currentUser)
        {
            try
            {
                InitializeComponent();

                // Создаем и устанавливаем ViewModel
                _viewModel = new ClientsViewModel(currentUser);
                DataContext = _viewModel;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка при инициализации страницы: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обработчики для поля поиска (остаются в code-behind для UI логики)
        private void TxtFioSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtFioSearch.Text == "Введите ФИО")
            {
                txtFioSearch.Text = "";
                txtFioSearch.Foreground = Brushes.Black;
            }
        }

        private void TxtFioSearch_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFioSearch.Text))
            {
                txtFioSearch.Text = "Введите ФИО";
                txtFioSearch.Foreground = Brushes.Gray;
            }
        }

        protected override void OnInitialized(System.EventArgs e)
        {
            base.OnInitialized(e);
            // Данные теперь загружаются в ViewModel при создании
        }
    }
}