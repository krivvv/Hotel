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
    public class BookRoomViewModel : INotifyPropertyChanged
    {
        private readonly UserDTO _currentUser;
        private readonly TypeRoomService _typeRoomService;
        private readonly RoomService _roomService;
        private readonly ServiceService _serviceService;
        private readonly UserService _userService;
        private readonly BookingService _bookingService;

        private TypeRoomDTO _selectedRoomType;
        private int _selectedGuests = 1;
        private DateTime? _arrivalDate = DateTime.Today;
        private DateTime? _departureDate = DateTime.Today.AddDays(1);
        private string _currentSort = "price_asc";
        private decimal _totalAmount;
        private bool _isSearchResultsVisible;
        private bool _isNoRoomsVisible;

        public event PropertyChangedEventHandler PropertyChanged;

        public BookRoomViewModel(UserDTO user, TypeRoomService typeRoomService,
                               RoomService roomService, ServiceService serviceService,
                               UserService userService, BookingService bookingService)
        {
            _currentUser = user;
            _typeRoomService = typeRoomService;
            _roomService = roomService;
            _serviceService = serviceService;
            _userService = userService;
            _bookingService = bookingService;

            // Инициализация команд
            SearchRoomsCommand = new RelayCommand(SearchRooms);
            ChangeSortCommand = new RelayCommand(ChangeSort);
            SelectRoomCommand = new RelayCommand<TypeRoomDTO>(SelectRoom);
            SelectRoomTypeCommand = new RelayCommand<TypeRoomDTO>(SelectRoomType);
            IncreaseServiceQuantityCommand = new RelayCommand<ServiceDTO>(IncreaseServiceQuantity);
            DecreaseServiceQuantityCommand = new RelayCommand<ServiceDTO>(DecreaseServiceQuantity);
            ConfirmBookingCommand = new RelayCommand(ConfirmBooking);

            // Инициализация данных
            InitializeData();
        }
        private void SetRoomDisplayProperties(TypeRoomDTO roomType, DateTime arrivalDate, DateTime departureDate)
        {
            var nights = (departureDate - arrivalDate).Days;
            roomType.CalculateTotalForStay(nights); // Используем метод из DTO
            roomType.IsSelected = false;

            // Обновляем фото из байтов
            roomType.UpdatePhotoFromBytes();
        }

        private void UpdateRoomSelectionStates()
        {
            foreach (var room in AvailableRooms)
            {
                room.IsSelected = (room == SelectedRoomType);
            }
        }
        private void InitializeData()
        {
            LoadServices();
            UpdateDateInfo();
        }

        #region Свойства

        public DateTime? ArrivalDate
        {
            get => _arrivalDate;
            set
            {
                if (_arrivalDate != value)
                {
                    _arrivalDate = value;
                    OnPropertyChanged(nameof(ArrivalDate));
                    ValidateDates();
                    CalculateTotalAmount();
                }
            }
        }

        public DateTime? DepartureDate
        {
            get => _departureDate;
            set
            {
                if (_departureDate != value)
                {
                    _departureDate = value;
                    OnPropertyChanged(nameof(DepartureDate));
                    ValidateDates();
                    CalculateTotalAmount();
                }
            }
        }

        public int SelectedGuests
        {
            get => _selectedGuests;
            set
            {
                if (_selectedGuests != value)
                {
                    _selectedGuests = value;
                    OnPropertyChanged(nameof(SelectedGuests));
                    CalculateTotalAmount();
                }
            }
        }

        public ObservableCollection<int> GuestOptions { get; } = new ObservableCollection<int> { 1, 2, 3, 4 };

        public ObservableCollection<TypeRoomDTO> AvailableRooms { get; } = new ObservableCollection<TypeRoomDTO>();

        public ObservableCollection<ServiceDTO> Services { get; } = new ObservableCollection<ServiceDTO>();

        public TypeRoomDTO SelectedRoomType
        {
            get => _selectedRoomType;
            private set
            {
                _selectedRoomType = value;
                OnPropertyChanged(nameof(SelectedRoomType));
                UpdateRoomSelectionStates();
            }
        }

        public string DateInfoText { get; private set; }

        public string TotalAmountText { get; private set; } = "0 руб.";

        public string StayInfoText { get; private set; }

        public string DiscountInfo { get; private set; }

        public bool IsDiscountVisible => !string.IsNullOrEmpty(DiscountInfo);

        public bool IsSearchResultsVisible
        {
            get => _isSearchResultsVisible;
            set
            {
                _isSearchResultsVisible = value;
                OnPropertyChanged(nameof(IsSearchResultsVisible));
            }
        }

        public bool IsNoRoomsVisible
        {
            get => _isNoRoomsVisible;
            set
            {
                _isNoRoomsVisible = value;
                OnPropertyChanged(nameof(IsNoRoomsVisible));
            }
        }

        public string SortButtonText => _currentSort == "price_asc" ? "💰 Цена ↑" : "💰 Цена ↓";

        public string SortButtonStyleName => _currentSort == "price_asc" ? "ActiveSortButtonStyle" : "SortButtonStyle";

        #endregion

        #region Команды

        public ICommand SearchRoomsCommand { get; }
        public ICommand ChangeSortCommand { get; }
        public ICommand SelectRoomCommand { get; }
        public ICommand SelectRoomTypeCommand { get; }
        public ICommand IncreaseServiceQuantityCommand { get; }
        public ICommand DecreaseServiceQuantityCommand { get; }
        public ICommand ConfirmBookingCommand { get; }

        #endregion

        #region Методы

        private void LoadServices()
        {
            try
            {
                var services = _serviceService.GetAvailableServices();
                Services.Clear();
                foreach (var service in services)
                {
                    Services.Add(service);
                }
            }
            catch (Exception ex)
            {
                ShowError("Ошибка при загрузке услуг", ex.Message);
            }
        }

        private void ValidateDates()
        {
            if (ArrivalDate == null || DepartureDate == null)
                return;

            var arrivalDate = ArrivalDate.Value;
            var departureDate = DepartureDate.Value;

            if (arrivalDate < DateTime.Today)
            {
                ShowWarning("Внимание: Дата заезда в прошлом. Пожалуйста, выберите корректные даты.");
                return;
            }

            if (departureDate <= arrivalDate)
            {
                ShowWarning("Дата выезда должна быть позже даты заезда");
                DepartureDate = arrivalDate.AddDays(1);
                return;
            }

            var nights = (departureDate - arrivalDate).Days;
            DateInfoText = $"Выбран период: {arrivalDate:dd.MM.yyyy} - {departureDate:dd.MM.yyyy} ({nights} ночей)";
            OnPropertyChanged(nameof(DateInfoText));
        }

        private void SearchRooms()
        {
            if (ArrivalDate == null || DepartureDate == null)
            {
                ShowWarning("Выберите даты заезда и выезда");
                return;
            }

            var arrivalDate = ArrivalDate.Value;
            var departureDate = DepartureDate.Value;

            if (departureDate <= arrivalDate)
            {
                ShowWarning("Дата выезда должна быть позже даты заезда");
                return;
            }

            try
            {
                var availableRooms = _roomService.GetAvailableRooms(arrivalDate, departureDate, SelectedGuests);
                var roomTypes = new List<TypeRoomDTO>();

                foreach (var room in availableRooms)
                {
                    var typeRoom = _typeRoomService.GetAllTypeRooms()
                        .FirstOrDefault(tr => tr.Id == room.IdTypeRoom);

                    if (typeRoom != null && !roomTypes.Any(tr => tr.Id == typeRoom.Id))
                    {
                        // Устанавливаем дополнительные свойства для отображения
                        SetRoomDisplayProperties(typeRoom, arrivalDate, departureDate);
                        roomTypes.Add(typeRoom);
                    }
                }

                AvailableRooms.Clear();
                foreach (var roomType in roomTypes)
                {
                    AvailableRooms.Add(roomType);
                }

                ApplySorting(_currentSort);

                if (AvailableRooms.Any())
                {
                    IsSearchResultsVisible = true;
                    IsNoRoomsVisible = false;
                    SelectedRoomType = null;
                }
                else
                {
                    IsSearchResultsVisible = false;
                    IsNoRoomsVisible = true;
                }

                CalculateTotalAmount();
            }
            catch (Exception ex)
            {
                ShowError("Ошибка при поиске номеров", ex.Message);
            }
        }



        private void ApplySorting(string sortType)
        {
            if (!AvailableRooms.Any()) return;

            IEnumerable<TypeRoomDTO> sortedRooms;

            switch (sortType)
            {
                case "price_asc":
                    sortedRooms = AvailableRooms.OrderBy(r => r.Cost);
                    break;
                case "price_desc":
                    sortedRooms = AvailableRooms.OrderByDescending(r => r.Cost);
                    break;
                default:
                    sortedRooms = AvailableRooms;
                    break;
            }

            var sortedList = sortedRooms.ToList();
            AvailableRooms.Clear();
            foreach (var room in sortedList)
            {
                AvailableRooms.Add(room);
            }

            _currentSort = sortType;
            OnPropertyChanged(nameof(SortButtonText));
            OnPropertyChanged(nameof(SortButtonStyleName));

            // Если выбран тип номера, пересчитываем сумму
            if (SelectedRoomType != null)
            {
                CalculateTotalAmount();
            }
        }

        private void ChangeSort()
        {
            string newSortType = _currentSort == "price_asc" ? "price_desc" : "price_asc";
            ApplySorting(newSortType);
        }

        private void SelectRoomType(TypeRoomDTO roomType)
        {
            SelectedRoomType = roomType;
            CalculateTotalAmount(); // Добавить эту строку
        }

        private void SelectRoom(TypeRoomDTO roomType)
        {
            SelectedRoomType = roomType;
            UpdateRoomSelectionStates();
            CalculateTotalAmount(); // Добавить эту строку

        }



        private void IncreaseServiceQuantity(ServiceDTO service)
        {
            if (service != null)
            {
                service.Quantity++;
                CalculateTotalAmount();
            }
        }

        private void DecreaseServiceQuantity(ServiceDTO service)
        {
            if (service != null && service.Quantity > 0)
            {
                service.Quantity--;
                CalculateTotalAmount();
            }
        }
        private void CalculateTotalAmount()
        {
            if (SelectedRoomType == null)
            {
                TotalAmountText = "0 руб.";
                StayInfoText = "";
                DiscountInfo = "";
                OnPropertyChanged(nameof(TotalAmountText));
                OnPropertyChanged(nameof(StayInfoText));
                OnPropertyChanged(nameof(DiscountInfo));
                OnPropertyChanged(nameof(IsDiscountVisible));
                return;
            }

            if (ArrivalDate == null || DepartureDate == null)
            {
                TotalAmountText = "0 руб.";
                StayInfoText = "Выберите даты";
                DiscountInfo = "";
                OnPropertyChanged(nameof(TotalAmountText));
                OnPropertyChanged(nameof(StayInfoText));
                OnPropertyChanged(nameof(DiscountInfo));
                OnPropertyChanged(nameof(IsDiscountVisible));
                return;
            }

            try
            {
                var arrivalDate = ArrivalDate.Value;
                var departureDate = DepartureDate.Value;

                if (departureDate <= arrivalDate)
                {
                    TotalAmountText = "0 руб.";
                    StayInfoText = "Некорректные даты";
                    DiscountInfo = "";
                    OnPropertyChanged(nameof(TotalAmountText));
                    OnPropertyChanged(nameof(StayInfoText));
                    OnPropertyChanged(nameof(DiscountInfo));
                    OnPropertyChanged(nameof(IsDiscountVisible));
                    return;
                }

                var nights = (departureDate - arrivalDate).Days;
                decimal baseRoomCost = SelectedRoomType.Cost * nights;

                // ИСПРАВЛЕНО: приводим Cost к decimal перед умножением
                decimal baseServicesCost = Services.Where(s => s.Quantity > 0)
                                                 .Sum(s => (decimal)s.Cost * s.Quantity);

                decimal totalBaseAmount = baseRoomCost + baseServicesCost;
                decimal discountPercentage = _userService.GetCurrentDiscountPercentage(_currentUser.Id);
                decimal discountAmount = 0;
                decimal finalAmount = totalBaseAmount;

                if (discountPercentage > 0)
                {
                    discountAmount = totalBaseAmount * (discountPercentage / 100);
                    finalAmount = totalBaseAmount - discountAmount;
                    DiscountInfo = $"{discountPercentage}% • Экономия: {discountAmount:N0} руб.";
                }
                else
                {
                    DiscountInfo = "";
                }

                TotalAmountText = $"{finalAmount:N0} руб.";
                StayInfoText = $"{nights} ночей • {SelectedGuests} гостей • {SelectedRoomType.FullName}";
                _totalAmount = finalAmount;

                OnPropertyChanged(nameof(TotalAmountText));
                OnPropertyChanged(nameof(StayInfoText));
                OnPropertyChanged(nameof(DiscountInfo));
                OnPropertyChanged(nameof(IsDiscountVisible));
            }
            catch (Exception ex)
            {
                ShowError("Ошибка при расчете стоимости", ex.Message);
            }
        }

        private void ConfirmBooking()
        {
            if (SelectedRoomType == null)
            {
                ShowWarning("Выберите тип номера для бронирования");
                return;
            }

            if (ArrivalDate == null || DepartureDate == null)
            {
                ShowWarning("Выберите даты заезда и выезда");
                return;
            }

            var arrivalDate = ArrivalDate.Value;
            var departureDate = DepartureDate.Value;

            if (arrivalDate < DateTime.Today)
            {
                ShowError("Невозможно забронировать номер на прошедшую дату");
                return;
            }

            if (departureDate <= arrivalDate)
            {
                ShowError("Дата выезда должна быть позже даты заезда");
                return;
            }
            try
            {
                decimal discountPercentage = _userService.GetCurrentDiscountPercentage(_currentUser.Id);
                var availableRooms = _roomService.GetAvailableRooms(arrivalDate, departureDate, SelectedGuests);
                var selectedRoom = availableRooms.FirstOrDefault(r => r.IdTypeRoom == SelectedRoomType.Id);

                if (selectedRoom == null)
                {
                    ShowWarning("К сожалению, свободные номера этого типа закончились. Пожалуйста, выберите другой тип номера или обновите поиск.",
                        "Номер недоступен");
                    return;
                }

                var currentUser = _userService.GetUserById(_currentUser.Id);

                // ИСПРАВЛЕНО: используем Quantity вместо TotalCost
                var selectedServices = new Dictionary<int, int>();
                foreach (var service in Services.Where(s => s.Quantity > 0))
                {
                    selectedServices[service.Id] = service.Quantity; // Количество, а не стоимость
                }

                var booking = _bookingService.CreateBooking(
                    currentUser.Id,
                    selectedRoom.Id,
                    arrivalDate,
                    departureDate,
                    selectedServices
                );

                if (booking != null)
                {
                    var bookedRoom = _roomService.GetRoomById(selectedRoom.Id);

                    // Создаем окно подтверждения
                    var confirmationWindow = new Windows.ConfirmationWindow();
                    Dictionary<string, (int Quantity, decimal Cost)> services = new Dictionary<string, (int, decimal)>();
                    foreach (var service in Services.Where(s => s.Quantity > 0))
                    {
                        decimal totalCost = service.Cost * service.Quantity;
                        services.Add(service.Name, (service.Quantity, totalCost));
                    }

                    string discountInfo = discountPercentage > 0 ? $"{discountPercentage}%" : null;

                    confirmationWindow.SetBookingInfo(
                        bookingId: booking.Id,
                        roomNumber: bookedRoom.Number.ToString(),
                        period: $"{arrivalDate:dd.MM.yyyy} - {departureDate:dd.MM.yyyy}",
                        guests: SelectedGuests,
                        totalAmount: booking.FinalCost,
                        discountInfo: discountInfo,
                        services: services
                    );

                    confirmationWindow.ShowDialog();

                    ResetForm();
                }
                else
                {
                    ShowError("Ошибка при создании бронирования");
                }
            }
            catch (Exception ex)
            {
                ShowError("Ошибка при бронировании", ex.Message);
            }
        }

        private void ResetForm()
        {
            SelectedRoomType = null;
            AvailableRooms.Clear();
            IsSearchResultsVisible = false;
            IsNoRoomsVisible = false;
            TotalAmountText = "0 руб.";
            StayInfoText = "";
            DiscountInfo = "";

            // Сбрасываем количество услуг
            foreach (var service in Services)
            {
                service.ResetQuantity();
            }

            ArrivalDate = DateTime.Today;
            DepartureDate = DateTime.Today.AddDays(1);
            SelectedGuests = 1;
            _currentSort = "price_asc";

            OnPropertyChanged(nameof(SortButtonText));
            OnPropertyChanged(nameof(SortButtonStyleName));
            OnPropertyChanged(nameof(TotalAmountText));
            OnPropertyChanged(nameof(StayInfoText));
            OnPropertyChanged(nameof(DiscountInfo));
            OnPropertyChanged(nameof(IsDiscountVisible));

            // Вызываем расчет суммы для обновления UI
            CalculateTotalAmount();
        }

        private void UpdateDateInfo()
        {
            if (ArrivalDate != null && DepartureDate != null)
            {
                var nights = (DepartureDate.Value - ArrivalDate.Value).Days;
                DateInfoText = $"Выбран период: {ArrivalDate.Value:dd.MM.yyyy} - {DepartureDate.Value:dd.MM.yyyy} ({nights} ночей)";
            }
            else
            {
                DateInfoText = "Выберите даты заезда и выезда, количество гостей для поиска доступных номеров";
            }
            OnPropertyChanged(nameof(DateInfoText));
        }

        #endregion

        #region Вспомогательные методы

        private void ShowWarning(string message, string caption = "Предупреждение")
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                MessageBox.Show(message, caption, MessageBoxButton.OK, MessageBoxImage.Warning);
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

        private void ShowInformation(string message, string caption = "Информация")
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                MessageBox.Show(message, caption, MessageBoxButton.OK, MessageBoxImage.Information);
            });
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion
    }

    
}