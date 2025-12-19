using System;
using System.Windows;
using System.Windows.Input;
using _1.Admin.ViewModels;

namespace _1.Admin
{
    public partial class AddEditServiceWindow : Window
    {
        private AddEditServiceViewModel _viewModel;

        public BLL.DTO.ServiceDTO ServiceDto => _viewModel?.ResultService;

        // Конструктор для добавления новой услуги
        public AddEditServiceWindow()
        {
            InitializeComponent();
            InitializeViewModel(null);
        }

        // Конструктор для редактирования/восстановления
        public AddEditServiceWindow(BLL.DTO.ServiceDTO service)
        {
            InitializeComponent();
            InitializeViewModel(service);
        }

        private void InitializeViewModel(BLL.DTO.ServiceDTO service)
        {
            if (service == null)
                _viewModel = new AddEditServiceViewModel();
            else
                _viewModel = new AddEditServiceViewModel(service);

            DataContext = _viewModel;

            // Подписываемся на события ViewModel
            _viewModel.OnCloseRequested += ViewModel_OnCloseRequested;
            _viewModel.OnValidationError += ViewModel_OnValidationError;
        }

        private void ViewModel_OnCloseRequested(object sender, EventArgs e)
        {
            DialogResult = _viewModel.DialogResult;
            Close();
        }

        private void ViewModel_OnValidationError(string errorMessage)
        {
            MessageBox.Show(errorMessage, "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        // Валидация ввода только цифр для стоимости
        private void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            var textBox = sender as System.Windows.Controls.TextBox;
            if (textBox != null)
            {
                // Проверяем, что вводятся только цифры
                foreach (char c in e.Text)
                {
                    if (!char.IsDigit(c))
                    {
                        e.Handled = true;
                        return;
                    }
                }
            }
        }

        // Удаление нечисловых символов при вставке
        private void TextBox_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            if (e.DataObject.GetDataPresent(typeof(string)))
            {
                var text = (string)e.DataObject.GetData(typeof(string));
                if (!IsNumeric(text))
                {
                    e.CancelCommand();
                }
            }
            else
            {
                e.CancelCommand();
            }
        }

        private bool IsNumeric(string text)
        {
            foreach (char c in text)
            {
                if (!char.IsDigit(c))
                    return false;
            }
            return true;
        }

        protected override void OnClosed(EventArgs e)
        {
            // Отписываемся от событий
            if (_viewModel != null)
            {
                _viewModel.OnCloseRequested -= ViewModel_OnCloseRequested;
                _viewModel.OnValidationError -= ViewModel_OnValidationError;
            }

            base.OnClosed(e);
        }
    }
}