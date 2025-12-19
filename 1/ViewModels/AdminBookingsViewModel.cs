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
    public class AdminBookingsViewModel : INotifyPropertyChanged
    {
        private readonly RoomService _roomService;
        private readonly UserDTO _currentUser;

        // Свойства для привязки
        private DateTime? _arrivalDate;
        private DateTime? _departureDate;
        private int _guestsCount;
        private string _resultsCount;
        private RoomDTO _selectedRoom;

        public DateTime? ArrivalDate
        {
            get => _arrivalDate;
            set
            {
                if (_arrivalDate != value)
                {
                    _arrivalDate = value;
                    OnPropertyChanged();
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
                    OnPropertyChanged();
                }
            }
        }

        public int GuestsCount
        {
            get => _guestsCount;
            set
            {
                if (_guestsCount != value)
                {
                    _guestsCount = value;
                    OnPropertyChanged();
                }
            }
        }

        public string ResultsCount
        {
            get => _resultsCount;
            set
            {
                if (_resultsCount != value)
                {
                    _resultsCount = value;
                    OnPropertyChanged();
                }
            }
        }

        public RoomDTO SelectedRoom
        {
            get => _selectedRoom;
            set
            {
                _selectedRoom = value;
                OnPropertyChanged();
            }
        }

        // Коллекции
        public ObservableCollection<int> GuestsCountOptions { get; } = new ObservableCollection<int> { 1, 2, 3, 4 };
        public ObservableCollection<RoomDTO> AvailableRooms { get; } = new ObservableCollection<RoomDTO>();

        // Команды - инициализировать прямо здесь или в конструкторе
        public ICommand SearchRoomsCommand { get; }
        public ICommand BookRoomCommand { get; }
        public ICommand SelectionChangedCommand { get; }

        public AdminBookingsViewModel(UserDTO currentUser)
        {
            _currentUser = currentUser;
            _roomService = new RoomService();

            // Инициализация команд в конструкторе
            SearchRoomsCommand = new RelayCommand(SearchRooms);
            BookRoomCommand = new RelayCommand<RoomDTO>(BookRoom, CanBookRoom);
            SelectionChangedCommand = new RelayCommand<RoomDTO>(OnSelectionChanged);

            // Устанавливаем значения по умолчанию
            ArrivalDate = DateTime.Today;
            DepartureDate = DateTime.Today.AddDays(1);
            GuestsCount = 1;
            ResultsCount = "Найдено 0 номеров";
        }

        private bool CanBookRoom(RoomDTO room)
        {
            return room != null && ArrivalDate.HasValue && DepartureDate.HasValue;
        }

        private void SearchRooms(object parameter)
        {
            try
            {
                // Валидация дат
                if (!ValidateDates())
                    return;

                // Получаем доступные номера
                var availableRooms = _roomService.GetAvailableRooms(
                    ArrivalDate.Value,
                    DepartureDate.Value,
                    GuestsCount);

                // Обновляем коллекцию
                AvailableRooms.Clear();
                foreach (var room in availableRooms)
                {
                    AvailableRooms.Add(room);
                }

                // Обновляем счетчик
                ResultsCount = $"Найдено {AvailableRooms.Count} номеров";

                // Информационное сообщение если нет номеров
                if (AvailableRooms.Count == 0)
                {
                    MessageBox.Show("На указанные даты нет доступных номеров", "Информация",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при поиске номеров: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BookRoom(RoomDTO room)
        {
            try
            {
                if (room == null || !ArrivalDate.HasValue || !DepartureDate.HasValue)
                {
                    MessageBox.Show("Сначала выполните поиск номеров", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Открываем окно создания клиента и бронирования
                var createBookingWindow = new CreateBookingForClientWindow(
                    room,
                    ArrivalDate.Value,
                    DepartureDate.Value,
                    GuestsCount);

                if (createBookingWindow.ShowDialog() == true)
                {
                    // Обновляем список доступных номеров после бронирования
                    SearchRooms(null);

                    MessageBox.Show("Бронирование успешно создано!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при бронировании: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OnSelectionChanged(RoomDTO room)
        {
            // Можно добавить дополнительную логику при выборе номера
            SelectedRoom = room;
        }

        private bool ValidateDates()
        {
            if (!ArrivalDate.HasValue || !DepartureDate.HasValue)
            {
                MessageBox.Show("Выберите даты заезда и выезда", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (ArrivalDate >= DepartureDate)
            {
                MessageBox.Show("Дата выезда должна быть позже даты заезда", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (ArrivalDate < DateTime.Today)
            {
                MessageBox.Show("Дата заезда не может быть в прошлом", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}