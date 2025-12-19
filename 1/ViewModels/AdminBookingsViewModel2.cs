// AdminBookingsViewModel.cs
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using _1.ViewModels;
using BLL.DTO;
using BLL.Services;

namespace _1.Admin.ViewModels
{
    public class AdminBookingsViewModel2 : INotifyPropertyChanged
    {
        private readonly BookingService _bookingService;
        private readonly ClientService _clientService;
        private readonly UserService _userService;
        private readonly RoomService _roomService;

        private UserDTO _currentUser;
        private ObservableCollection<BookingDTO> _bookings;
        private BookingDTO _selectedBooking;
        private DateTime _startDate;
        private DateTime _endDate;
        private string _selectedStatus;
        private string _resultsInfo;
        private bool _isLoading;
        private int _confirmedCount;
        private int _activeCount;
        private int _completedCount;
        private int _cancelledCount;
        private int _totalCount;
        private bool _isDetailsVisible;
        private string _detailClient;
        private string _detailPhone;
        private string _detailRoom;
        private string _detailFloor;
        private string _detailRoomType;
        private string _detailArrival;
        private string _detailDeparture;
        private string _detailNights;
        private string _detailServices;
        private string _detailTotalCost;

        public AdminBookingsViewModel2(UserDTO currentUser)
        {
            _currentUser = currentUser;
            _bookingService = new BookingService();
            _clientService = new ClientService();
            _userService = new UserService();
            _roomService = new RoomService();
            _serviceService = new ServiceService();
            Bookings = new ObservableCollection<BookingDTO>();

            // Инициализация дат
            StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            EndDate = DateTime.Now;
            SelectedStatus = "all";

            // Инициализация команд
            SearchCommand = new RelayCommand(ExecuteSearch, CanExecuteSearch);
            EditBookingCommand = new RelayCommand(ExecuteEditBooking, CanExecuteEditBooking);
            CancelBookingCommand = new RelayCommand(ExecuteCancelBooking, CanExecuteCancelBooking);
            RefreshCommand = new RelayCommand(ExecuteRefresh);

            LoadStatistics();
        }

        #region Properties

        public ObservableCollection<BookingDTO> Bookings
        {
            get => _bookings;
            set
            {
                if (_bookings != value)
                {
                    _bookings = value;
                    OnPropertyChanged();
                }
            }
        }

        public BookingDTO SelectedBooking
        {
            get => _selectedBooking;
            set
            {
                if (_selectedBooking != value)
                {
                    _selectedBooking = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(CanEditBooking));
                    OnPropertyChanged(nameof(CanCancelBooking));
                    UpdateBookingDetails();
                }
            }
        }

        public DateTime StartDate
        {
            get => _startDate;
            set
            {
                if (_startDate != value)
                {
                    _startDate = value;
                    OnPropertyChanged();
                }
            }
        }

        public DateTime EndDate
        {
            get => _endDate;
            set
            {
                if (_endDate != value)
                {
                    _endDate = value;
                    OnPropertyChanged();
                }
            }
        }

        public string SelectedStatus
        {
            get => _selectedStatus;
            set
            {
                if (_selectedStatus != value)
                {
                    _selectedStatus = value;
                    OnPropertyChanged();
                    ApplyStatusFilter();
                }
            }
        }

        public string ResultsInfo
        {
            get => _resultsInfo;
            set
            {
                if (_resultsInfo != value)
                {
                    _resultsInfo = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                if (_isLoading != value)
                {
                    _isLoading = value;
                    OnPropertyChanged();
                }
            }
        }

        public int ConfirmedCount
        {
            get => _confirmedCount;
            set
            {
                if (_confirmedCount != value)
                {
                    _confirmedCount = value;
                    OnPropertyChanged();
                }
            }
        }

        public int ActiveCount
        {
            get => _activeCount;
            set
            {
                if (_activeCount != value)
                {
                    _activeCount = value;
                    OnPropertyChanged();
                }
            }
        }

        public int CompletedCount
        {
            get => _completedCount;
            set
            {
                if (_completedCount != value)
                {
                    _completedCount = value;
                    OnPropertyChanged();
                }
            }
        }

        public int CancelledCount
        {
            get => _cancelledCount;
            set
            {
                if (_cancelledCount != value)
                {
                    _cancelledCount = value;
                    OnPropertyChanged();
                }
            }
        }

        public int TotalCount
        {
            get => _totalCount;
            set
            {
                if (_totalCount != value)
                {
                    _totalCount = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsDetailsVisible
        {
            get => _isDetailsVisible;
            set
            {
                if (_isDetailsVisible != value)
                {
                    _isDetailsVisible = value;
                    OnPropertyChanged();
                }
            }
        }

        public string DetailClient
        {
            get => _detailClient;
            set
            {
                if (_detailClient != value)
                {
                    _detailClient = value;
                    OnPropertyChanged();
                }
            }
        }

        public string DetailPhone
        {
            get => _detailPhone;
            set
            {
                if (_detailPhone != value)
                {
                    _detailPhone = value;
                    OnPropertyChanged();
                }
            }
        }

        public string DetailRoom
        {
            get => _detailRoom;
            set
            {
                if (_detailRoom != value)
                {
                    _detailRoom = value;
                    OnPropertyChanged();
                }
            }
        }

        public string DetailFloor
        {
            get => _detailFloor;
            set
            {
                if (_detailFloor != value)
                {
                    _detailFloor = value;
                    OnPropertyChanged();
                }
            }
        }

        public string DetailRoomType
        {
            get => _detailRoomType;
            set
            {
                if (_detailRoomType != value)
                {
                    _detailRoomType = value;
                    OnPropertyChanged();
                }
            }
        }

        public string DetailArrival
        {
            get => _detailArrival;
            set
            {
                if (_detailArrival != value)
                {
                    _detailArrival = value;
                    OnPropertyChanged();
                }
            }
        }

        public string DetailDeparture
        {
            get => _detailDeparture;
            set
            {
                if (_detailDeparture != value)
                {
                    _detailDeparture = value;
                    OnPropertyChanged();
                }
            }
        }

        public string DetailNights
        {
            get => _detailNights;
            set
            {
                if (_detailNights != value)
                {
                    _detailNights = value;
                    OnPropertyChanged();
                }
            }
        }

        public string DetailServices
        {
            get => _detailServices;
            set
            {
                if (_detailServices != value)
                {
                    _detailServices = value;
                    OnPropertyChanged();
                }
            }
        }

        public string DetailTotalCost
        {
            get => _detailTotalCost;
            set
            {
                if (_detailTotalCost != value)
                {
                    _detailTotalCost = value;
                    OnPropertyChanged();
                }
            }
        }

        // Вычисляемые свойства для UI
        public bool CanEditBooking => SelectedBooking != null &&
            (SelectedBooking.StatusName == "Подтверждено" || SelectedBooking.StatusName == "Активно");

        public bool CanCancelBooking => SelectedBooking != null &&
            (SelectedBooking.StatusName == "Подтверждено" || SelectedBooking.StatusName == "Активно");

        #endregion

        #region Commands

        public ICommand SearchCommand { get; }
        public ICommand EditBookingCommand { get; }
        public ICommand CancelBookingCommand { get; }
        public ICommand RefreshCommand { get; }

        #endregion

        #region Command Methods

        private bool CanExecuteSearch(object parameter) => !IsLoading;

        private void ExecuteSearch(object parameter)
        {
            try
            {
                if (StartDate > EndDate)
                {
                    MessageBox.Show("Дата начала не может быть позже даты окончания", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                IsLoading = true;

                // Получение бронирований за период
                var bookings = _bookingService.GetBookingsByPeriod(StartDate, EndDate);

                Bookings.Clear();
                if (bookings != null)
                {
                    foreach (var booking in bookings)
                    {
                        Bookings.Add(booking);
                    }
                }

                UpdateStatistics();
                UpdateResultsInfo();

                // Важно: принудительно вызываем фильтрацию после загрузки данных
                ForceStatusFilterUpdate();

                SelectedBooking = null;
                IsDetailsVisible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при поиске бронирований: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        // Новый метод для принудительного обновления фильтра
        private void ForceStatusFilterUpdate()
        {
            if (Bookings == null || Bookings.Count == 0) return;

            var collectionView = System.Windows.Data.CollectionViewSource.GetDefaultView(Bookings);

            // Сбрасываем текущий фильтр
            collectionView.Filter = null;

            // Применяем фильтр заново
            if (SelectedStatus != "all")
            {
                var statusMap = new Dictionary<string, string>
        {
            { "confirmed", "Подтверждено" },
            { "active", "Активно" },
            { "completed", "Завершено" },
            { "cancelled", "Отменено" }
        };

                if (statusMap.ContainsKey(SelectedStatus))
                {
                    string statusName = statusMap[SelectedStatus];
                    collectionView.Filter = item => item is BookingDTO booking && booking.StatusName == statusName;
                }
            }
            else
            {
                // Явно устанавливаем null фильтр для "Все статусы"
                collectionView.Filter = null;
            }

            // Уведомляем интерфейс об обновлении
            collectionView.Refresh();

            // Обновляем статистику для отфильтрованных данных
            var filteredBookings = collectionView.Cast<BookingDTO>().ToList();
            UpdateStatistics(filteredBookings);
        }

        // Также обновите метод ApplyStatusFilter для последовательности
        private void ApplyStatusFilter()
        {
            ForceStatusFilterUpdate();
        }

        private bool CanExecuteEditBooking(object parameter) => CanEditBooking;

        //private void ExecuteEditBooking(object parameter)
        //{
        //    if (SelectedBooking == null) return;

        //    if (SelectedBooking.StatusName == "Отменено" || SelectedBooking.StatusName == "Завершено")
        //    {
        //        MessageBox.Show($"Бронирование со статусом '{SelectedBooking.StatusName}' нельзя редактировать",
        //            "Невозможно редактировать",
        //            MessageBoxButton.OK, MessageBoxImage.Warning);
        //        return;
        //    }

        //    try
        //    {
        //        // Сохраняем ID выбранного бронирования в локальную переменную
        //        int selectedBookingId = SelectedBooking.Id;

        //        // Открытие окна редактирования
        //        var editWindow = new EditBookingWindow2(selectedBookingId);
        //        editWindow.Owner = Application.Current.MainWindow;

        //        bool? dialogResult = editWindow.ShowDialog();

        //        if (dialogResult == true)
        //        {
        //            // Сохраняем состояние UI
        //            var currentStatus = SelectedStatus;

        //            // Простое обновление - повторный поиск с фильтрами
        //            ExecuteSearch(null);

        //            // Восстанавливаем фильтр статуса
        //            if (!string.IsNullOrEmpty(currentStatus))
        //            {
        //                SelectedStatus = currentStatus;
        //            }

        //            // Находим обновленное бронирование по ID
        //            var updated = Bookings.FirstOrDefault(b => b.Id == selectedBookingId);
        //            if (updated != null)
        //            {
        //                SelectedBooking = updated;

        //                // Прокручиваем к выбранному элементу (если доступен DataGrid)
        //                try
        //                {
        //                    var collectionView = System.Windows.Data.CollectionViewSource.GetDefaultView(Bookings);
        //                    collectionView.Refresh();
        //                    collectionView.MoveCurrentTo(updated);
        //                }
        //                catch
        //                {
        //                    // Игнорируем ошибки прокрутки
        //                }
        //            }
        //            else
        //            {
        //                // Если не нашли, сбрасываем выделение
        //                SelectedBooking = null;
        //                IsDetailsVisible = false;
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"Ошибка при открытии окна редактирования: {ex.Message}", "Ошибка",
        //            MessageBoxButton.OK, MessageBoxImage.Error);
        //    }
        //}
        //private void ExecuteEditBooking(object parameter)
        //{
        //    if (SelectedBooking == null) return;

        //    if (SelectedBooking.StatusName == "Отменено" || SelectedBooking.StatusName == "Завершено")
        //    {
        //        MessageBox.Show($"Бронирование со статусом '{SelectedBooking.StatusName}' нельзя редактировать",
        //            "Невозможно редактировать",
        //            MessageBoxButton.OK, MessageBoxImage.Warning);
        //        return;
        //    }

        //    try
        //    {
        //        // Сохраняем ID выбранного бронирования в локальную переменную
        //        int selectedBookingId = SelectedBooking.Id;

        //        // Открытие окна редактирования
        //        var editWindow = new EditBookingWindow2(selectedBookingId);
        //        editWindow.Owner = Application.Current.MainWindow;

        //        bool? dialogResult = editWindow.ShowDialog();

        //        if (dialogResult == true)
        //        {
        //            // Загружаем обновленные данные из БД
        //            var updatedBooking = _bookingService.GetBookingById(selectedBookingId);

        //            if (updatedBooking != null)
        //            {
        //                // Обновляем существующую запись в коллекции
        //                var existingBooking = Bookings.FirstOrDefault(b => b.Id == selectedBookingId);
        //                if (existingBooking != null)
        //                {
        //                    // Обновляем все поля
        //                    existingBooking.FinalCost = updatedBooking.FinalCost;
        //                    existingBooking.ServicesInfo = GetUpdatedServicesInfo(selectedBookingId);

        //                    // Принудительно уведомляем об изменении
        //                    OnPropertyChanged(nameof(Bookings));

        //                    // Обновляем детали
        //                    SelectedBooking = existingBooking;
        //                    UpdateBookingDetails();
        //                }

        //                // Обновляем статистику
        //                UpdateStatistics();

        //                MessageBox.Show("Данные бронирования обновлены!", "Успех",
        //                    MessageBoxButton.OK, MessageBoxImage.Information);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"Ошибка при открытии окна редактирования: {ex.Message}", "Ошибка",
        //            MessageBoxButton.OK, MessageBoxImage.Error);
        //    }
        //}
        private void ExecuteEditBooking(object parameter)
        {
            if (SelectedBooking == null) return;

            if (SelectedBooking.StatusName == "Отменено" || SelectedBooking.StatusName == "Завершено")
            {
                MessageBox.Show($"Бронирование со статусом '{SelectedBooking.StatusName}' нельзя редактировать",
                    "Невозможно редактировать",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                int selectedBookingId = SelectedBooking.Id;
                var editWindow = new EditBookingWindow2(selectedBookingId);
                editWindow.Owner = Application.Current.MainWindow;

                bool? dialogResult = editWindow.ShowDialog();

                if (dialogResult == true)
                {
                    // 1. Пересоздаем сервис для чистого контекста
                    var freshBookingService = new BookingService();

                    // 2. Ждем немного для гарантии сохранения
                    System.Threading.Thread.Sleep(100);

                    // 3. Получаем актуальные данные с новым контекстом
                    var actualBooking = freshBookingService.GetBookingsByPeriod(StartDate, EndDate)
                        .FirstOrDefault(b => b.Id == selectedBookingId);

                    // 4. Перезагружаем весь список
                    ExecuteSearch(null);

                    if (actualBooking != null)
                    {
                        // 5. Находим в коллекции и обновляем
                        var existing = Bookings.FirstOrDefault(b => b.Id == selectedBookingId);
                        if (existing != null)
                        {
                            // Обновляем стоимость
                            existing.FinalCost = actualBooking.FinalCost;

                            // Принудительно обновляем UI
                            var collectionView = System.Windows.Data.CollectionViewSource.GetDefaultView(Bookings);
                            collectionView.Refresh();

                            SelectedBooking = existing;
                        }
                    }

                    freshBookingService.Dispose();

                    MessageBox.Show("Изменения сохранены! Данные обновлены.", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private readonly ServiceService _serviceService;
        // Вспомогательный метод для получения информации об услугах
        private string GetUpdatedServicesInfo(int bookingId)
        {
            try
            {
                // Проверяем, что сервис инициализирован
                if (_serviceService == null)
                {
                    return "Не удалось загрузить информацию об услугах";
                }

                var services = _serviceService.GetBookingServices(bookingId);

                // Используем Count() для List<T> 
                if (services == null || services.Count == 0)
                    return "Без дополнительных услуг";

                return string.Join(", ", services.Select(s => $"{s.Name} x{s.Count}"));
            }
            catch
            {
                return "Ошибка загрузки услуг";
            }
        }

        private bool CanExecuteCancelBooking(object parameter) => CanCancelBooking;

        private void ExecuteCancelBooking(object parameter)
        {
            if (SelectedBooking == null) return;

            var result = MessageBox.Show($"Вы уверены, что хотите отменить бронирование №{SelectedBooking.Id}?\n\n" +
                                       $"Клиент: {SelectedBooking.GuestInfo}\n" +
                                       $"Даты: {SelectedBooking.ArrivalDate:dd.MM.yyyy} - {SelectedBooking.DepartureDate:dd.MM.yyyy}",
                                       "Подтверждение отмены",
                                       MessageBoxButton.YesNo,
                                       MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    bool success = _bookingService.CancelBooking(SelectedBooking.Id);

                    if (success)
                    {
                        MessageBox.Show("Бронирование успешно отменено", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);

                        // Обновляем данные
                        ExecuteRefresh(null);
                        SelectedBooking = null;
                        IsDetailsVisible = false;
                    }
                    else
                    {
                        MessageBox.Show("Не удалось отменить бронирование", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при отмене бронирования: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ExecuteRefresh(object parameter)
        {
            ExecuteSearch(null);
        }

        #endregion

        #region Helper Methods

        private void LoadStatistics()
        {
            try
            {
                var allTimeBookings = _bookingService.GetBookingsByPeriod(
                    DateTime.Now.AddYears(-1),
                    DateTime.Now
                );

                if (allTimeBookings != null)
                {
                    UpdateStatistics(allTimeBookings);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке начальной статистики: {ex.Message}");
            }
        }

        private void UpdateStatistics()
        {
            var collectionView = System.Windows.Data.CollectionViewSource.GetDefaultView(Bookings);
            var filteredBookings = collectionView.Cast<BookingDTO>().ToList();
            UpdateStatistics(filteredBookings);
        }

        private void UpdateStatistics(List<BookingDTO> bookings)
        {
            if (bookings == null) return;

            ConfirmedCount = bookings.Count(b => b.StatusName == "Подтверждено");
            ActiveCount = bookings.Count(b => b.StatusName == "Активно");
            CompletedCount = bookings.Count(b => b.StatusName == "Завершено");
            CancelledCount = bookings.Count(b => b.StatusName == "Отменено");
            TotalCount = bookings.Count;
        }

        private void UpdateResultsInfo()
        {
            var collectionView = System.Windows.Data.CollectionViewSource.GetDefaultView(Bookings);
            int count = collectionView.Cast<BookingDTO>().Count();

            ResultsInfo = $"Найдено {count} бронирований за период {StartDate:dd.MM.yyyy} - {EndDate:dd.MM.yyyy}";
        }


        private void UpdateBookingDetails()
        {
            if (SelectedBooking == null)
            {
                IsDetailsVisible = false;
                return;
            }

            try
            {
                // Используем данные из уже обновленного SelectedBooking
                DetailClient = SelectedBooking.GuestInfo;
                DetailPhone = "Не указано"; // Можно добавить получение телефона из сервиса
                DetailRoom = SelectedBooking.RoomNumber?.ToString() ?? "Не указано";
                DetailFloor = SelectedBooking.Floor?.ToString() ?? "Не указано";
                DetailRoomType = SelectedBooking.RoomType;
                DetailArrival = SelectedBooking.ArrivalDate.ToString("dd.MM.yyyy");
                DetailDeparture = SelectedBooking.DepartureDate.ToString("dd.MM.yyyy");
                DetailNights = $"{(SelectedBooking.DepartureDate - SelectedBooking.ArrivalDate).Days} ночей";
                DetailServices = SelectedBooking.ServicesInfo ?? "Не заказаны";
                DetailTotalCost = $"{SelectedBooking.FinalCost:N0} руб.";

                IsDetailsVisible = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при обновлении деталей бронирования: {ex.Message}");
                IsDetailsVisible = false;
            }
        }
        //    private void UpdateBookingDetails()
        //    {
        //        if (SelectedBooking == null)
        //        {
        //            IsDetailsVisible = false;
        //            return;
        //        }

        //        try
        //        {
        //            // Заполняем детальную информацию
        //            DetailClient = SelectedBooking.GuestInfo;
        //            DetailPhone = "Не указано"; // Можно добавить получение телефона из сервиса
        //            DetailRoom = SelectedBooking.RoomNumber?.ToString() ?? "Не указано";
        //            DetailFloor = SelectedBooking.Floor?.ToString() ?? "Не указано";
        //            DetailRoomType = SelectedBooking.RoomType;
        //            DetailArrival = SelectedBooking.ArrivalDate.ToString("dd.MM.yyyy");
        //            DetailDeparture = SelectedBooking.DepartureDate.ToString("dd.MM.yyyy");
        //            DetailNights = $"{(SelectedBooking.DepartureDate - SelectedBooking.ArrivalDate).Days} ночей";
        //            DetailServices = SelectedBooking.ServicesInfo ?? "Не заказаны";
        //            DetailTotalCost = $"{SelectedBooking.FinalCost:N0} руб.";

        //            IsDetailsVisible = true;
        //        }
        //        catch (Exception ex)
        //        {
        //            Console.WriteLine($"Ошибка при обновлении деталей бронирования: {ex.Message}");
        //            IsDetailsVisible = false;
        //        }
        //    }

        #endregion

        #region INotifyPropertyChanged Implementation

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion
    }
}