using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using BLL.DTO;
using _1.ViewModels; // Убедитесь, что это правильное пространство имен

namespace _1.Admin.ViewModels
{
    public class AddEditServiceViewModel : INotifyPropertyChanged
    {
        private readonly ServiceDTO _originalService;
        private bool _isEditMode;
        private bool _isRestoreMode;

        // Свойства для привязки
        private string _title;
        private string _subtitle;
        private string _saveButtonText;
        private bool _isReadOnly;
        private string _name;
        private string _cost;
        private string _description;

        // Команды (инициализируем в конструкторе)
        public ICommand SaveCommand { get; private set; }
        public ICommand CancelCommand { get; private set; }

        // Результат
        public ServiceDTO ResultService { get; private set; }
        public bool DialogResult { get; private set; }

        // Конструктор для добавления новой услуги
        public AddEditServiceViewModel()
        {
            _isEditMode = false;
            _isRestoreMode = false;

            InitializeCommands();
            InitializeForAdd();
        }

        // Конструктор для редактирования/восстановления
        public AddEditServiceViewModel(ServiceDTO service)
        {
            _originalService = service;
            _isEditMode = true;
            _isRestoreMode = !service.IsActive;

            InitializeCommands();

            if (_isRestoreMode)
                InitializeForRestore();
            else
                InitializeForEdit();
        }

        private void InitializeCommands()
        {
            SaveCommand = new RelayCommand(Save, CanSave);
            CancelCommand = new RelayCommand(Cancel);
        }

        // Остальные свойства
        public string Title
        {
            get => _title;
            set
            {
                if (_title != value)
                {
                    _title = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Subtitle
        {
            get => _subtitle;
            set
            {
                if (_subtitle != value)
                {
                    _subtitle = value;
                    OnPropertyChanged();
                }
            }
        }

        public string SaveButtonText
        {
            get => _saveButtonText;
            set
            {
                if (_saveButtonText != value)
                {
                    _saveButtonText = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsReadOnly
        {
            get => _isReadOnly;
            set
            {
                if (_isReadOnly != value)
                {
                    _isReadOnly = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Cost
        {
            get => _cost;
            set
            {
                // Проверяем, что вводятся только цифры
                if (IsNumeric(value) || string.IsNullOrEmpty(value))
                {
                    if (_cost != value)
                    {
                        _cost = value;
                        OnPropertyChanged();
                    }
                }
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                if (_description != value)
                {
                    _description = value;
                    OnPropertyChanged();
                }
            }
        }

        private void InitializeForAdd()
        {
            Title = "Добавление услуги";
            Subtitle = "Добавьте новую услугу";
            SaveButtonText = "Добавить услугу";
            IsReadOnly = false;

            // Инициализация пустых полей
            Name = string.Empty;
            Cost = string.Empty;
            Description = string.Empty;
        }

        private void InitializeForEdit()
        {
            Title = "Редактирование услуги";
            Subtitle = "Обновите информацию об услуге";
            SaveButtonText = "Сохранить изменения";
            IsReadOnly = false;

            LoadServiceData();
        }

        private void InitializeForRestore()
        {
            Title = "Восстановление услуги";
            Subtitle = "Восстановите удаленную услугу";
            SaveButtonText = "Восстановить";
            IsReadOnly = true;

            LoadServiceData();
        }

        private void LoadServiceData()
        {
            if (_originalService != null)
            {
                Name = _originalService.Name;
                Cost = _originalService.Cost.ToString();
                Description = _originalService.Description ?? string.Empty;
            }
        }

        private bool CanSave(object parameter)
        {
            return ValidateForm();
        }

        private void Save(object parameter)
        {
            if (!ValidateForm())
                return;

            try
            {
                ResultService = new ServiceDTO
                {
                    Name = Name?.Trim(),
                    Cost = int.Parse(Cost),
                    Description = Description?.Trim()
                };

                if (_isEditMode && _originalService != null)
                {
                    ResultService.Id = _originalService.Id;

                    if (_isRestoreMode)
                    {
                        ResultService.IsActive = true;
                    }
                    else
                    {
                        ResultService.IsActive = _originalService.IsActive;
                    }
                }
                else
                {
                    ResultService.IsActive = true;
                }

                DialogResult = true;
                OnCloseRequested?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception)
            {
                // Ошибка обрабатывается в ValidateForm
                return;
            }
        }

        private void Cancel(object parameter)
        {
            DialogResult = false;
            OnCloseRequested?.Invoke(this, EventArgs.Empty);
        }

        private bool ValidateForm()
        {
            // Для восстановления не требуется проверка полей
            if (_isRestoreMode)
                return true;

            // Проверка названия
            if (string.IsNullOrWhiteSpace(Name))
            {
                
                return false;
            }

            // Проверка стоимости
            if (string.IsNullOrWhiteSpace(Cost) ||
                !int.TryParse(Cost, out int costValue) ||
                costValue <= 0)
            {
                
                return false;
            }

            return true;
        }

        private bool IsNumeric(string text)
        {
            return string.IsNullOrEmpty(text) || int.TryParse(text, out _);
        }

        // События для взаимодействия с View
        public event EventHandler OnCloseRequested;
        public event Action<string> OnValidationError;

        // INotifyPropertyChanged реализация
        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}