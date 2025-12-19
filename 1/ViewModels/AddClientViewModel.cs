using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using BLL.DTO;
using _1.ViewModels;

namespace _1.Admin.ViewModels
{
    public class AddClientViewModel : INotifyPropertyChanged, IDataErrorInfo
    {
        public event PropertyChangedEventHandler PropertyChanged;
        public event EventHandler<bool?> DialogClosed;

        private string _fio;
        private string _login;
        private string _password;
        private string _phoneNumber;
        private string _errorMessage;
        private bool _hasErrors;

        public UserDTO NewClient { get; private set; }

        public string FIO
        {
            get => _fio;
            set
            {
                if (_fio != value)
                {
                    _fio = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(CanAddClient));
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
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(CanAddClient));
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
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(CanAddClient));
                }
            }
        }

        public string PhoneNumber
        {
            get => _phoneNumber;
            set
            {
                if (_phoneNumber != value)
                {
                    _phoneNumber = value;
                    OnPropertyChanged();
                }
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                if (_errorMessage != value)
                {
                    _errorMessage = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool HasErrors
        {
            get => _hasErrors;
            set
            {
                if (_hasErrors != value)
                {
                    _hasErrors = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool CanAddClient => ValidateForm(true);

        public ICommand AddClientCommand { get; }
        public ICommand CancelCommand { get; }

        public AddClientViewModel()
        {
            AddClientCommand = new RelayCommand(AddClient, () => CanAddClient);
            CancelCommand = new RelayCommand(Cancel);
        }

        private void AddClient()
        {
            if (ValidateForm())
            {
                NewClient = new UserDTO
                {
                    FIO = FIO?.Trim(),
                    Login = Login?.Trim(),
                    Password = Password,
                    PhoneNumber = string.IsNullOrWhiteSpace(PhoneNumber) ? null : PhoneNumber?.Trim()
                };

                DialogClosed?.Invoke(this, true);
            }
        }

        private void Cancel()
        {
            NewClient = null;
            DialogClosed?.Invoke(this, false);
        }

        private bool ValidateForm(bool silent = false)
        {
            ErrorMessage = null;
            HasErrors = false;

            if (string.IsNullOrWhiteSpace(FIO))
            {
                if (!silent) ErrorMessage = "Поле 'ФИО' обязательно для заполнения.";
                HasErrors = true;
                return false;
            }

            if (string.IsNullOrWhiteSpace(Login))
            {
                if (!silent) ErrorMessage = "Поле 'Логин' обязательно для заполнения.";
                HasErrors = true;
                return false;
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                if (!silent) ErrorMessage = "Поле 'Пароль' обязательно для заполнения.";
                HasErrors = true;
                return false;
            }

            if (Password.Length < 4)
            {
                if (!silent) ErrorMessage = "Пароль должен содержать минимум 4 символа.";
                HasErrors = true;
                return false;
            }

            return true;
        }

        #region INotifyPropertyChanged Implementation
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion

        #region IDataErrorInfo Implementation
        public string Error => null;

        public string this[string columnName]
        {
            get
            {
                string error = null;

                switch (columnName)
                {
                    case nameof(FIO):
                        if (string.IsNullOrWhiteSpace(FIO))
                            error = "ФИО обязательно для заполнения";
                        break;

                    case nameof(Login):
                        if (string.IsNullOrWhiteSpace(Login))
                            error = "Логин обязателен для заполнения";
                        break;

                    case nameof(Password):
                        if (string.IsNullOrWhiteSpace(Password))
                            error = "Пароль обязателен для заполнения";
                        else if (Password.Length < 4)
                            error = "Пароль должен содержать минимум 4 символа";
                        break;
                }

                HasErrors = !string.IsNullOrEmpty(error);
                return error;
            }
        }
        #endregion
    }
}