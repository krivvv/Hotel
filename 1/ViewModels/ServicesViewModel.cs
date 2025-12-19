using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using BLL.DTO;
using BLL.Services;

using _1.ViewModels;

namespace _1.Admin.ViewModels
{
    public class ServicesViewModel : INotifyPropertyChanged
    {
        private readonly ServiceService _serviceService;
        private readonly UserDTO _currentUser; // Добавляем поле для пользователя
        private string _searchText = "Поиск по названию";
        private string _selectedStatusFilter = "all";
        private ServiceDTO _selectedService;

        public ObservableCollection<ServiceDTO> Services { get; } = new ObservableCollection<ServiceDTO>();
        public ObservableCollection<ServiceDTO> FilteredServices { get; } = new ObservableCollection<ServiceDTO>();

        // Статистика
        private string _totalServices = "0";
        private string _activeServices = "0";
        private string _averageCost = "0 ₽";

        public string TotalServices
        {
            get => _totalServices;
            private set
            {
                if (_totalServices != value)
                {
                    _totalServices = value;
                    OnPropertyChanged(nameof(TotalServices));
                }
            }
        }

        public string ActiveServices
        {
            get => _activeServices;
            private set
            {
                if (_activeServices != value)
                {
                    _activeServices = value;
                    OnPropertyChanged(nameof(ActiveServices));
                }
            }
        }

        public string AverageCost
        {
            get => _averageCost;
            private set
            {
                if (_averageCost != value)
                {
                    _averageCost = value;
                    OnPropertyChanged(nameof(AverageCost));
                }
            }
        }

        // Свойства для фильтрации
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (_searchText != value)
                {
                    _searchText = value;
                    OnPropertyChanged(nameof(SearchText));
                    ApplyFilter();
                }
            }
        }

        public string SelectedStatusFilter
        {
            get => _selectedStatusFilter;
            set
            {
                if (_selectedStatusFilter != value)
                {
                    _selectedStatusFilter = value;
                    OnPropertyChanged(nameof(SelectedStatusFilter));
                    ApplyFilter();
                }
            }
        }

        public ServiceDTO SelectedService
        {
            get => _selectedService;
            set
            {
                _selectedService = value;
                OnPropertyChanged(nameof(SelectedService));
            }
        }

        // Команды
        public ICommand LoadServicesCommand { get; }
        public ICommand AddServiceCommand { get; }
        public ICommand EditServiceCommand { get; }
        public ICommand DeleteServiceCommand { get; }
        public ICommand RestoreServiceCommand { get; }
        public ICommand ClearSearchCommand { get; }

        // Конструктор с параметром UserDTO
        public ServicesViewModel(UserDTO currentUser)
        {
            _currentUser = currentUser; // Сохраняем пользователя
            _serviceService = new ServiceService();

            // Инициализация команд
            LoadServicesCommand = new RelayCommand(LoadServices);
            AddServiceCommand = new RelayCommand(AddService);
            EditServiceCommand = new RelayCommand(EditService, CanEditOrDelete);
            DeleteServiceCommand = new RelayCommand(DeleteService, CanEditOrDelete);
            RestoreServiceCommand = new RelayCommand(RestoreService, CanEditOrDelete);
            ClearSearchCommand = new RelayCommand(ClearSearch);
        }

        // Конструктор по умолчанию для обратной совместимости
        public ServicesViewModel() : this(null)
        {
        }

        private bool CanEditOrDelete(object parameter)
        {
            return parameter is ServiceDTO;
        }

        public void LoadServices()
        {
            try
            {
                Services.Clear();
                var services = _serviceService.GetAllServices();

                foreach (var service in services)
                {
                    if (service != null)
                    {
                        Services.Add(service);
                    }
                }

                ApplyFilter();
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки услуг: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyFilter()
        {
            FilteredServices.Clear();

            var search = SearchText?.ToLower() ?? "";
            if (search == "поиск по названию" || string.IsNullOrWhiteSpace(search))
            {
                search = "";
            }

            var filtered = Services.Where(s =>
            {
                if (s == null) return false;

                bool matchesSearch = string.IsNullOrEmpty(search) ||
                                   (s.Name?.ToLower() ?? "").Contains(search);

                bool matchesStatus = SelectedStatusFilter == "all" ||
                                   (SelectedStatusFilter == "active" && s.IsActive) ||
                                   (SelectedStatusFilter == "inactive" && !s.IsActive);

                return matchesSearch && matchesStatus;
            }).ToList();

            foreach (var service in filtered)
            {
                FilteredServices.Add(service);
            }
        }

        private void UpdateStatistics()
        {
            try
            {
                var totalServices = Services.Count;
                var activeServices = Services.Count(s => s.IsActive);

                var activeServicesList = Services.Where(s => s.IsActive).ToList();
                var averageCost = activeServicesList.Any() ?
                    (int)activeServicesList.Average(s => s.Cost) : 0;

                TotalServices = totalServices.ToString();
                ActiveServices = activeServices.ToString();
                AverageCost = $"{averageCost} ₽";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка обновления статистики: {ex.Message}");
            }
        }

        private void AddService(object parameter)
        {
            try
            {
                // Можно использовать _currentUser для проверки прав доступа
                if (_currentUser != null)
                {
                    // Проверка прав пользователя, если нужно
                    // if (!_currentUser.HasPermission("AddService")) { ... }
                }

                var addWindow = new AddEditServiceWindow();
                var result = addWindow.ShowDialog();

                if (result == true && addWindow.ServiceDto != null)
                {
                    if (_serviceService.AddService(addWindow.ServiceDto))
                    {
                        LoadServices();
                        MessageBox.Show("Услуга успешно добавлена!", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Не удалось добавить услугу. Возможно, услуга с таким названием уже существует.",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении услуги: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EditService(object parameter)
        {
            try
            {
                // Проверка прав пользователя, если нужно
                if (_currentUser != null)
                {
                    // if (!_currentUser.HasPermission("EditService")) { ... }
                }

                var service = parameter as ServiceDTO;
                if (service == null) return;

                var editWindow = new AddEditServiceWindow(service);
                var result = editWindow.ShowDialog();

                if (result == true && editWindow.ServiceDto != null)
                {
                    if (service.IsActive)
                    {
                        if (_serviceService.UpdateService(editWindow.ServiceDto))
                        {
                            LoadServices();
                            MessageBox.Show("Услуга успешно обновлена!", "Успех",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        else
                        {
                            MessageBox.Show("Не удалось обновить услугу. Возможно, услуга с таким названием уже существует.",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    else
                    {
                        if (_serviceService.RestoreService(service.Id))
                        {
                            LoadServices();
                            MessageBox.Show("Услуга успешно восстановлена!", "Успех",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        else
                        {
                            MessageBox.Show("Не удалось восстановить услугу.",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteService(object parameter)
        {
            try
            {
                // Проверка прав пользователя, если нужно
                if (_currentUser != null)
                {
                    // if (!_currentUser.HasPermission("DeleteService")) { ... }
                }

                var service = parameter as ServiceDTO;
                if (service == null) return;

                var result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить услугу '{service.Name}'?\n\n" +
                    "Услуга будет помечена как удаленная и скрыта из списка доступных.\n" +
                    "В существующих бронированиях услуга останется, но будет отмечена как недоступная.",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    // Используем новый метод принудительного удаления
                    if (_serviceService.ForceDeleteService(service.Id))
                    {
                        LoadServices();
                        MessageBox.Show("Услуга успешно удалена", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Не удалось удалить услугу.",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении услуги: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        
        private void RestoreService(object parameter)
        {
            try
            {
                // Проверка прав пользователя, если нужно
                if (_currentUser != null)
                {
                    // if (!_currentUser.HasPermission("RestoreService")) { ... }
                }

                var service = parameter as ServiceDTO;
                if (service == null) return;

                var result = MessageBox.Show(
                    $"Вы уверены, что хотите вернуть услугу '{service.Name}'?\n\n" +
                    "Услуга снова станет доступной для бронирования.",
                    "Подтверждение восстановления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    if (_serviceService.RestoreService(service.Id))
                    {
                        LoadServices();
                        MessageBox.Show("Услуга успешно возвращена!", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Не удалось вернуть услугу.",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при возврате услуги: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearSearch(object parameter)
        {
            SearchText = "Поиск по названию";
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}