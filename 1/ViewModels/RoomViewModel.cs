using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using _1.Admin;
using BLL.DTO;
using BLL.Services;

namespace _1.ViewModels
{
    public class RoomViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private RoomService _roomService;
        private TypeRoomService _typeRoomService;
        private UserDTO _currentUser;

        private ObservableCollection<RoomDTO> _allRooms;
        private ObservableCollection<RoomDTO> _filteredRooms;
        private string _searchText = "";
        private string _selectedFilter = "all";
        private int _totalRooms = 0;
        private int _activeRooms = 0;
        private int _deletedRooms = 0;
        private string _countInfo = "";

        public ObservableCollection<RoomDTO> FilteredRooms
        {
            get => _filteredRooms;
            set
            {
                _filteredRooms = value;
                OnPropertyChanged();
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                ApplyFilter();
            }
        }

        public string SelectedFilter
        {
            get => _selectedFilter;
            set
            {
                _selectedFilter = value;
                OnPropertyChanged();
                ApplyFilter();
            }
        }

        public int TotalRooms
        {
            get => _totalRooms;
            set
            {
                _totalRooms = value;
                OnPropertyChanged();
            }
        }

        public int ActiveRooms
        {
            get => _activeRooms;
            set
            {
                _activeRooms = value;
                OnPropertyChanged();
            }
        }

        public int DeletedRooms
        {
            get => _deletedRooms;
            set
            {
                _deletedRooms = value;
                OnPropertyChanged();
            }
        }

        public string CountInfo
        {
            get => _countInfo;
            set
            {
                _countInfo = value;
                OnPropertyChanged();
            }
        }

        public bool IsEmptyList => FilteredRooms?.Count == 0;

        // Команды
        public ICommand LoadRoomsCommand { get; }
        public ICommand AddRoomCommand { get; }
        public ICommand EditRoomCommand { get; }
        public ICommand DeleteRestoreRoomCommand { get; }
        public ICommand RefreshCommand { get; }

        public RoomViewModel(UserDTO currentUser)
        {
            _currentUser = currentUser;

            // Используем RelayCommand<T> для команд с параметрами
            LoadRoomsCommand = new RelayCommand(ExecuteLoadRooms);
            AddRoomCommand = new RelayCommand(ExecuteAddRoom);
            EditRoomCommand = new RelayCommand<RoomDTO>(ExecuteEditRoom);
            DeleteRestoreRoomCommand = new RelayCommand<RoomDTO>(ExecuteDeleteRestoreRoom);
            RefreshCommand = new RelayCommand(ExecuteRefresh);

            InitializeServices();
            ExecuteLoadRooms();
        }

        private void InitializeServices()
        {
            try
            {
                _roomService = new RoomService();
                _typeRoomService = new TypeRoomService();
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка инициализации: {ex.Message}");
            }
        }

        private void ExecuteLoadRooms()
        {
            try
            {
                if (_roomService == null || _typeRoomService == null)
                {
                    _allRooms = new ObservableCollection<RoomDTO>();
                    FilteredRooms = new ObservableCollection<RoomDTO>();
                    return;
                }

                // Загружаем все номера
                var rooms = _roomService.GetAllRooms2() ?? new List<RoomDTO>();
                _allRooms = new ObservableCollection<RoomDTO>(rooms);

                // Дополняем информацию о типах номеров
                var typeRooms = _typeRoomService.GetAllTypeRooms()?.ToList() ?? new List<TypeRoomDTO>();

                foreach (var room in _allRooms)
                {
                    var typeRoom = typeRooms.FirstOrDefault(t => t.Id == room.IdTypeRoom);
                    if (typeRoom != null)
                    {
                        room.ComfortLevel = typeRoom.ComfortName;
                        room.Capacity = typeRoom.CapacityName;
                        room.Cost = typeRoom.Cost;
                        room.Description = typeRoom.Description;
                    }
                }

                ApplyFilter();
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка загрузки номеров: {ex.Message}");
                _allRooms = new ObservableCollection<RoomDTO>();
                FilteredRooms = new ObservableCollection<RoomDTO>();
            }
        }

        private void ApplyFilter()
        {
            if (_allRooms == null) return;

            IEnumerable<RoomDTO> filtered = _allRooms;

            // Фильтр по статусу
            switch (_selectedFilter)
            {
                case "active":
                    filtered = filtered.Where(r => !r.IsDeleted);
                    break;
                case "deleted":
                    filtered = filtered.Where(r => r.IsDeleted);
                    break;
                    // "all" - все номера
            }

            // Поиск
            if (!string.IsNullOrWhiteSpace(_searchText))
            {
                var searchLower = _searchText.ToLower();
                filtered = filtered.Where(r =>
                    r.Number.ToString().Contains(searchLower) ||
                    r.Floor.ToString().Contains(searchLower) ||
                    (r.ComfortLevel?.ToLower().Contains(searchLower) ?? false) ||
                    (r.Capacity?.ToLower().Contains(searchLower) ?? false));
            }

            FilteredRooms = new ObservableCollection<RoomDTO>(filtered);
            UpdateStatistics();
        }

        private void UpdateStatistics()
        {
            if (_allRooms == null) return;

            TotalRooms = _allRooms.Count;
            ActiveRooms = _allRooms.Count(r => !r.IsDeleted);
            DeletedRooms = _allRooms.Count(r => r.IsDeleted);

            var filteredCount = FilteredRooms?.Count ?? 0;

            if (filteredCount == TotalRooms)
            {
                CountInfo = $"Всего: {TotalRooms} (Активных: {ActiveRooms}, Удаленных: {DeletedRooms})";
            }
            else
            {
                CountInfo = $"Показано: {filteredCount} из {TotalRooms}";
            }

            OnPropertyChanged(nameof(IsEmptyList));
        }

        private void ExecuteAddRoom()
        {
            try
            {
                if (_roomService == null || _typeRoomService == null)
                {
                    ShowError("Сервисы не доступны");
                    return;
                }

                var dialog = new AddRoomDialog(_roomService, _typeRoomService);
                if (dialog.ShowDialog() == true)
                {
                    ExecuteLoadRooms();
                    ShowInformation("Номер успешно добавлен", "Успех");
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка добавления: {ex.Message}");
            }
        }

        private void ExecuteEditRoom(RoomDTO room)
        {
            if (room == null) return;

            try
            {
                var dialog = new EditRoomDialog(_roomService, _typeRoomService, room);
                if (dialog.ShowDialog() == true)
                {
                    ExecuteLoadRooms();
                    ShowInformation("Номер успешно обновлен", "Успех");
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка редактирования: {ex.Message}");
            }
        }

        private void ExecuteDeleteRestoreRoom(RoomDTO room)
        {
            if (room == null || _roomService == null) return;

            try
            {
                if (room.IsDeleted)
                {
                    // Восстановление
                    var result = MessageBox.Show($"Восстановить номер {room.Number}?",
                        "Восстановление", MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        if (_roomService.RestoreRoom(room.Id))
                        {
                            ExecuteLoadRooms();
                            ShowInformation("Номер восстановлен", "Успех");
                        }
                        else
                        {
                            ShowError("Невозможно восстановить номер.\nВозможно, номер с таким номером уже существует.");
                        }
                    }
                }
                else
                {
                    // Удаление
                    var result = MessageBox.Show($"Удалить номер {room.Number}?\nЭто действие нельзя отменить.",
                        "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                    if (result == MessageBoxResult.Yes)
                    {
                        if (_roomService.DeleteRoom(room.Id))
                        {
                            ExecuteLoadRooms();
                            ShowInformation("Номер удален", "Успех");
                        }
                        else
                        {
                            ShowError("Невозможно удалить номер.\nВозможно есть активные бронирования.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка: {ex.Message}");
            }
        }

        private void ExecuteRefresh()
        {
            ExecuteLoadRooms();
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private void ShowInformation(string message, string caption)
        {
            MessageBox.Show(message, caption, MessageBoxButton.OK, MessageBoxImage.Information);
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}