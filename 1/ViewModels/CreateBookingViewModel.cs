using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using BLL.DTO;
using BLL.Services;
using _1.Windows;
using _1.ViewModels;

namespace _1.Admin.ViewModels
{
    public class CreateBookingViewModel : INotifyPropertyChanged
    {
        private readonly RoomDTO _selectedRoom;
        private readonly DateTime _arrivalDate;
        private readonly DateTime _departureDate;
        private readonly int _guestsCount;
        private readonly BookingService _bookingService;
        private readonly ClientService _clientService;
        private readonly ServiceService _serviceService;

        private UserDTO _existingClient = null;
        private bool _isExistingClient = false;
        private decimal _currentDiscountPercentage = 0;
        private int _nights;
        private decimal _roomCost;
        private decimal _servicesCost;
        private decimal _totalCost;

        // Свойства для привязки
        public string RoomNumber { get; private set; }
        public string RoomType { get; private set; }
        public string DateRange { get; private set; }
        public string GuestsCount { get; private set; }
        public string RoomCostPerNight { get; private set; }
        public string TotalRoomCost { get; private set; }
        public string TotalServicesCost { get; private set; }
        public string FinalCost { get; private set; }
        public string ClientSearchText { get; set; }
        public string ClientLogin { get; set; }
        public string ClientPhone { get; set; }
        public string ClientPassword { get; set; }
        public string ClientPasswordConfirm { get; set; }

        // Свойства для видимости
        private bool _isClientFound;
        private bool _showNewClientPanel = true;
        private bool _showExistingClientPanel = false;

        public bool IsClientFound
        {
            get => _isClientFound;
            set
            {
                if (_isClientFound != value)
                {
                    _isClientFound = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool ShowNewClientPanel
        {
            get => _showNewClientPanel;
            set
            {
                if (_showNewClientPanel != value)
                {
                    _showNewClientPanel = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool ShowExistingClientPanel
        {
            get => _showExistingClientPanel;
            set
            {
                if (_showExistingClientPanel != value)
                {
                    _showExistingClientPanel = value;
                    OnPropertyChanged();
                }
            }
        }

        public string ClientFoundInfo { get; set; }
        public UserDTO SelectedClient { get; set; }

        // Коллекции
        public ObservableCollection<ServiceDTO> Services { get; } = new ObservableCollection<ServiceDTO>();

        // Команды
        public ICommand SearchClientCommand { get; }
        public ICommand UseExistingClientCommand { get; }
        public ICommand ChangeClientCommand { get; }
        public ICommand ServiceDecreaseCommand { get; }
        public ICommand ServiceIncreaseCommand { get; }
        public ICommand CreateBookingCommand { get; }
        public ICommand CancelCommand { get; }

        public CreateBookingViewModel(RoomDTO room, DateTime arrivalDate, DateTime departureDate, int guestsCount)
        {
            _selectedRoom = room;
            _arrivalDate = arrivalDate;
            _departureDate = departureDate;
            _guestsCount = guestsCount;
            _bookingService = new BookingService();
            _clientService = new ClientService();
            _serviceService = new ServiceService();

            InitializeData();
            SearchClientCommand = new RelayCommand(parameter => SearchClient(parameter));
            UseExistingClientCommand = new RelayCommand(
                parameter => UseExistingClient(parameter),
                parameter => _existingClient != null);
            ChangeClientCommand = new RelayCommand(parameter => ChangeClient(parameter));
            ServiceDecreaseCommand = new RelayCommand<ServiceDTO>(service => DecreaseService(service));
            ServiceIncreaseCommand = new RelayCommand<ServiceDTO>(service => IncreaseService(service));
            CreateBookingCommand = new RelayCommand(
                parameter => CreateBooking(parameter),
                parameter => CanCreateBooking());
            CancelCommand = new RelayCommand(parameter => Cancel(parameter));
        }

       

        private void InitializeData()
        {
            try
            {
                // Рассчитываем количество ночей
                _nights = (_departureDate - _arrivalDate).Days;
                _roomCost = _selectedRoom.Cost * _nights;

                // Заполняем информацию о номере
                RoomNumber = _selectedRoom.Number.ToString();
                RoomType = _selectedRoom.TypeName;
                DateRange = $"{_arrivalDate:dd.MM.yyyy} - {_departureDate:dd.MM.yyyy}";
                GuestsCount = _guestsCount.ToString();
                RoomCostPerNight = $"{_selectedRoom.Cost:N0} руб.";
                TotalRoomCost = $"{_roomCost:N0} руб.";

                OnPropertyChanged(nameof(RoomNumber));
                OnPropertyChanged(nameof(RoomType));
                OnPropertyChanged(nameof(DateRange));
                OnPropertyChanged(nameof(GuestsCount));
                OnPropertyChanged(nameof(RoomCostPerNight));
                OnPropertyChanged(nameof(TotalRoomCost));

                // Загружаем услуги
                LoadServices();
                CalculateTotalCost();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при инициализации данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadServices()
        {
            try
            {
                Services.Clear();

                // Получаем только активные услуги
                var services = _serviceService.GetAvailableServices()
                    .Where(s => s.IsActive)
                    .ToList();

                if (services != null)
                {
                    foreach (var service in services)
                    {
                        var serviceDto = new ServiceDTO
                        {
                            Id = service.Id,
                            Name = service.Name,
                            Cost = service.Cost,
                            Count = 0,
                            IsActive = true
                        };

                        // Рассчитываем стоимость со скидкой
                        serviceDto.DiscountedCost = serviceDto.Cost * (1 - _currentDiscountPercentage / 100);

                        // Подписываемся на изменение количества
                        serviceDto.PropertyChanged += Service_PropertyChanged;

                        Services.Add(serviceDto);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке услуг: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Service_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            // Реагируем на изменение Count, Quantity, DiscountedCost или TotalDiscountedCost
            if (e.PropertyName == nameof(ServiceDTO.Count) ||
                e.PropertyName == nameof(ServiceDTO.Quantity) ||
                e.PropertyName == nameof(ServiceDTO.DiscountedCost) ||
                e.PropertyName == nameof(ServiceDTO.TotalDiscountedCost) ||
                e.PropertyName == nameof(ServiceDTO.TotalCost))
            {
                CalculateTotalCost();
            }
        }

        private void UpdateServicesDiscountedCost()
        {
            foreach (var service in Services)
            {
                service.DiscountedCost = service.Cost * (1 - _currentDiscountPercentage / 100);
            }
            // Принудительно вызываем расчет общей стоимости
            CalculateTotalCost();
        }

        private void SearchClient(object parameter)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ClientSearchText))
                {
                   
                    return;
                }

                // Ищем клиента по ФИО
                _existingClient = _clientService.GetClientByFIO(ClientSearchText);

                if (_existingClient != null)
                {
                    ClientFoundInfo = $"Найден клиент: {_existingClient.FIO}";
                    IsClientFound = true;
                    SelectedClient = _existingClient;

                    OnPropertyChanged(nameof(ClientFoundInfo));
                    OnPropertyChanged(nameof(SelectedClient));
                }
                else
                {
                    MessageBox.Show("Клиент с таким ФИО не найден. Заполните данные для нового клиента.",
                        "Клиент не найден", MessageBoxButton.OK, MessageBoxImage.Information);
                    IsClientFound = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при поиске клиента: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UseExistingClient(object parameter)
        {
            try
            {
                if (_existingClient == null) return;

                // Показываем панель существующего клиента
                ShowNewClientPanel = false;
                ShowExistingClientPanel = true;
                IsClientFound = false;

                _isExistingClient = true;

                // Получаем скидку клиента
                _currentDiscountPercentage = GetDiscountPercentage(_existingClient.Discount);

                // Обновляем стоимость услуг с учетом скидки
                UpdateServicesDiscountedCost();

                MessageBox.Show($"Используется существующий клиент: {_existingClient.FIO}\n" +
                               $"При бронировании будет применена его скидка.",
                               "Клиент выбран",
                               MessageBoxButton.OK,
                               MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ChangeClient(object parameter)
        {
            try
            {
                // Сбрасываем выбранного клиента
                _existingClient = null;
                _isExistingClient = false;
                _currentDiscountPercentage = 0;

                // Показываем панель для нового клиента
                ShowNewClientPanel = true;
                ShowExistingClientPanel = false;
                IsClientFound = false;

                // Сбрасываем поля
                ClientSearchText = string.Empty;
                ClientLogin = string.Empty;
                ClientPhone = string.Empty;
                ClientPassword = string.Empty;
                ClientPasswordConfirm = string.Empty;
                SelectedClient = null;

                OnPropertyChanged(nameof(ClientSearchText));
                OnPropertyChanged(nameof(ClientLogin));
                OnPropertyChanged(nameof(ClientPhone));
                OnPropertyChanged(nameof(ClientPassword));
                OnPropertyChanged(nameof(ClientPasswordConfirm));
                OnPropertyChanged(nameof(SelectedClient));

                // Сбрасываем выбранные услуги
                ResetServices();

                // Обновляем стоимость услуг (без скидки)
                UpdateServicesDiscountedCost();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при смене клиента: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ResetServices()
        {
            foreach (var service in Services)
            {
                service.Count = 0;
            }
        }

        private void DecreaseService(ServiceDTO service)
        {
            try
            {
                if (service != null && service.Count > 0)
                {
                    // Уменьшаем количество
                    service.Count--;

                    // Пересчитываем DiscountedCost с учетом текущей скидки
                    service.DiscountedCost = service.Cost * (1 - _currentDiscountPercentage / 100);

                    // CalculateTotalCost вызовется автоматически через Service_PropertyChanged
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при уменьшении количества услуг: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void IncreaseService(ServiceDTO service)
        {
            try
            {
                if (service != null)
                {
                    // Увеличиваем количество
                    service.Count++;

                    // Пересчитываем DiscountedCost с учетом текущей скидки
                    service.DiscountedCost = service.Cost * (1 - _currentDiscountPercentage / 100);

                    // CalculateTotalCost вызовется автоматически через Service_PropertyChanged
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при увеличении количества услуг: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool CanCreateBooking()
        {
            return ValidateForm();
        }

        private void CreateBooking(object parameter)
        {
            try
            {
                if (!ValidateForm()) return;

                int clientId = 0;
                string clientName = "";

                if (_isExistingClient)
                {
                    // Используем существующего клиента
                    if (_existingClient == null)
                    {
                        MessageBox.Show("Клиент не выбран", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    clientId = _existingClient.Id;
                    clientName = _existingClient.FIO;
                }
                else
                {
                    // Создаем нового клиента
                    if (string.IsNullOrWhiteSpace(ClientSearchText))
                    {
                       
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(ClientLogin))
                    {
                       
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(ClientPassword))
                    {
                       
                        return;
                    }

                    if (ClientPassword != ClientPasswordConfirm)
                    {
                        
                        return;
                    }

                    // Создаем клиента
                    var clientDto = new UserDTO
                    {
                        FIO = ClientSearchText.Trim(),
                        PhoneNumber = ClientPhone?.Trim(),
                        Login = ClientLogin.Trim(),
                        Password = ClientPassword
                    };

                    // Добавляем клиента в базу
                    if (!_clientService.AddClient(clientDto))
                    {
                        MessageBox.Show("Не удалось создать клиента. Возможно, логин уже занят.", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    // Получаем ID созданного клиента
                    var createdClient = _clientService.GetClientByLogin(clientDto.Login);

                    if (createdClient == null)
                    {
                        MessageBox.Show("Не удалось найти созданного клиента", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    clientId = createdClient.Id;
                    clientName = createdClient.FIO;
                }

                // Собираем выбранные услуги
                var selectedServices = new Dictionary<int, int>();
                bool hasServices = false;

                foreach (var service in Services.Where(s => s.Count > 0))
                {
                    selectedServices.Add(service.Id, service.Count);
                    hasServices = true;
                }

                // Создаем бронирование
                var booking = _bookingService.CreateBooking(
                    clientId,
                    _selectedRoom.Id,
                    _arrivalDate,
                    _departureDate,
                    selectedServices);

                if (booking == null)
                {
                    MessageBox.Show("Не удалось создать бронирование", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Собираем информацию для отображения в окне подтверждения
                var servicesInfo = new Dictionary<string, (int Quantity, decimal Cost)>();

                foreach (var service in Services.Where(s => s.Count > 0))
                {
                    servicesInfo.Add(service.Name, (service.Count, service.TotalDiscountedCost));
                }

                // Формируем информацию о скидке
                string discountInfo = null;
                if (_currentDiscountPercentage > 0)
                {
                    discountInfo = $"{_currentDiscountPercentage}%";
                }

                // Открываем окно подтверждения
                var confirmationWindow = new ConfirmationWindow();
                confirmationWindow.SetBookingInfo(
                    bookingId: booking.Id,
                    roomNumber: _selectedRoom.Number.ToString(),
                    period: $"{_arrivalDate:dd.MM.yyyy} - {_departureDate:dd.MM.yyyy}",
                    guests: _guestsCount,
                    totalAmount: booking.FinalCost,
                    discountInfo: discountInfo,
                    services: servicesInfo.Count > 0 ? servicesInfo : null
                );

                confirmationWindow.ShowDialog();

                OnCloseRequested?.Invoke(this, true);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании бронирования: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel(object parameter)
        {
            OnCloseRequested?.Invoke(this, false);
        }

        private void CalculateTotalCost()
        {
            try
            {
                // Стоимость услуг (со скидкой)
                _servicesCost = 0;
                decimal servicesBaseCost = 0;

                foreach (var service in Services.Where(s => s.Count > 0))
                {
                    _servicesCost += service.TotalDiscountedCost;
                    servicesBaseCost += service.TotalCost;
                }

                TotalServicesCost = $"{_servicesCost:N0} руб.";

                // Итоговая стоимость
                _totalCost = _roomCost + _servicesCost;
                var totalBaseCost = _roomCost + servicesBaseCost;

                // Если есть скидка, показываем экономию
                if (_currentDiscountPercentage > 0)
                {
                    decimal discountAmount = totalBaseCost - _totalCost;
                    FinalCost = $"{_totalCost:N0} руб. (скидка {_currentDiscountPercentage}%, экономия {discountAmount:N0} руб.)";
                }
                else
                {
                    FinalCost = $"{_totalCost:N0} руб.";
                }

                OnPropertyChanged(nameof(TotalServicesCost));
                OnPropertyChanged(nameof(FinalCost));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при расчете стоимости: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private decimal GetDiscountPercentage(string discountText)
        {
            if (string.IsNullOrEmpty(discountText))
                return 0;

            try
            {
                // Пытаемся извлечь число из строки скидки
                var match = System.Text.RegularExpressions.Regex.Match(discountText, @"(\d+)%");
                if (match.Success)
                {
                    if (decimal.TryParse(match.Groups[1].Value, out decimal percent))
                    {
                        return percent;
                    }
                }

                // Если не нашли в формате "X%", пробуем другие форматы
                if (decimal.TryParse(discountText, out decimal directPercent))
                {
                    return directPercent;
                }

                // Проверяем названия скидок
                if (discountText.Contains("Серебряный") || discountText.Contains("серебряный"))
                    return 5;
                if (discountText.Contains("Золотой") || discountText.Contains("золотой"))
                    return 10;
                if (discountText.Contains("Платиновый") || discountText.Contains("платиновый"))
                    return 15;

                return 0;
            }
            catch
            {
                return 0;
            }
        }

        private bool ValidateForm()
        {
            // Базовая валидация
            if (_isExistingClient && _existingClient == null)
            {
                MessageBox.Show("Выберите клиента", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!_isExistingClient)
            {
                if (string.IsNullOrWhiteSpace(ClientSearchText))
                {
                  
                    return false;
                }

                if (string.IsNullOrWhiteSpace(ClientLogin))
                {
                   
                    return false;
                }

                if (string.IsNullOrWhiteSpace(ClientPassword))
                {
                    
                    return false;
                }

                if (ClientPassword != ClientPasswordConfirm)
                {
                    
                    return false;
                }
            }

            return true;
        }

        // Событие для закрытия окна
        public event Action<CreateBookingViewModel, bool> OnCloseRequested;

        // INotifyPropertyChanged реализация
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}