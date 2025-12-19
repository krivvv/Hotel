using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using _1.ViewModels;
using BLL.DTO;
using BLL.Services;
using Microsoft.Win32;

namespace _1.Admin.ViewModels
{
    public class TypeRoomEditViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        public event EventHandler<bool?> DialogClosed;

        private readonly TypeRoomService _service;
        private readonly TypeRoomDTO _originalTypeRoom;

        private ComfortDTO _selectedComfort;
        private CapacityDTO _selectedCapacity;
        private int _cost;
        private string _description = "";
        private byte[] _photoBytes;
        private string _selectedFilePath = "";
        private string _fileName = "";
        private bool _hasPhoto;
        private BitmapImage _typeImage;
        private bool _isDeletedType;
        private bool _isEditingMode;

        // Данные для ComboBox
        public ObservableCollection<ComfortDTO> ComfortLevels { get; set; }
        public ObservableCollection<CapacityDTO> Capacities { get; set; }

        // Свойства для привязки
        public ComfortDTO SelectedComfort
        {
            get => _selectedComfort;
            set
            {
                if (_selectedComfort != value)
                {
                    _selectedComfort = value;
                    OnPropertyChanged();
                    ValidateForm();
                }
            }
        }

        public CapacityDTO SelectedCapacity
        {
            get => _selectedCapacity;
            set
            {
                if (_selectedCapacity != value)
                {
                    _selectedCapacity = value;
                    OnPropertyChanged();
                    ValidateForm();
                }
            }
        }

        public int Cost
        {
            get => _cost;
            set
            {
                if (_cost != value)
                {
                    _cost = value;
                    OnPropertyChanged();
                    ValidateForm();
                }
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                if (_description != value)
                {
                    _description = value;
                    OnPropertyChanged();
                }
            }
        }

        public byte[] PhotoBytes
        {
            get => _photoBytes;
            set
            {
                _photoBytes = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasPhoto));
                UpdatePhotoPreview();
            }
        }

        public bool HasPhoto => _photoBytes != null && _photoBytes.Length > 0;

        public BitmapImage TypeImage
        {
            get => _typeImage;
            set
            {
                _typeImage = value;
                OnPropertyChanged();
            }
        }

        public string FileName
        {
            get => _fileName;
            set
            {
                _fileName = value;
                OnPropertyChanged();
            }
        }

        public bool IsDeletedType
        {
            get => _isDeletedType;
            set
            {
                _isDeletedType = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsFormEnabled));
                OnPropertyChanged(nameof(ShowRestoreButton));
                OnPropertyChanged(nameof(ShowDeletedStatus));
            }
        }

        public bool IsEditingMode
        {
            get => _isEditingMode;
            set
            {
                _isEditingMode = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(DialogTitle));
            }
        }

        public bool IsFormEnabled => !IsDeletedType;

        public bool ShowRestoreButton => IsDeletedType;
        public bool ShowDeletedStatus => IsDeletedType;

        public string DialogTitle => IsEditingMode ? "Редактирование типа номера" : "Добавление типа номера";

        public string DeletedStatusText => _originalTypeRoom?.DeleteDate != null
            ? $"Этот тип номера удален {_originalTypeRoom.DeleteDate:dd.MM.yyyy}.\nДля восстановления нажмите кнопку 'Восстановить'."
            : "";

        public bool CanSave { get; private set; }

        // Команды
        public ICommand SelectPhotoCommand { get; }
        public ICommand ClearPhotoCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand RestoreCommand { get; }

        public TypeRoomEditViewModel(TypeRoomService service, TypeRoomDTO typeRoom)
        {
            _service = service;
            _originalTypeRoom = typeRoom;

            SelectPhotoCommand = new RelayCommand(ExecuteSelectPhoto);
            ClearPhotoCommand = new RelayCommand(ExecuteClearPhoto, () => HasPhoto);
            SaveCommand = new RelayCommand(ExecuteSave, () => CanSave && IsFormEnabled);
            CancelCommand = new RelayCommand(ExecuteCancel);
            RestoreCommand = new RelayCommand(ExecuteRestore, () => ShowRestoreButton);

            InitializeData();
        }

        private void InitializeData()
        {
            try
            {
                LoadComfortLevels();
                LoadCapacities();

                if (_originalTypeRoom != null)
                {
                    IsEditingMode = true;
                    IsDeletedType = _originalTypeRoom.DeleteDate != null;

                    // Устанавливаем значения
                    SelectedComfort = ComfortLevels.FirstOrDefault(c => c.Id == _originalTypeRoom.IdComfort);
                    SelectedCapacity = Capacities.FirstOrDefault(c => c.Id == _originalTypeRoom.IdCapacity);
                    Cost = _originalTypeRoom.Cost;
                    Description = _originalTypeRoom.Description ?? "";
                    PhotoBytes = _originalTypeRoom.PhotoBytes;
                }
                else
                {
                    IsEditingMode = false;
                    IsDeletedType = false;

                    // Устанавливаем значения по умолчанию
                    SelectedComfort = ComfortLevels.FirstOrDefault();
                    SelectedCapacity = Capacities.FirstOrDefault();
                }

                ValidateForm();
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка инициализации: {ex.Message}");
            }
        }

        private void LoadComfortLevels()
        {
            try
            {
                var comforts = _service.GetComfortLevels() ?? new List<ComfortDTO>();
                ComfortLevels = new ObservableCollection<ComfortDTO>(comforts);

                if (!ComfortLevels.Any())
                {
                    ComfortLevels = new ObservableCollection<ComfortDTO>
                    {
                        new ComfortDTO { Id = 1, Name = "Эконом" },
                        new ComfortDTO { Id = 2, Name = "Стандарт" },
                        new ComfortDTO { Id = 3, Name = "Комфорт" }
                    };
                }

                OnPropertyChanged(nameof(ComfortLevels));
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка загрузки уровней комфорта: {ex.Message}");
            }
        }

        private void LoadCapacities()
        {
            try
            {
                var capacities = _service.GetCapacities() ?? new List<CapacityDTO>();
                Capacities = new ObservableCollection<CapacityDTO>(capacities);

                if (!Capacities.Any())
                {
                    Capacities = new ObservableCollection<CapacityDTO>
                    {
                        new CapacityDTO { Id = 1, Name = "Одноместный" },
                        new CapacityDTO { Id = 2, Name = "Двухместный" },
                        new CapacityDTO { Id = 3, Name = "Трехместный" }
                    };
                }

                OnPropertyChanged(nameof(Capacities));
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка загрузки вместимостей: {ex.Message}");
            }
        }

        private void UpdatePhotoPreview()
        {
            try
            {
                if (HasPhoto)
                {
                    try
                    {
                        var image = new BitmapImage();
                        using (var stream = new MemoryStream(PhotoBytes))
                        {
                            image.BeginInit();
                            image.CacheOption = BitmapCacheOption.OnLoad;
                            image.StreamSource = stream;
                            image.EndInit();
                            image.Freeze();
                        }
                        TypeImage = image;
                        FileName = !string.IsNullOrEmpty(_selectedFilePath)
                            ? $"Файл: {Path.GetFileName(_selectedFilePath)}"
                            : "Фото загружено";
                    }
                    catch (Exception ex)
                    {
                        ShowError($"Ошибка загрузки фото: {ex.Message}");
                        FileName = $"Ошибка: {ex.Message}";
                        TypeImage = null;
                    }
                }
                else
                {
                    TypeImage = null;
                    FileName = "";
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при обновлении превью фото: {ex.Message}");
            }
        }

        private void ExecuteSelectPhoto()
        {
            try
            {
                var openFileDialog = new OpenFileDialog
                {
                    Filter = "Изображения (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif",
                    Title = "Выберите фото номера",
                    Multiselect = false,
                    CheckFileExists = true,
                    CheckPathExists = true
                };

                if (openFileDialog.ShowDialog() == true)
                {
                    _selectedFilePath = openFileDialog.FileName;

                    try
                    {
                        // Проверяем размер файла
                        var fileInfo = new FileInfo(_selectedFilePath);
                        if (fileInfo.Length > 5 * 1024 * 1024)
                        {
                            ShowWarning("Размер файла не должен превышать 5MB");
                            return;
                        }

                        PhotoBytes = File.ReadAllBytes(_selectedFilePath);
                    }
                    catch (Exception ex)
                    {
                        ShowError($"Ошибка при загрузке фото: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при выборе файла: {ex.Message}");
            }
        }

        private void ExecuteClearPhoto()
        {
            try
            {
                PhotoBytes = null;
                _selectedFilePath = "";
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при удалении фото: {ex.Message}");
            }
        }

        private void ValidateForm()
        {
            CanSave = SelectedComfort != null &&
                     SelectedCapacity != null &&
                     Cost > 0;

            OnPropertyChanged(nameof(CanSave));
        }

        private void ExecuteSave()
        {
            try
            {
                if (!ValidateInput()) return;

                var typeRoomDto = new TypeRoomDTO
                {
                    Id = _originalTypeRoom?.Id ?? 0,
                    IdComfort = SelectedComfort.Id,
                    IdCapacity = SelectedCapacity.Id,
                    Cost = Cost,
                    Description = Description?.Trim(),
                    PhotoBytes = PhotoBytes
                };

                bool success;
                if (IsEditingMode)
                {
                    success = _service.UpdateTypeRoom(typeRoomDto);
                    if (success)
                    {
                        ShowInformation("Тип номера успешно обновлен", "Успех");
                    }
                }
                else
                {
                    success = _service.AddTypeRoom(typeRoomDto);
                    if (success)
                    {
                        ShowInformation("Тип номера успешно добавлен", "Успех");
                    }
                }

                if (success)
                {
                    DialogClosed?.Invoke(this, true);
                }
                else
                {
                    ShowError("Не удалось сохранить тип номера.\n\n" +
                             "Возможные причины:\n" +
                             "• Такой тип уже существует\n" +
                             "• Ошибка подключения к базе данных");
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при сохранении: {ex.Message}");
            }
        }

        private void ExecuteRestore()
        {
            try
            {
                if (_originalTypeRoom == null) return;

                var result = MessageBox.Show(
                    $"Вы уверены, что хотите восстановить тип номера?\n\n" +
                    $"Название: {_originalTypeRoom.FullName}\n" +
                    $"Дата удаления: {_originalTypeRoom.DeleteDate:dd.MM.yyyy}",
                    "Подтверждение восстановления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    var typeRoomDto = new TypeRoomDTO
                    {
                        Id = _originalTypeRoom.Id,
                        IdComfort = _originalTypeRoom.IdComfort,
                        IdCapacity = _originalTypeRoom.IdCapacity,
                        Cost = _originalTypeRoom.Cost,
                        Description = _originalTypeRoom.Description,
                        PhotoBytes = PhotoBytes
                    };

                    bool success = _service.UpdateTypeRoom(typeRoomDto);

                    if (success)
                    {
                        ShowInformation("Тип номера успешно восстановлен", "Успех");
                        DialogClosed?.Invoke(this, true);
                    }
                    else
                    {
                        ShowError("Не удалось восстановить тип номера.\n\n" +
                                 "Возможные причины:\n" +
                                 "• Уже существует активный тип с такими же характеристиками\n" +
                                 "• Ошибка подключения к базе данных");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при восстановлении: {ex.Message}");
            }
        }

        private void ExecuteCancel()
        {
            DialogClosed?.Invoke(this, false);
        }

        private bool ValidateInput()
        {
            if (SelectedComfort == null || SelectedCapacity == null)
            {
                ShowError("Заполните все обязательные поля");
                return false;
            }

            if (Cost <= 0)
            {
                ShowError("Введите корректную стоимость");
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