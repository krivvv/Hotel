// EditBookingViewModel.cs
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using _1.ViewModels;
using BLL.DTO;
using BLL.Services;

namespace _1.Admin.ViewModels
{
    public class EditBookingViewModel2 : INotifyPropertyChanged
    {
        private readonly int _bookingId;
        private readonly BookingService _bookingService;
        private readonly UserService _userService;
        private readonly RoomService _roomService;
        private readonly ServiceService _serviceService;

        private BookingDTO _booking;
        private UserDTO _client;
        private decimal _clientDiscount;
        private decimal _baseRoomCost;
        private decimal _baseServicesCost;
        private decimal _totalBaseCost;
        private decimal _finalCost;
        private bool _isDiscountVisible;
        private string _roomInfo;
        private string _status;
        private string _dateRange;
        private string _guestInfo;
        private string _floor;
        private string _roomType;
        private string _clientName;
        private string _phone;
        private string _roomCostText;
        private string _servicesCostText;
        private string _discountText;
        private string _discountLabelText;
        private string _discountAmountText;
        private string _totalCostText;

        public EditBookingViewModel2(int bookingId)
        {
            _bookingId = bookingId;
            _bookingService = new BookingService();
            _userService = new UserService();
            _roomService = new RoomService();
            _serviceService = new ServiceService();

            Services = new ObservableCollection<ServiceDTO>();

            SaveCommand = new RelayCommand(ExecuteSave);
            CancelCommand = new RelayCommand(ExecuteCancel);
            IncreaseServiceCommand = new RelayCommand<ServiceDTO>(ExecuteIncreaseService);
            DecreaseServiceCommand = new RelayCommand<ServiceDTO>(ExecuteDecreaseService);

            LoadBookingData();
        }

        #region Properties

        public ObservableCollection<ServiceDTO> Services { get; }

        public string RoomInfo
        {
            get => _roomInfo;
            set => SetProperty(ref _roomInfo, value);
        }

        public string Status
        {
            get => _status;
            set => SetProperty(ref _status, value);
        }

        public string DateRange
        {
            get => _dateRange;
            set => SetProperty(ref _dateRange, value);
        }

        public string GuestInfo
        {
            get => _guestInfo;
            set => SetProperty(ref _guestInfo, value);
        }

        public string Floor
        {
            get => _floor;
            set => SetProperty(ref _floor, value);
        }

        public string RoomType
        {
            get => _roomType;
            set => SetProperty(ref _roomType, value);
        }

        public string ClientName
        {
            get => _clientName;
            set => SetProperty(ref _clientName, value);
        }

        public string Phone
        {
            get => _phone;
            set => SetProperty(ref _phone, value);
        }

        public bool IsDiscountVisible
        {
            get => _isDiscountVisible;
            set => SetProperty(ref _isDiscountVisible, value);
        }

        public string DiscountText
        {
            get => _discountText;
            set => SetProperty(ref _discountText, value);
        }

        public string RoomCostText
        {
            get => _roomCostText;
            set => SetProperty(ref _roomCostText, value);
        }

        public string ServicesCostText
        {
            get => _servicesCostText;
            set => SetProperty(ref _servicesCostText, value);
        }

        public string DiscountLabelText
        {
            get => _discountLabelText;
            set => SetProperty(ref _discountLabelText, value);
        }

        public string DiscountAmountText
        {
            get => _discountAmountText;
            set => SetProperty(ref _discountAmountText, value);
        }

        public string TotalCostText
        {
            get => _totalCostText;
            set => SetProperty(ref _totalCostText, value);
        }

        public decimal ClientDiscount => _clientDiscount;

        #endregion

        #region Commands

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand IncreaseServiceCommand { get; }
        public ICommand DecreaseServiceCommand { get; }

        #endregion

        #region Command Methods

        //private void ExecuteSave(object parameter)
        //{
        //    try
        //    {
        //        // Подготовка словаря услуг
        //        Dictionary<int, int> services = new Dictionary<int, int>();
        //        foreach (var service in Services)
        //        {
        //            if (service.Count > 0)
        //            {
        //                services[service.Id] = service.Count;
        //            }
        //        }

        //        // Обновление услуг в бронировании
        //        bool servicesUpdated = _serviceService.UpdateBookingServices(_bookingId, services);

        //        if (servicesUpdated)
        //        {
        //            // Пересчет общей стоимости с учетом скидки
        //            bool costUpdated = _bookingService.RecalculateBookingTotal(_bookingId, _clientDiscount);

        //            if (costUpdated)
        //            {
        //                MessageBox.Show("Изменения сохранены успешно!", "Успех",
        //                    MessageBoxButton.OK, MessageBoxImage.Information);

        //                // Возвращаем успешный результат через событие
        //                OnSaveCompleted?.Invoke(this, EventArgs.Empty);
        //            }
        //            else
        //            {
        //                MessageBox.Show("Не удалось пересчитать стоимость", "Ошибка",
        //                    MessageBoxButton.OK, MessageBoxImage.Error);
        //            }
        //        }
        //        else
        //        {
        //            MessageBox.Show("Не удалось обновить услуги", "Ошибка",
        //                MessageBoxButton.OK, MessageBoxImage.Error);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
        //            MessageBoxButton.OK, MessageBoxImage.Error);
        //    }
        //}
        private void ExecuteSave(object parameter)
        {
            try
            {
                // Подготовка словаря услуг
                Dictionary<int, int> services = new Dictionary<int, int>();
                foreach (var service in Services)
                {
                    if (service.Count > 0)
                    {
                        services[service.Id] = service.Count;
                    }
                }

                // Обновление услуг в бронировании
                bool servicesUpdated = _serviceService.UpdateBookingServices(_bookingId, services);

                if (servicesUpdated)
                {
                    // ПЕРЕСЧЕТ общей стоимости
                    decimal totalBaseCost = _baseRoomCost + _baseServicesCost;
                    decimal finalCost = totalBaseCost * (1 - _clientDiscount / 100);

                    // Сохраняем новую стоимость в БД
                    bool costUpdated = _bookingService.UpdateBookingTotalCost(_bookingId, finalCost);

                    if (costUpdated)
                    {
                        MessageBox.Show("Изменения сохранены успешно!", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);

                        // Возвращаем успешный результат через событие
                        OnSaveCompleted?.Invoke(this, EventArgs.Empty);

                        // Закрываем окно
                        if (parameter is Window window)
                        {
                            window.DialogResult = true;
                            window.Close();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Не удалось сохранить стоимость", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Не удалось обновить услуги", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExecuteCancel(object parameter)
        {
            var result = MessageBox.Show("Все несохраненные изменения будут потеряны. Продолжить?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                OnCancelRequested?.Invoke(this, EventArgs.Empty);
            }
        }
        private void ExecuteIncreaseService(ServiceDTO service)
        {
            if (service != null)
            {
                // Проверяем через IsActive (если false - услуга удалена)
                if (!service.IsActive)
                {
                    MessageBox.Show("Эта услуга больше не доступна. Увеличение количества невозможно.",
                        "Услуга удалена",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                service.Count++;
                CalculateCosts();
            }
        }

        private void ExecuteDecreaseService(ServiceDTO service)
        {
            if (service != null)
            {
                // Проверяем, что количество больше 0
                if (service.Count <= 0)
                    return;

                service.Count--;
                CalculateCosts();

                // Если это удаленная услуга и количество стало 0
                if (!service.IsActive && service.Count == 0)
                {
                    MessageBox.Show("Удаленная услуга убрана из бронирования.",
                        "Информация",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
            }
        }
        //private void ExecuteIncreaseService(ServiceDTO service)
        //{
        //    if (service != null && service.IsActive)
        //    {
        //        service.Count++;
        //        CalculateCosts(); // Только пересчет стоимости
        //    }
        //}

        //private void ExecuteDecreaseService(ServiceDTO service)
        //{
        //    if (service != null && service.Count > 0 && service.IsActive)
        //    {
        //        service.Count--;
        //        CalculateCosts(); // Только пересчет стоимости
        //    }
        //}

        //private void ExecuteIncreaseService(ServiceDTO service)
        //{
        //    if (service != null)
        //    {
        //        service.Count++;
        //        OnPropertyChanged(nameof(Services));
        //        CalculateCosts();
        //    }
        //}

        //private void ExecuteDecreaseService(ServiceDTO service)
        //{
        //    if (service != null && service.Count > 0)
        //    {
        //        service.Count--;
        //        OnPropertyChanged(nameof(Services));
        //        CalculateCosts();
        //    }
        //}

        #endregion

        #region Helper Methods

        private void LoadBookingData()
        {
            try
            {
                // Загрузка информации о бронировании
                _booking = _bookingService.GetBookingById(_bookingId);

                if (_booking == null)
                {
                    MessageBox.Show("Бронирование не найдено");
                    OnCancelRequested?.Invoke(this, EventArgs.Empty);
                    return;
                }

                // Загрузка информации о клиенте
                _client = _userService.GetUserById(_booking.UserId);

                if (_client == null)
                {
                    MessageBox.Show("Клиент не найден");
                    OnCancelRequested?.Invoke(this, EventArgs.Empty);
                    return;
                }

                // Загрузка скидки клиента
                _clientDiscount = _userService.GetCurrentDiscountPercentage(_booking.UserId);

                // Загрузка услуг
                var bookingServices = _serviceService.GetBookingServices(_bookingId);
                var availableServices = _serviceService.GetAvailableServices();

                // Инициализация интерфейса
                InitializeUI(bookingServices, availableServices);

                // Расчет стоимости
                CalculateCosts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
                OnCancelRequested?.Invoke(this, EventArgs.Empty);
            }
        }

        private void InitializeUI(List<ServiceDTO> bookingServices, List<ServiceDTO> availableServices)
        {
            try
            {
                // Отображение информации о бронировании
                RoomInfo = $"Номер {_booking.RoomNumber}";
                Status = _booking.StatusName;
                DateRange = $"{_booking.ArrivalDate:dd.MM.yyyy} - {_booking.DepartureDate:dd.MM.yyyy}";

                // Загрузка информации о номере
                var room = _roomService.GetRoomById(_booking.RoomId);

                // Информация о гостях и номере
                GuestInfo = room?.Capacity ?? "Не указано";
                Floor = _booking.Floor?.ToString() ?? "Не указано";
                RoomType = _booking.RoomType ?? "Не указано";

                // Информация о клиенте
                ClientName = _client?.FIO ?? "Неизвестно";
                Phone = _client?.PhoneNumber ?? "Не указан";

                // Отображение скидки
                if (_clientDiscount > 0)
                {
                    DiscountText = $"Скидка клиента: {_clientDiscount}%";
                    IsDiscountVisible = true;
                    DiscountLabelText = $"Скидка ({_clientDiscount}%):";
                }
                else
                {
                    IsDiscountVisible = false;
                    DiscountLabelText = "Скидка (0%):";
                }
                //// Загружаем ВСЕ услуги, включая удаленные
                var allServices = _serviceService.GetAllServices();
                Services.Clear();

                // Сначала добавляем услуги из текущего бронирования
                foreach (var bookingService in bookingServices)
                {
                    var serviceCopy = new ServiceDTO
                    {
                        Id = bookingService.Id,
                        Name = bookingService.Name,
                        Cost = bookingService.Cost,
                        Count = bookingService.Count
                    };

                    // Проверяем, активна ли услуга сейчас
                    var activeService = availableServices.FirstOrDefault(s => s.Id == bookingService.Id);

                    if (activeService == null || !activeService.IsActive)
                    {
                        // Услуга удалена или недоступна
                        serviceCopy.Name = $"{bookingService.Name} (Удалена)";
                        serviceCopy.IsActive = false;
                        serviceCopy.DiscountedCost = bookingService.Cost * (1 - _clientDiscount / 100);
                    }
                    else
                    {
                        // Услуга доступна
                        serviceCopy.IsActive = true;
                        serviceCopy.DiscountedCost = bookingService.Cost * (1 - _clientDiscount / 100);
                    }

                    Services.Add(serviceCopy);
                }

                // Затем добавляем доступные услуги, которых нет в бронировании
                foreach (var availableService in availableServices.Where(s => s.IsActive))
                {
                    if (!Services.Any(s => s.Id == availableService.Id))
                    {
                        var serviceCopy = new ServiceDTO
                        {
                            Id = availableService.Id,
                            Name = availableService.Name,
                            Cost = availableService.Cost,
                            Count = 0,
                            IsActive = true,
                            DiscountedCost = availableService.Cost * (1 - _clientDiscount / 100)
                        };

                        Services.Add(serviceCopy);
                    }
                }
                //Services.Clear();
                //// Сначала добавляем услуги из текущего бронирования (даже если они удалены)
                //foreach (var bookingService in bookingServices)
                //{
                //    // Найти полную информацию об услуге
                //    var serviceInfo = allServices.FirstOrDefault(s => s.Id == bookingService.Id);
                //    var serviceCopy = new ServiceDTO
                //    {
                //        Id = bookingService.Id,
                //        Name = bookingService.Name,
                //        Cost = bookingService.Cost,
                //        Count = bookingService.Count
                //    };
                //    if (serviceInfo != null)
                //    {
                //        // Если услуга удалена, добавляем пометку
                //        if (!serviceInfo.IsActive)
                //        {
                //            serviceCopy.Name = $"{bookingService.Name} (Удалена)";
                //            serviceCopy.IsActive = false; // Помечаем как неактивную
                //        }
                //        else
                //        {
                //            serviceCopy.IsActive = true;
                //        }

                //        // Рассчитать стоимость со скидкой
                //        serviceCopy.DiscountedCost = bookingService.Cost * (1 - _clientDiscount / 100);
                //    }
                //    else
                //    {
                //        // Если не нашли в списке всех услуг, возможно она была полностью удалена
                //        serviceCopy.Name = $"{bookingService.Name} (Удалена)";
                //        serviceCopy.IsActive = false;
                //        serviceCopy.DiscountedCost = bookingService.Cost * (1 - _clientDiscount / 100);
                //    }

                //    Services.Add(serviceCopy);
                //}

                //// Затем добавляем доступные услуги, которых нет в бронировании
                //foreach (var availableService in availableServices)
                //{
                //    // Проверяем, нет ли уже этой услуги в списке
                //    if (!Services.Any(s => s.Id == availableService.Id))
                //    {
                //        var serviceCopy = new ServiceDTO
                //        {
                //            Id = availableService.Id,
                //            Name = availableService.Name,
                //            Cost = availableService.Cost,
                //            Count = 0,
                //            IsActive = true, // Все доступные услуги активны
                //            DiscountedCost = availableService.Cost * (1 - _clientDiscount / 100)
                //        };

                //        Services.Add(serviceCopy);
                //    }
                //}
                //// Подготовка списка услуг
                //Services.Clear();
                //foreach (var service in availableServices)
                //{
                //    var serviceCopy = new ServiceDTO
                //    {
                //        Id = service.Id,
                //        Name = service.Name,
                //        Cost = service.Cost,
                //        IsActive = service.IsActive
                //    };

                //    // Найти количество услуги в текущем бронировании
                //    var bookingService = bookingServices.FirstOrDefault(s => s.Id == service.Id);
                //    serviceCopy.Count = bookingService?.Count ?? 0;

                //    // Рассчитать стоимость со скидкой
                //    serviceCopy.DiscountedCost = service.Cost * (1 - _clientDiscount / 100);

                //    Services.Add(serviceCopy);
                //}

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации UI: {ex.Message}");
            }
        }

        private void CalculateCosts()
        {
            try
            {
                // Расчет стоимости номера
                var room = _roomService.GetRoomById(_booking.RoomId);
                var nights = (_booking.DepartureDate - _booking.ArrivalDate).Days;

                if (room != null && nights > 0)
                {
                    _baseRoomCost = room.Cost * nights;
                }
                else
                {
                    _baseRoomCost = 0;
                }

                // Расчет стоимости услуг
                _baseServicesCost = Services.Sum(service => service.Cost * service.Count);
                _totalBaseCost = _baseRoomCost + _baseServicesCost;
                _finalCost = _totalBaseCost * (1 - _clientDiscount / 100);

                // Обновление UI
                RoomCostText = $"{_baseRoomCost:N0} ₽";
                ServicesCostText = $"{_baseServicesCost:N0} ₽";
                TotalCostText = $"{_finalCost:N0} ₽";

                // Расчет и отображение скидки
                if (_clientDiscount > 0)
                {
                    var discountAmount = _totalBaseCost - _finalCost;
                    DiscountAmountText = $"-{discountAmount:N0} ₽";
                }
                else
                {
                    DiscountAmountText = "0 ₽";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка расчета стоимости: {ex.Message}");
                MessageBox.Show($"Ошибка расчета стоимости: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        #region Events

        public event EventHandler OnSaveCompleted;
        public event EventHandler OnCancelRequested;

        #endregion

        #region INotifyPropertyChanged Implementation

        public event PropertyChangedEventHandler PropertyChanged;

        private void SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (!EqualityComparer<T>.Default.Equals(field, value))
            {
                field = value;
                OnPropertyChanged(propertyName);
            }
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion
    }
}