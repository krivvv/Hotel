using BLL.DTO;
using BLL.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace _1.ViewModels
{
    public class BookingDetailsViewModel : INotifyPropertyChanged
    {
        private readonly int _bookingId;
        private readonly BookingService _bookingService;
        private readonly ServiceService _serviceService;

        private BookingDTO _booking;
        private SolidColorBrush _statusColor;
        private bool _hasServices;
        public int BookingId { get; private set; }

        public event PropertyChangedEventHandler PropertyChanged;

        public BookingDetailsViewModel(int bookingId, BookingService bookingService, ServiceService serviceService)
        {
            _bookingId = bookingId;
            _bookingService = bookingService;
            _serviceService = serviceService;

            // Инициализация команды
            CloseCommand = new RelayCommand(CloseWindow);

            // Инициализация данных
            Services = new ObservableCollection<ServiceDTO>();

            // ПОДПИСКА НА СОБЫТИЕ ОБНОВЛЕНИЯ БРОНИРОВАНИЯ
            EventAggregator.BookingUpdated += OnBookingUpdated;

            LoadBookingDetails();
        }
        // Метод, который будет вызван при обновлении бронирования
        private void OnBookingUpdated(object sender, BookingUpdatedEventArgs e)
        {
            // Если обновилось именно это бронирование или обновилось любое бронирование
            if (e.BookingId == _bookingId || e.BookingId == 0)
            {
                // Обновляем данные в UI потоке
                Application.Current.Dispatcher.Invoke(() =>
                {
                    LoadBookingDetails();
                });
            }
        }
        // ДОБАВЬТЕ метод для отписки от событий при уничтожении ViewModel
        public void Cleanup()
        {
            EventAggregator.BookingUpdated -= OnBookingUpdated;
        }

        #region Свойства

        public BookingDTO Booking
        {
            get => _booking;
            private set
            {
                _booking = value;
                OnPropertyChanged(nameof(Booking));
                OnPropertyChanged(nameof(BookingIdText));
                OnPropertyChanged(nameof(DateRangeText));
                OnPropertyChanged(nameof(NightsCountText));
                OnPropertyChanged(nameof(TotalCostText));
                OnPropertyChanged(nameof(StatusText));
                OnPropertyChanged(nameof(RoomTypeText));
                OnPropertyChanged(nameof(RoomNumberText));
                OnPropertyChanged(nameof(FloorText));
                OnPropertyChanged(nameof(CapacityText));
                OnPropertyChanged(nameof(ComfortText));
            }
        }

        // Свойства для привязки в XAML
        public string BookingIdText => Booking != null ? $"#{Booking.Id}" : "";
        public string StatusText => Booking?.StatusName ?? "Неизвестно";
        public string DateRangeText => Booking != null ? $"{Booking.ArrivalDate:dd.MM.yyyy} - {Booking.DepartureDate:dd.MM.yyyy}" : "";
        public string NightsCountText => Booking != null ? $"{(Booking.DepartureDate - Booking.ArrivalDate).Days} ночей" : "";
        public string TotalCostText => Booking != null ? $"{Booking.FinalCost:N0} руб." : "";
        public string RoomTypeText => Booking?.RoomType ?? "Неизвестно";
        public string RoomNumberText => Booking?.RoomNumber?.ToString() ?? "Неизвестно";
        public string FloorText => Booking?.Floor?.ToString() ?? "Неизвестно";
        public string CapacityText => Booking?.Capacity ?? "Неизвестно";
        public string ComfortText => Booking?.ComfortLevel ?? "Неизвестно";

        
        
        public SolidColorBrush StatusColor
        {
            get => _statusColor;
            private set
            {
                _statusColor = value;
                OnPropertyChanged(nameof(StatusColor));
            }
        }

        public ObservableCollection<ServiceDTO> Services { get; }

        public bool HasServices
        {
            get => _hasServices;
            private set
            {
                _hasServices = value;
                OnPropertyChanged(nameof(HasServices));
                OnPropertyChanged(nameof(NoServicesVisible));
            }
        }

        public bool NoServicesVisible => !HasServices;

        #endregion

        #region Команды

        public ICommand CloseCommand { get; }

        #endregion

        #region Методы

        private void LoadBookingDetails()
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

                // Устанавливаем цвет статуса
                SetStatusColor(Booking.StatusName);

                // Загружаем услуги
                LoadServices();

                // Обновляем отображение стоимости
                OnPropertyChanged(nameof(TotalCostWithServicesText));
            }
            catch (Exception ex)
            {
                ShowError("Ошибка при загрузке деталей бронирования", ex.Message);
            }
        }
        // Общая стоимость (номер + услуги)
        public string TotalCostWithServicesText
        {
            get
            {
                if (Booking == null) return "0 руб.";

                // ВАЖНО: Booking.FinalCost уже должен содержать общую стоимость
                // которая была сохранена из окна редактирования
                return $"{Booking.FinalCost:N0} руб.";
            }
        }
        public string CostBreakdownText
        {
            get
            {
                if (Booking == null) return "";

                var roomCost = Booking.FinalCost - TotalServicesCost;
                var servicesCost = TotalServicesCost;

                return $"Номер: {roomCost:N0} руб. + Услуги: {servicesCost:N0} руб.";
            }
        }
        private void SetStatusColor(string statusName)
        {
            if (statusName == null)
            {
                StatusColor = new SolidColorBrush(Color.FromRgb(149, 165, 166));
                return;
            }

            switch (statusName)
            {
                case "Подтверждено":
                    StatusColor = new SolidColorBrush(Color.FromRgb(39, 174, 96)); // Зеленый
                    break;
                case "Активно":
                    StatusColor = new SolidColorBrush(Color.FromRgb(243, 156, 18)); // ОРАНЖЕВЫЙ
                    break;
                case "Завершено":
                    StatusColor = new SolidColorBrush(Color.FromRgb(149, 165, 166)); // Серый
                    break;
                case "Отменено":
                    StatusColor = new SolidColorBrush(Color.FromRgb(231, 76, 60)); // Красный
                    break;
                default:
                    StatusColor = new SolidColorBrush(Color.FromRgb(149, 165, 166)); // Серый
                    break;
            }
        }

        private void LoadServices()
        {
            try
            {
                var services = _serviceService.GetBookingServices(_bookingId);

                Services.Clear();

                Console.WriteLine($"=== DEBUG: Загрузка услуг для бронирования {_bookingId} ===");
                Console.WriteLine($"Всего услуг получено: {services.Count()}");

                // Используем только Quantity для фильтрации
                var selectedServices = services.Where(s => s.Quantity > 0).ToList();

                Console.WriteLine($"Выбранных услуг (Quantity>0): {selectedServices.Count}");

                foreach (var service in selectedServices)
                {
                    Services.Add(service);
                    Console.WriteLine($"  + Добавлено: {service.Name}, Quantity={service.Quantity}");
                }

                HasServices = Services.Any();
                Console.WriteLine($"HasServices = {HasServices}");

                // Обновляем свойства для отображения информации об услугах
                OnPropertyChanged(nameof(TotalServicesCost));
                OnPropertyChanged(nameof(TotalServicesCostText));
                OnPropertyChanged(nameof(ServicesListText));
                OnPropertyChanged(nameof(ServicesSummaryText));
                OnPropertyChanged(nameof(SelectedServicesCount));

                // Принудительно обновляем ItemsControl
                OnPropertyChanged(nameof(Services));
            }
            catch (Exception ex)
            {
                ShowError("Ошибка при загрузке услуг", ex.Message);
                HasServices = false;
            }
        }
        #region Свойства для услуг

        // Общая стоимость всех выбранных услуг
        public decimal TotalServicesCost => Services.Where(s => s.Quantity > 0).Sum(s => s.Cost * s.Quantity);

        // Текст для отображения общей стоимости услуг
        public string TotalServicesCostText => $"{TotalServicesCost:N0} руб.";

        // Список услуг в текстовном формате
        public string ServicesListText
        {
            get
            {
                var selectedServices = Services.Where(s => s.Quantity > 0).ToList();
                if (!selectedServices.Any())
                    return "Услуги не выбраны";

                var list = new List<string>();
                foreach (var service in selectedServices)
                {
                    var item = $"{service.Name}";
                    if (service.Quantity > 1)
                        item += $" ×{service.Quantity}";
                    item += $" - {service.Cost * service.Quantity:N0} руб.";
                    list.Add(item);
                }
                return string.Join("\n", list);
            }
        }

        // Компактное описание услуг
        public string ServicesSummaryText
        {
            get
            {
                var selectedServices = Services.Where(s => s.Quantity > 0).ToList();
                if (!selectedServices.Any())
                    return "Без дополнительных услуг";

                var count = selectedServices.Count;
                var total = selectedServices.Sum(s => s.Cost * s.Quantity);

                if (count == 1)
                {
                    var service = selectedServices.First();
                    return $"{service.Name} ({service.Quantity} шт.) - {total:N0} руб.";
                }

                return $"{count} услуг на сумму {total:N0} руб.";
            }
        }

        // Количество выбранных услуг
        public int SelectedServicesCount => Services.Count(s => s.Quantity > 0);

        #endregion

        private void CloseWindow()
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                var window = Application.Current.Windows.OfType<Window>()
                    .FirstOrDefault(w => w.DataContext == this);
                window?.Close();
            });
        }

        #endregion

        #region Вспомогательные методы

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