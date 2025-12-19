using BLL.DTO;
using BLL.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace _1.ViewModels
{
    public class EditBookingViewModel : INotifyPropertyChanged
    {
        private readonly int _bookingId;
        private readonly BookingService _bookingService;
        private readonly RoomService _roomService;
        private readonly ServiceService _serviceService;
        private readonly UserService _userService;

        private BookingDTO _booking;
        private decimal _userDiscountPercentage;
        private decimal _roomBaseCost;
        private decimal _totalCost;

        public event PropertyChangedEventHandler PropertyChanged;

        public EditBookingViewModel(int bookingId, BookingService bookingService,
                                   RoomService roomService, ServiceService serviceService,
                                   UserService userService)
        {
            _bookingId = bookingId;
            _bookingService = bookingService;
            _roomService = roomService;
            _serviceService = serviceService;
            _userService = userService;

            // Инициализация команд
            SaveCommand = new RelayCommand(SaveChanges);
            CancelCommand = new RelayCommand(Cancel);
            IncreaseServiceCommand = new RelayCommand<ServiceDTO>(IncreaseService);
            DecreaseServiceCommand = new RelayCommand<ServiceDTO>(DecreaseService);

            // Инициализация коллекций
            Services = new ObservableCollection<ServiceDTO>();

            // Загрузка данных
            LoadBookingData();
        }

        #region Свойства

        public BookingDTO Booking
        {
            get => _booking;
            private set
            {
                _booking = value;
                OnPropertyChanged(nameof(Booking));
                OnPropertyChanged(nameof(DiscountText));
                OnPropertyChanged(nameof(RoomInfoText));
                OnPropertyChanged(nameof(DateRangeText));
                OnPropertyChanged(nameof(GuestInfoText));
                OnPropertyChanged(nameof(StatusText));
            }
        }

        public ObservableCollection<ServiceDTO> Services { get; }

        public string DiscountText => _userDiscountPercentage > 0 ? $"{_userDiscountPercentage}% скидка" : "Без скидки";

        public string RoomInfoText => Booking != null ? $"{Booking.ComfortLevel} - Номер {Booking.RoomNumber}" : "";

        public string DateRangeText => Booking != null ? $"{Booking.ArrivalDate:dd.MM.yyyy} - {Booking.DepartureDate:dd.MM.yyyy}" : "";

        public string GuestInfoText => Booking?.Capacity ?? "Неизвестно";

        public string StatusText => Booking?.StatusName ?? "";

        public decimal RoomCost => _roomBaseCost * (1 - _userDiscountPercentage / 100);

        public string RoomCostText => $"{RoomCost:N0} руб.";

        public decimal ServicesCost => Services.Sum(s => s.TotalDiscountedCost);

        public string ServicesCostText => $"{ServicesCost:N0} руб.";

        public decimal TotalCost
        {
            get => _totalCost;
            private set
            {
                _totalCost = value;
                OnPropertyChanged(nameof(TotalCost));
                OnPropertyChanged(nameof(TotalCostText));
                OnPropertyChanged(nameof(SavingsText));
                OnPropertyChanged(nameof(IsSavingsVisible));
            }
        }

        public string TotalCostText => $"{TotalCost:N0} руб.";

        public decimal SavingsAmount
        {
            get
            {
                if (_userDiscountPercentage <= 0) return 0;
                var servicesCostWithoutDiscount = Services.Sum(s => s.TotalCost);
                return (_roomBaseCost + servicesCostWithoutDiscount) - TotalCost;
            }
        }

        public string SavingsText => $"Экономия от скидки: {SavingsAmount:N0} руб.";

        public bool IsSavingsVisible => _userDiscountPercentage > 0;

        #endregion

        #region Команды

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand IncreaseServiceCommand { get; }
        public ICommand DecreaseServiceCommand { get; }

        #endregion

        #region Методы

        private void LoadBookingData()
        {
            try
            {
                // Загружаем данные бронирования
                Booking = _bookingService.GetBookingById(_bookingId);

                if (Booking == null)
                {
                    ShowError("Бронирование не найдено");
                    CloseWindow();
                    return;
                }

                // Получаем скидку пользователя
                _userDiscountPercentage = _userService.GetCurrentDiscountPercentage(Booking.UserId);

                // Рассчитываем базовую стоимость номера
                CalculateRoomBaseCost();

                // Загружаем услуги
                LoadServices();

                // Обновляем стоимости
                UpdateCosts();
            }
            catch (Exception ex)
            {
                ShowError("Ошибка при загрузке данных", ex.Message);
            }
        }

        private void CalculateRoomBaseCost()
        {
            if (Booking == null) return;

            var nights = (Booking.DepartureDate - Booking.ArrivalDate).Days;
            var room = _roomService.GetRoomById(Booking.RoomId);

            if (room != null)
            {
                _roomBaseCost = room.Cost * nights;
            }
            else
            {
                _roomBaseCost = (decimal)Booking.FinalCost / (1 - _userDiscountPercentage / 100);
            }

            OnPropertyChanged(nameof(RoomCost));
            OnPropertyChanged(nameof(RoomCostText));
        }

        private void LoadServices()
        {
            try
            {
                // 1. Получаем ВСЕ доступные услуги
                var allServices = _serviceService.GetAllServices();

                // 2. Получаем услуги, уже добавленные в бронирование
                var bookingServices = _serviceService.GetBookingServices(_bookingId);

                Services.Clear();

                // 3. Добавляем активные услуги
                foreach (var service in allServices.Where(s => s.IsActive))
                {
                    var serviceCopy = new ServiceDTO
                    {
                        Id = service.Id,
                        Name = service.Name,
                        Cost = service.Cost,
                        IsActive = service.IsActive,
                        Quantity = 0 // Используем Quantity вместо Count
                    };

                    // Если услуга уже есть в бронировании, устанавливаем ее количество
                    var existingService = bookingServices.FirstOrDefault(s => s.Id == service.Id);
                    if (existingService != null)
                    {
                        serviceCopy.Quantity = existingService.Quantity; // Используем Quantity
                    }

                    // Рассчитываем стоимость со скидкой
                    serviceCopy.DiscountedCost = serviceCopy.Cost * (1 - _userDiscountPercentage / 100);
                    Services.Add(serviceCopy);
                }

                // 4. Добавляем неактивные услуги, которые уже есть в бронировании
                foreach (var bookingService in bookingServices)
                {
                    var inactiveService = allServices.FirstOrDefault(s => s.Id == bookingService.Id && !s.IsActive);
                    if (inactiveService != null && !Services.Any(s => s.Id == bookingService.Id))
                    {
                        var serviceCopy = new ServiceDTO
                        {
                            Id = inactiveService.Id,
                            Name = $"{inactiveService.Name} (недоступно)",
                            Cost = inactiveService.Cost,
                            IsActive = false,
                            Quantity = bookingService.Quantity // Используем Quantity
                        };

                        serviceCopy.DiscountedCost = serviceCopy.Cost * (1 - _userDiscountPercentage / 100);
                        Services.Add(serviceCopy);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("Ошибка при загрузке услуг", ex.Message);
            }
        }

        // Метод для обновления стоимости
        private void UpdateCosts()
        {
            // Стоимость номера со скидкой
            var discountedRoomCost = _roomBaseCost * (1 - _userDiscountPercentage / 100);

            // Стоимость услуг со скидкой
            var discountedServicesCost = Services.Sum(s =>
                s.Cost * s.Quantity * (1 - _userDiscountPercentage / 100));

            // ИТОГОВАЯ СТОИМОСТЬ, КОТОРАЯ ПОЙДЕТ В БАЗУ ДАННЫХ
            TotalCost = discountedRoomCost + discountedServicesCost;
        }


        private void IncreaseService(ServiceDTO service)
        {
            if (service == null || !service.IsActive) return;

            service.Quantity++;
            OnPropertyChanged(nameof(ServicesCost));
            OnPropertyChanged(nameof(ServicesCostText));
            UpdateCosts(); // ВАЖНО: пересчитываем общую стоимость
        }

        private void DecreaseService(ServiceDTO service)
        {
            if (service == null || service.Quantity <= 0 || !service.IsActive) return;

            service.Quantity--;
            OnPropertyChanged(nameof(ServicesCost));
            OnPropertyChanged(nameof(ServicesCostText));
            UpdateCosts(); // ВАЖНО: пересчитываем общую стоимость
        }

        private void SaveChanges()
        {
            try
            {
                // 1. Собираем услуги для обновления
                var servicesToUpdate = new Dictionary<int, int>();

                foreach (var service in Services)
                {
                    if (service.Quantity > 0)
                    {
                        servicesToUpdate[service.Id] = service.Quantity;
                    }
                    else
                    {
                        servicesToUpdate[service.Id] = 0;
                    }
                }

                // 2. Обновляем услуги в бронировании
                if (_serviceService.UpdateBookingServices(_bookingId, servicesToUpdate))
                {
                    // 3. СОХРАНЯЕМ TOTALCOST ИЗ ОКНА РЕДАКТИРОВАНИЯ В БАЗУ ДАННЫХ
                    // Это значение уже рассчитано в свойстве TotalCost
                    var success = _bookingService.UpdateBookingTotalCost(_bookingId, TotalCost);

                    if (success)
                    {
                        ShowInformation("Изменения сохранены успешно!", "Успех");

                        // Отправляем уведомление об обновлении бронирования
                        EventAggregator.PublishBookingUpdated(_bookingId);

                        CloseWindow(true);
                    }
                    else
                    {
                        ShowError("Ошибка при сохранении общей стоимости");
                    }
                }
                else
                {
                    ShowError("Ошибка при сохранении изменений услуг");
                }
            }
            catch (Exception ex)
            {
                ShowError("Ошибка при сохранении изменений", ex.Message);
            }
        }
        private void Cancel()
        {
            CloseWindow(false);
        }

        private void CloseWindow(bool? dialogResult = null)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                var window = Application.Current.Windows.OfType<Window>()
                    .FirstOrDefault(w => w.DataContext == this);
                if (window != null)
                {
                    window.DialogResult = dialogResult;
                    window.Close();
                }
            });
        }

        #endregion

        #region Вспомогательные методы

        private void ShowInformation(string message, string caption = "Информация")
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                MessageBox.Show(message, caption, MessageBoxButton.OK, MessageBoxImage.Information);
            });
        }

        private void ShowError(string message, string details = null)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                var fullMessage = details != null ? $"{message}: {details}" : message;
                MessageBox.Show(fullMessage, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            });
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion
    }
}