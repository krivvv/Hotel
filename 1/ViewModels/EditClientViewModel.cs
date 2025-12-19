using BLL.DTO;
using BLL.Services;
using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace _1.ViewModels
{
    public class EditClientViewModel : INotifyPropertyChanged
    {
        private readonly ClientService _clientService;
        private readonly UserDTO _originalClient;
        private readonly string _originalPassword;

        private string _fio;
        private string _login;
        private string _password;
        private string _phone;

        public event PropertyChangedEventHandler PropertyChanged;

        public EditClientViewModel(UserDTO client, string currentPassword = null)
        {
            _clientService = new ClientService();
            _originalClient = client;
            _originalPassword = currentPassword;

            // Инициализация свойств
            FIO = client.FIO;
            Login = client.Login;
            Phone = client.PhoneNumber;
            Password = currentPassword ?? "******";

            SaveCommand = new RelayCommand(Save, CanSave);
            CancelCommand = new RelayCommand(Cancel);
        }

        #region Свойства

        public string FIO
        {
            get => _fio;
            set
            {
                if (_fio != value)
                {
                    _fio = value;
                    OnPropertyChanged(nameof(FIO));
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public string Login
        {
            get => _login;
            set
            {
                if (_login != value)
                {
                    _login = value;
                    OnPropertyChanged(nameof(Login));
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                if (_password != value)
                {
                    _password = value;
                    OnPropertyChanged(nameof(Password));
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public string Phone
        {
            get => _phone;
            set
            {
                if (_phone != value)
                {
                    _phone = value;
                    OnPropertyChanged(nameof(Phone));
                }
            }
        }

        public UserDTO UpdatedClient { get; private set; }
        public bool DialogResult { get; private set; }

        #endregion

        #region Команды

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        #endregion

        #region Методы

        private bool CanSave(object parameter)
        {
            return !string.IsNullOrWhiteSpace(FIO) &&
                   !string.IsNullOrWhiteSpace(Login) &&
                   (!string.IsNullOrWhiteSpace(Password) || Password == "******");
        }

        private void Save(object parameter)
        {
            if (ValidateForm())
            {
                try
                {
                    // Создаем обновленные данные клиента
                    var updatedClient = new UserDTO
                    {
                        Id = _originalClient.Id,
                        FIO = FIO.Trim(),
                        Login = Login.Trim(),
                        PhoneNumber = string.IsNullOrWhiteSpace(Phone) ? null : Phone.Trim()
                    };

                    // Обновляем пароль только если он был изменен
                    string newPassword = Password.Trim();
                    if (!string.IsNullOrWhiteSpace(newPassword) &&
                        newPassword != _originalPassword &&
                        newPassword != "******")
                    {
                        updatedClient.Password = newPassword;
                    }

                    // Сохраняем изменения через сервис
                    var result = _clientService.UpdateClient(updatedClient);

                    if (result)
                    {
                        UpdatedClient = updatedClient;
                        DialogResult = true;
                        CloseWindow(parameter as Window);
                    }
                    else
                    {
                        MessageBox.Show("Не удалось обновить данные клиента.",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при обновлении клиента: {ex.Message}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Cancel(object parameter)
        {
            DialogResult = false;
            CloseWindow(parameter as Window);
        }

        private bool ValidateForm()
        {
            // Валидация ФИО
            if (string.IsNullOrWhiteSpace(FIO))
            {
                MessageBox.Show("Поле 'ФИО' обязательно для заполнения.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            // Валидация логина
            if (string.IsNullOrWhiteSpace(Login))
            {
                MessageBox.Show("Поле 'Логин' обязательно для заполнения.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            // Валидация пароля (если введен новый)
            string newPassword = Password.Trim();
            if (!string.IsNullOrWhiteSpace(newPassword) &&
                newPassword != _originalPassword &&
                newPassword != "******")
            {
                if (newPassword.Length < 4)
                {
                    MessageBox.Show("Новый пароль должен содержать минимум 4 символа.", "Внимание",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
            }

            return true;
        }

        private void CloseWindow(Window window)
        {
            if (window != null)
            {
                window.DialogResult = DialogResult;
                window.Close();
            }
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion
    }
}