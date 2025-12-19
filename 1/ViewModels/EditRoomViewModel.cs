using System;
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
    public class EditRoomViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        public event EventHandler<bool?> DialogClosed;

        private readonly RoomService _roomService;
        private readonly TypeRoomService _typeRoomService;
        private readonly RoomDTO _originalRoom;

        private int _roomNumber;
        private int _floor;
        private TypeRoomDTO _selectedRoomType;
        private string _typeInfoTitle = "Информация о типе номера";
        private string _typeInfo = "Выберите тип номера для просмотра деталей";

        public int RoomNumber
        {
            get => _roomNumber;
            set
            {
                if (_roomNumber != value)
                {
                    _roomNumber = value;
                    OnPropertyChanged();
                }
            }
        }

        public int Floor
        {
            get => _floor;
            set
            {
                if (_floor != value)
                {
                    _floor = value;
                    OnPropertyChanged();
                }
            }
        }

        public TypeRoomDTO SelectedRoomType
        {
            get => _selectedRoomType;
            set
            {
                if (_selectedRoomType != value)
                {
                    _selectedRoomType = value;
                    OnPropertyChanged();
                    UpdateTypeInfo();
                }
            }
        }

        public string TypeInfoTitle
        {
            get => _typeInfoTitle;
            set
            {
                _typeInfoTitle = value;
                OnPropertyChanged();
            }
        }

        public string TypeInfo
        {
            get => _typeInfo;
            set
            {
                _typeInfo = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<TypeRoomDTO> RoomTypes { get; set; }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public EditRoomViewModel(RoomService roomService, TypeRoomService typeRoomService, RoomDTO room)
        {
            _roomService = roomService;
            _typeRoomService = typeRoomService;
            _originalRoom = room;

            SaveCommand = new RelayCommand(SaveRoom, CanSaveRoom);
            CancelCommand = new RelayCommand(Cancel);

            LoadRoomTypes();
            LoadRoomData();
        }

        private void LoadRoomTypes()
        {
            try
            {
                var types = _typeRoomService.GetAllTypeRooms();
                RoomTypes = types == null
                    ? new ObservableCollection<TypeRoomDTO>()
                    : new ObservableCollection<TypeRoomDTO>(types);

                if (RoomTypes.Any())
                {
                    // Устанавливаем выбранный тип номера
                    var currentType = RoomTypes.FirstOrDefault(t => t.Id == _originalRoom.IdTypeRoom);
                    SelectedRoomType = currentType ?? RoomTypes.First();
                    UpdateTypeInfo();
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка загрузки типов номеров: {ex.Message}");
                RoomTypes = new ObservableCollection<TypeRoomDTO>();
            }
        }

        private void LoadRoomData()
        {
            RoomNumber = _originalRoom.Number;
            Floor = _originalRoom.Floor;
        }

        private void UpdateTypeInfo()
        {
            if (SelectedRoomType == null) return;

            TypeInfoTitle = SelectedRoomType.FullName;
            var info = $"{SelectedRoomType.ComfortName} · {SelectedRoomType.CapacityName} · {SelectedRoomType.Cost} руб./сутки";

            if (!string.IsNullOrEmpty(SelectedRoomType.Description))
            {
                info += $"\n{SelectedRoomType.Description}";
            }

            TypeInfo = info;
        }

        private void SaveRoom()
        {
            try
            {
                if (!ValidateInput()) return;

                // Проверяем, изменились ли данные
                if (!IsDataChanged())
                {
                    ShowInformation("Данные не были изменены");
                    DialogClosed?.Invoke(this, false);
                    return;
                }

                var updatedRoom = new RoomDTO
                {
                    Id = _originalRoom.Id,
                    Number = RoomNumber,
                    Floor = Floor,
                    IdTypeRoom = SelectedRoomType.Id
                };

                if (_roomService.UpdateRoom(updatedRoom))
                {
                    DialogClosed?.Invoke(this, true);
                }
                else
                {
                    ShowError("Не удалось обновить номер. Возможно, номер с таким номером уже существует.");
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка сохранения: {ex.Message}");
            }
        }

        private bool CanSaveRoom()
        {
            return RoomNumber > 0 &&
                   Floor > 0 &&
                   SelectedRoomType != null;
        }

        private bool IsDataChanged()
        {
            return _originalRoom.Number != RoomNumber ||
                   _originalRoom.Floor != Floor ||
                   _originalRoom.IdTypeRoom != SelectedRoomType.Id;
        }

        private void Cancel()
        {
            DialogClosed?.Invoke(this, false);
        }

        private bool ValidateInput()
        {
            if (RoomNumber <= 0)
            {
                ShowWarning("Введите корректный номер комнаты");
                return false;
            }

            if (Floor <= 0)
            {
                ShowWarning("Введите корректный этаж");
                return false;
            }

            if (SelectedRoomType == null)
            {
                ShowWarning("Выберите тип номера");
                return false;
            }

            return true;
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private void ShowWarning(string message)
        {
            MessageBox.Show(message, "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void ShowInformation(string message)
        {
            MessageBox.Show(message, "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}