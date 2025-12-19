using System;
using System.Windows;
using System.Windows.Controls;
using _1.ViewModels;

namespace _1
{
    public partial class LoginWindow : Window
    {
        private readonly LoginViewModel _viewModel;

        public LoginWindow()
        {
            InitializeComponent();
            _viewModel = new LoginViewModel();
            _viewModel.OnLoginSuccessful += OnLoginSuccessful;
            DataContext = _viewModel;

            // Подписываемся на событие загрузки окна
            Loaded += LoginWindow_Loaded;
        }

        private void LoginWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Подписываемся на изменение пароля после загрузки контролов
            PasswordBox.PasswordChanged += PasswordBox_PasswordChanged;

            // Привязываем состояние загрузки к IsEnabled
            var binding = new System.Windows.Data.Binding("IsNotLoading")
            {
                Source = _viewModel
            };
            UsernameTextBox.SetBinding(TextBox.IsEnabledProperty, binding);
            PasswordBox.SetBinding(PasswordBox.IsEnabledProperty, binding);
            var button = this.FindName("LoginButton") as Button;
            if (button != null)
            {
                button.SetBinding(Button.IsEnabledProperty, binding);
            }
        }

        private void OnLoginSuccessful()
        {
            // Открываем главное окно
            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (sender is PasswordBox passwordBox)
            {
                _viewModel.Password = passwordBox.Password;
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);

            // Отписываемся от события
            _viewModel.OnLoginSuccessful -= OnLoginSuccessful;

            // Освобождаем ресурсы
            _viewModel.Dispose();

            // Если пользователь закрыл окно входа без входа
            if (App.CurrentUser == null)
            {
                // Закрываем приложение
                Application.Current.Shutdown();
            }
        }
    }
}