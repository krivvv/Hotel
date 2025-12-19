using BLL.Services;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace _1.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged, IDisposable
    {
        private readonly AuthService _authService;
        private string _username;
        private string _password;
        private string _errorMessage;
        private bool _isLoading;
        private Visibility _errorVisibility = Visibility.Collapsed;
        private Visibility _loadingVisibility = Visibility.Collapsed;

        public ICommand LoginCommand { get; private set; }
        public ICommand UsernameEnterCommand { get; private set; }
        public ICommand PasswordEnterCommand { get; private set; }

        public LoginViewModel()
        {
            _authService = new AuthService();
            LoginCommand = new RelayCommand(async () => await PerformLoginAsync());
            UsernameEnterCommand = new RelayCommand(() => OnUsernameEnter());
            PasswordEnterCommand = new RelayCommand(() => OnPasswordEnter());
        }

        public string Username
        {
            get => _username;
            set
            {
                _username = value;
                OnPropertyChanged();
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged();
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                _errorMessage = value;
                OnPropertyChanged();
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsNotLoading));
                OnPropertyChanged(nameof(LoginButtonContent));
            }
        }

        public bool IsNotLoading => !_isLoading;

        public string LoginButtonContent => _isLoading ? "Подождите..." : "Войти";

        public Visibility ErrorVisibility
        {
            get => _errorVisibility;
            set
            {
                _errorVisibility = value;
                OnPropertyChanged();
            }
        }

        public Visibility LoadingVisibility
        {
            get => _loadingVisibility;
            set
            {
                _loadingVisibility = value;
                OnPropertyChanged();
            }
        }

        private void OnUsernameEnter()
        {
            // Фокус на поле пароля
            // Это можно реализовать через поведение в View
        }

        private void OnPasswordEnter()
        {
            // Автоматический вход при нажатии Enter в поле пароля
            _ = PerformLoginAsync();
        }

        private async Task PerformLoginAsync()
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(Username))
            {
                ShowError("Введите логин");
                return;
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                ShowError("Введите пароль");
                return;
            }

            // Показать индикатор загрузки
            SetLoadingState(true);

            try
            {
                // Аутентификация
                var user = _authService.Authenticate(Username, Password);

                if (user != null)
                {
                    // Успешный вход
                    ShowError("", false);

                    // Сохраняем данные пользователя в App
                    App.CurrentUser = user;

                    // Запускаем переход на главное окно
                    OnLoginSuccessful?.Invoke();
                }
                else
                {
                    ShowError("Неверный логин или пароль");
                    Password = string.Empty;
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка подключения: {ex.Message}");
            }
            finally
            {
                SetLoadingState(false);
            }
        }

        private void ShowError(string message, bool show = true)
        {
            if (show)
            {
                ErrorMessage = message;
                ErrorVisibility = Visibility.Visible;
            }
            else
            {
                ErrorVisibility = Visibility.Collapsed;
            }
        }

        private void SetLoadingState(bool isLoading)
        {
            IsLoading = isLoading;
            LoadingVisibility = isLoading ? Visibility.Visible : Visibility.Collapsed;
        }

        // Событие для уведомления View об успешном входе
        public event Action OnLoginSuccessful;

        public void Dispose()
        {
            _authService?.Dispose();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}