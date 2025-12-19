using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using _1.ViewModels;
using BLL.DTO;
using BLL.Services;

namespace _1.Admin.ViewModels
{
    public class TypeRoomViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private TypeRoomService _typeRoomService;
        private ObservableCollection<TypeRoomDTO> _allTypeRooms;
        private ObservableCollection<TypeRoomDTO> _filteredTypeRooms;
        private TypeRoomDTO _selectedTypeRoom;
        private string _searchText = "";
        private string _selectedFilter = "all";

        // Статистика
        private int _totalTypes;
        private int _activeTypes;
        private int _totalRooms;
        private string _countInfo;

        // Детальная информация
        private string _detailTitle = "Выберите тип номера";
        private string _detailSubtitle = "для просмотра подробной информации";
        private string _comfort = "";
        private string _capacity = "";
        private string _cost = "";
        private string _description = "";
        private int _roomCount;
        private byte[] _photoBytes;

        public ObservableCollection<TypeRoomDTO> FilteredTypeRooms
        {
            get => _filteredTypeRooms;
            set
            {
                _filteredTypeRooms = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsTypeSelected));
                OnPropertyChanged(nameof(IsActiveTypeSelected));
            }
        }

        public TypeRoomDTO SelectedTypeRoom
        {
            get => _selectedTypeRoom;
            set
            {
                if (_selectedTypeRoom != value)
                {
                    _selectedTypeRoom = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsTypeSelected));
                    OnPropertyChanged(nameof(IsActiveTypeSelected));
                    UpdateDetailView();
                }
            }
        }
        // Изменить свойство FilterOptions:
        private ObservableCollection<FilterOption> _filterOptions;
        public ObservableCollection<FilterOption> FilterOptions
        {
            get => _filterOptions;
            set
            {
                _filterOptions = value;
                OnPropertyChanged();
            }
        }
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (_searchText != value)
                {
                    _searchText = value;
                    OnPropertyChanged();
                    ApplyFilter();
                }
            }
        }

        public string SelectedFilter
        {
            get => _selectedFilter;
            set
            {
                if (_selectedFilter != value)
                {
                    _selectedFilter = value;
                    OnPropertyChanged();
                    ApplyFilter();
                }
            }
        }

        // Статистика
        public int TotalTypes
        {
            get => _totalTypes;
            set
            {
                _totalTypes = value;
                OnPropertyChanged();
            }
        }

        public int ActiveTypes
        {
            get => _activeTypes;
            set
            {
                _activeTypes = value;
                OnPropertyChanged();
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

        public string CountInfo
        {
            get => _countInfo;
            set
            {
                _countInfo = value;
                OnPropertyChanged();
            }
        }

        // Детальная информация
        public string DetailTitle
        {
            get => _detailTitle;
            set
            {
                _detailTitle = value;
                OnPropertyChanged();
            }
        }

        public string DetailSubtitle
        {
            get => _detailSubtitle;
            set
            {
                _detailSubtitle = value;
                OnPropertyChanged();
            }
        }

        public string Comfort
        {
            get => _comfort;
            set
            {
                _comfort = value;
                OnPropertyChanged();
            }
        }

        public string Capacity
        {
            get => _capacity;
            set
            {
                _capacity = value;
                OnPropertyChanged();
            }
        }

        public string Cost
        {
            get => _cost;
            set
            {
                _cost = value;
                OnPropertyChanged();
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                _description = value;
                OnPropertyChanged();
            }
        }

        public int RoomCount
        {
            get => _roomCount;
            set
            {
                _roomCount = value;
                OnPropertyChanged();
            }
        }
        private BitmapImage _typeImage;
        public BitmapImage TypeImage
        {
            get => _typeImage;
            set
            {
                _typeImage = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasPhoto));
            }
        }

        public bool HasPhoto => TypeImage != null;
        public byte[] PhotoBytes
        {
            get => _photoBytes;
            set
            {
                _photoBytes = value;
                OnPropertyChanged();
            }
        }

        // Флаги для кнопок
        public bool IsTypeSelected => SelectedTypeRoom != null;
        public bool IsActiveTypeSelected => SelectedTypeRoom?.DeleteDate == null;

        // Команды
        public ICommand LoadTypeRoomsCommand { get; }
        public ICommand AddTypeCommand { get; }
        public ICommand EditTypeCommand { get; }
        public ICommand DeleteTypeCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand ClearSelectionCommand { get; }

       

        public TypeRoomViewModel()
        {
            InitializeServices();
            InitializeFilterOptions();

            LoadTypeRoomsCommand = new RelayCommand(ExecuteLoadTypeRooms);
            AddTypeCommand = new RelayCommand(ExecuteAddType);
            EditTypeCommand = new RelayCommand(ExecuteEditType, () => IsTypeSelected);
            DeleteTypeCommand = new RelayCommand(ExecuteDeleteType, () => IsActiveTypeSelected);
            RefreshCommand = new RelayCommand(ExecuteRefresh);
            ClearSelectionCommand = new RelayCommand(ClearSelection);

            ExecuteLoadTypeRooms();
        }

        private void InitializeServices()
        {
            try
            {
                _typeRoomService = new TypeRoomService();
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка инициализации: {ex.Message}");
                _typeRoomService = null;
            }
        }

        private void InitializeFilterOptions()
        {
            _filterOptions = new ObservableCollection<FilterOption>
        {
            new FilterOption { Text = "Все типы", Tag = "all" },
            new FilterOption { Text = "Активные", Tag = "active" },
            new FilterOption { Text = "Удаленные", Tag = "inactive" }
        };

            // Убираем эту строку:
            // FilterOptions = new ObservableCollection<FilterOption> { ... };

            // И добавляем вместо этого:
            OnPropertyChanged(nameof(FilterOptions));
        }

        private void ExecuteLoadTypeRooms()
        {
            try
            {
                if (_typeRoomService == null)
                {
                    ShowError("Сервис управления типами номеров не доступен");
                    _allTypeRooms = new ObservableCollection<TypeRoomDTO>();
                    FilteredTypeRooms = new ObservableCollection<TypeRoomDTO>();
                    UpdateStatistics();
                    return;
                }

                var types = _typeRoomService.GetAllTypeRooms();
                _allTypeRooms = types != null
                    ? new ObservableCollection<TypeRoomDTO>(types)
                    : new ObservableCollection<TypeRoomDTO>();

                ApplyFilter();
                UpdateStatistics();
                ClearSelection();
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при загрузке типов номеров: {ex.Message}");
                _allTypeRooms = new ObservableCollection<TypeRoomDTO>();
                FilteredTypeRooms = new ObservableCollection<TypeRoomDTO>();
            }
        }

        private void ApplyFilter()
        {
            if (_allTypeRooms == null) return;

            IEnumerable<TypeRoomDTO> filtered = _allTypeRooms;

            // Фильтр по статусу
            switch (_selectedFilter)
            {
                case "active":
                    filtered = filtered.Where(t => t.DeleteDate == null);
                    break;
                case "inactive":
                    filtered = filtered.Where(t => t.DeleteDate != null);
                    break;
                    // "all" - все типы
            }

            // Поиск
            if (!string.IsNullOrWhiteSpace(_searchText))
            {
                var searchLower = _searchText.ToLower();
                filtered = filtered.Where(t =>
                    (t.FullName?.ToLower().Contains(searchLower) ?? false) ||
                    (t.Description?.ToLower().Contains(searchLower) ?? false) ||
                    (t.ComfortName?.ToLower().Contains(searchLower) ?? false) ||
                    (t.CapacityName?.ToLower().Contains(searchLower) ?? false));
            }

            FilteredTypeRooms = new ObservableCollection<TypeRoomDTO>(filtered);
            UpdateStatistics();
        }

        private void UpdateStatistics()
        {
            if (_allTypeRooms == null) return;

            TotalTypes = _allTypeRooms.Count;
            ActiveTypes = _allTypeRooms.Count(t => t.DeleteDate == null);
            TotalRooms = _allTypeRooms.Sum(t => t.RoomCount);

            var filteredCount = FilteredTypeRooms?.Count ?? 0;

            if (filteredCount == TotalTypes)
            {
                CountInfo = $"Всего: {TotalTypes} (Активных: {ActiveTypes}, Удаленных: {TotalTypes - ActiveTypes})";
            }
            else
            {
                CountInfo = $"Показано: {filteredCount} из {TotalTypes}";
            }
        }

        private void UpdateDetailView()
        {
            if (SelectedTypeRoom != null)
            {
                DetailTitle = SelectedTypeRoom.FullName ?? "Без названия";

                if (SelectedTypeRoom.DeleteDate != null)
                {
                    DetailSubtitle = $"Удален: {SelectedTypeRoom.DeleteDate:dd.MM.yyyy}";
                }
                else if (SelectedTypeRoom.CreateDate.HasValue)
                {
                    DetailSubtitle = $"Добавлен: {SelectedTypeRoom.CreateDate:dd.MM.yyyy}";
                }
                else
                {
                    DetailSubtitle = "Дата добавления не указана";
                }

                Comfort = SelectedTypeRoom.ComfortName ?? "Не указано";
                Capacity = SelectedTypeRoom.CapacityName ?? "Не указано";
                Cost = SelectedTypeRoom.CostDisplay ?? "Не указано";
                Description = SelectedTypeRoom.Description ?? "Описание отсутствует";
                RoomCount = SelectedTypeRoom.RoomCount;
                PhotoBytes = SelectedTypeRoom.PhotoBytes;
                // Обновляем фото
                UpdatePhoto(SelectedTypeRoom.PhotoBytes);
            }
            else
            {
                DetailTitle = "Выберите тип номера";
                DetailSubtitle = "для просмотра подробной информации";
                Comfort = "";
                Capacity = "";
                Cost = "";
                Description = "";
                RoomCount = 0;
                PhotoBytes = null;
                TypeImage = null;
            }
        }
        private void UpdatePhoto(byte[] photoBytes)
        {
            try
            {
                if (photoBytes != null && photoBytes.Length > 0)
                {
                    var image = new BitmapImage();
                    using (var stream = new System.IO.MemoryStream(photoBytes))
                    {
                        image.BeginInit();
                        image.CacheOption = BitmapCacheOption.OnLoad;
                        image.StreamSource = stream;
                        image.EndInit();
                    }
                    TypeImage = image;
                }
                else
                {
                    TypeImage = null;
                }
            }
            catch
            {
                TypeImage = null;
            }
        }

        private void ExecuteAddType()
        {
            try
            {
                if (_typeRoomService == null)
                {
                    ShowError("Сервис управления типами номеров не доступен");
                    return;
                }

                var dialog = new TypeRoomEditDialog(_typeRoomService, null);
                if (dialog.ShowDialog() == true)
                {
                    ExecuteLoadTypeRooms();
                    ShowInformation("Тип номера успешно добавлен", "Успех");
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при добавлении типа номера: {ex.Message}");
            }
        }

        private void ExecuteEditType()
        {
            // Запоминаем ID выбранного типа
            var selectedTypeId = SelectedTypeRoom?.Id;
            if (selectedTypeId == null) return;

            try
            {
                if (_typeRoomService == null)
                {
                    ShowError("Сервис управления типами номеров не доступен");
                    return;
                }

                var dialog = new TypeRoomEditDialog(_typeRoomService, SelectedTypeRoom);
                if (dialog.ShowDialog() == true)
                {
                    ExecuteLoadTypeRooms();

                    // Общий успешный месседж, так как мы не знаем состояние после обновления
                    ShowInformation("Тип номера успешно обновлен", "Успех");
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при редактировании типа номера: {ex.Message}");
            }
        }

        private void ExecuteDeleteType()
        {
            if (SelectedTypeRoom == null) return;

            try
            {
                if (_typeRoomService == null)
                {
                    ShowError("Сервис управления типами номеров не доступен");
                    return;
                }

                var result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить тип номера '{SelectedTypeRoom.FullName}'?\n\n" +
                    "Это действие невозможно отменить.",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    if (_typeRoomService.DeleteTypeRoom(SelectedTypeRoom.Id))
                    {
                        ExecuteLoadTypeRooms();
                        ShowInformation("Тип номера успешно удален", "Успех");
                    }
                    else
                    {
                        ShowError("Невозможно удалить тип номера.\n\n" +
                                 "Возможные причины:\n" +
                                 "• Есть активные номера этого типа\n" +
                                 "• Есть активные бронирования");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при удалении: {ex.Message}");
            }
        }

        private void ExecuteRefresh()
        {
            ExecuteLoadTypeRooms();
        }

        private void ClearSelection()
        {
            SelectedTypeRoom = null;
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

    // Класс для элементов фильтра (оставляем для обратной совместимости)
    public class FilterOption
    {
        public string Text { get; set; }
        public string Tag { get; set; }

        public override string ToString()
        {
            return Text;
        }
    }
}