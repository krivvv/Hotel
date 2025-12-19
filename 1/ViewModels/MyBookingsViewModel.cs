using _1.Pages;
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
    public class MyBookingsViewModel : INotifyPropertyChanged
    {
        private readonly UserDTO _currentUser;
        private readonly BookingService _bookingService;
        private string _selectedFilter = "all";

        public event PropertyChangedEventHandler PropertyChanged;

        public MyBookingsViewModel(UserDTO user, BookingService bookingService)
        {
            _currentUser = user;
            _bookingService = bookingService;

            // Инициализация команд
            RefreshBookingsCommand = new RelayCommand(RefreshBookings);
            ViewDetailsCommand = new RelayCommand<BookingDTO>(ViewDetails);
            EditBookingCommand = new RelayCommand<BookingDTO>(EditBooking);
            CancelBookingCommand = new RelayCommand<BookingDTO>(CancelBooking);

            // Инициализация данных
            InitializeData();
        }

        private void InitializeData()
        {
            StatusFilters = new Dictionary<string, string>
            {
                {"all", "Все статусы"},
                {"active", "Активные"},
                {"confirmed", "Подтвержденные"},
                {"completed", "Завершенные"},
                {"cancelled", "Отмененные"}
            };

            LoadBookings();
        }

        #region Свойства

        public Dictionary<string, string> StatusFilters { get; private set; }

        public string SelectedFilter
        {
            get => _selectedFilter;
            set
            {
                if (_selectedFilter != value)
                {
                    _selectedFilter = value;
                    OnPropertyChanged(nameof(SelectedFilter));
                    LoadBookings();
                }
            }
        }

        public ObservableCollection<BookingDTO> Bookings { get; } = new ObservableCollection<BookingDTO>();

        private bool _hasBookings;

        public bool HasBookings
        {
            get => _hasBookings;
            set
            {
                if (_hasBookings != value)
                {
                    _hasBookings = value;
                    OnPropertyChanged(nameof(HasBookings));
                    OnPropertyChanged(nameof(NoBookingsVisible));
                }
            }
        }

        public bool NoBookingsVisible => !HasBookings;

        #endregion

        #region Команды

        public ICommand RefreshBookingsCommand { get; }
        public ICommand ViewDetailsCommand { get; }
        public ICommand EditBookingCommand { get; }
        public ICommand CancelBookingCommand { get; }

        #endregion

        #region Методы

        private void LoadBookings()
        {
            if (_currentUser == null) return;

            try
            {
                // Обновляем статусы бронирований
                _bookingService.UpdateCompletedBookings();

                // Загружаем бронирования пользователя с фильтром
                var bookings = _bookingService.GetUserBookings(_currentUser.Id, SelectedFilter);

                Bookings.Clear();
                foreach (var booking in bookings)
                {
                    // Устанавливаем дополнительные свойства для отображения
                    SetBookingDisplayProperties(booking);
                    Bookings.Add(booking);
                }

                HasBookings = Bookings.Any();
            }
            catch (Exception ex)
            {
                ShowError("Ошибка при загрузке бронирований", ex.Message);
            }
        }

        private void SetBookingDisplayProperties(BookingDTO booking)
        {
            // Устанавливаем цвета статусов
            switch (booking.StatusName)
            {
                case "Активно":
                    booking.StatusColor = "#e67e22";
                    break;
                case "Подтверждено":
                    booking.StatusColor = "#27ae60";
                    break;
                case "Завершено":
                    booking.StatusColor = "#95a5a6";
                    break;
                case "Отменено":
                    booking.StatusColor = "#e74c3c";
                    break;
                default:
                    booking.StatusColor = "#7f8c8d";
                    break;
            }

            // Устанавливаем доступность действий
            booking.CanEdit = CanEditBooking(booking.StatusName);
            booking.CanCancel = CanCancelBooking(booking.StatusName);
        }

        private bool CanEditBooking(string statusName)
        {
            return statusName == "Подтверждено" || statusName == "Активно";
        }

        private bool CanCancelBooking(string statusName)
        {
            return statusName == "Подтверждено" || statusName == "Активно";
        }

        private void RefreshBookings()
        {
            LoadBookings();
        }

        private void ViewDetails(BookingDTO booking)
        {
            if (booking == null) return;

            try
            {
                var detailsWindow = new BookingDetailsWindow(booking.Id);
                detailsWindow.Owner = Application.Current.MainWindow;
                detailsWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                ShowError("Ошибка при открытии деталей бронирования", ex.Message);
            }
        }

        private void EditBooking(BookingDTO booking)
        {
            if (booking == null) return;

            if (!CanEditBooking(booking.StatusName))
            {
                ShowInformation("Редактирование недоступно для бронирований с текущим статусом", "Информация");
                return;
            }

            try
            {
                var editWindow = new EditBookingWindow(booking.Id);
                editWindow.Owner = Application.Current.MainWindow;

                // ВОТ ЗДЕСЬ ОБНОВЛЯЕМ ПОСЛЕ ЗАКРЫТИЯ ОКНА
                if (editWindow.ShowDialog() == true)
                {
                    // Не только обновить список, но и обновить конкретное бронирование
                    LoadBookings();

                    // Если окно деталей открыто, обновляем его тоже
                    var detailsWindow = Application.Current.Windows
                        .OfType<BookingDetailsWindow>()
                        .FirstOrDefault(w => w.BookingId == booking.Id);

                    if (detailsWindow != null)
                    {
                        detailsWindow.ReloadData();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("Ошибка при открытии окна редактирования", ex.Message);
            }
        }

        private void CancelBooking(BookingDTO booking)
        {
            if (booking == null) return;

            if (!CanCancelBooking(booking.StatusName))
            {
                ShowInformation("Отмена недоступна для бронирований с текущим статусом", "Информация");
                return;
            }

            var result = MessageBox.Show($"Вы уверены, что хотите отменить бронирование #{booking.Id}?",
                                       "Подтверждение отмены",
                                       MessageBoxButton.YesNo,
                                       MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    if (_bookingService.CancelBooking(booking.Id))
                    {
                        ShowInformation("Бронирование успешно отменено", "Успех");
                        LoadBookings();
                    }
                    else
                    {
                        ShowError("Ошибка при отмене бронирования");
                    }
                }
                catch (Exception ex)
                {
                    ShowError("Ошибка при отмене бронирования", ex.Message);
                }
            }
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