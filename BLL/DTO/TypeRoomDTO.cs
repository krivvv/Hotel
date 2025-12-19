using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace BLL.DTO
{
    public class TypeRoomDTO : INotifyPropertyChanged
    {
        private string _description;
        private int _cost;
        private byte[] _photoBytes;
        private decimal _totalForStay;
        private ImageSource _photo;
        private bool _isSelected;

        public int Id { get; set; }
        public string ComfortName { get; set; }
        public string CapacityName { get; set; }
        public int IdComfort { get; set; }
        public int IdCapacity { get; set; }

        // Стоимость номера за сутки
        public int Cost
        {
            get => _cost;
            set
            {
                if (_cost != value)
                {
                    _cost = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(CostDisplay));
                    OnPropertyChanged(nameof(TotalForStay));
                }
            }
        }

        // Отформатированная стоимость для отображения
        public string CostDisplay => $"{Cost:N0} руб./сутки";

        // Описание номера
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

        // Байтовое представление фото
        public byte[] PhotoBytes
        {
            get => _photoBytes;
            set
            {
                if (_photoBytes != value)
                {
                    _photoBytes = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(HasPhoto));
                    OnPropertyChanged(nameof(PhotoStatus));

                    // Автоматически обновляем фото при изменении байтов
                    UpdatePhotoFromBytes();
                }
            }
        }

        private string _photoPath;

        // Путь к фото (если используется файловая система)
        public string PhotoPath
        {
            get => _photoPath;
            set
            {
                if (_photoPath != value)
                {
                    _photoPath = value;
                    OnPropertyChanged();
                }
            }
        }

        // Изображение для отображения в UI
        public ImageSource Photo
        {
            get => _photo;
            private set
            {
                if (_photo != value)
                {
                    _photo = value;
                    OnPropertyChanged();
                }
            }
        }

        // Флаг наличия фото
        public bool HasPhoto => PhotoBytes != null && PhotoBytes.Length > 0;

        // Статус фото для отображения
        public string PhotoStatus => HasPhoto ? "Фото загружено" : "Фото отсутствует";

        // Даты создания и удаления
        public DateTime? CreateDate { get; set; }
        public DateTime? DeleteDate { get; set; }

        // Активен ли тип номера
        public bool IsActive => DeleteDate == null;

        // Статус для отображения
        public string Status => IsActive ? "Активен" : "Удален";

        // Полное название типа номера
        public string FullName => $"{ComfortName} ({CapacityName})";

        // Количество номеров данного типа (опционально)
        public int RoomCount { get; set; }

        // Выбран ли данный тип номера пользователем
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(SelectionButtonText));
                    OnPropertyChanged(nameof(IsSelectedDisplay));
                }
            }
        }

        // Текст для отображения состояния выбора
        public string IsSelectedDisplay => IsSelected ? "Выбран" : "Не выбран";

        // Общая стоимость за все дни проживания
        public decimal TotalForStay
        {
            get => _totalForStay;
            set
            {
                if (_totalForStay != value)
                {
                    _totalForStay = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(TotalForStayDisplay));
                }
            }
        }

        // Отформатированная общая стоимость
        public string TotalForStayDisplay => $"{TotalForStay:N0} руб.";

        // Текст кнопки выбора
        public string SelectionButtonText => IsSelected ? "✓ Выбран" : "✅ Выбрать номер";

        // Метод для обновления фото из байтового массива
        public void UpdatePhotoFromBytes()
        {
            if (PhotoBytes != null && PhotoBytes.Length > 0)
            {
                try
                {
                    var bitmapImage = new BitmapImage();
                    using (var stream = new System.IO.MemoryStream(PhotoBytes))
                    {
                        bitmapImage.BeginInit();
                        bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                        bitmapImage.StreamSource = stream;
                        bitmapImage.EndInit();
                    }
                    Photo = bitmapImage;
                }
                catch (Exception)
                {
                    // В случае ошибки загрузки фото, устанавливаем null
                    Photo = null;
                }
            }
            else
            {
                Photo = null;
            }
        }

        // Метод для расчета общей стоимости на основе количества ночей
        public void CalculateTotalForStay(int nights)
        {
            TotalForStay = Cost * nights;
        }

        // Метод для сброса состояния выбора
        public void ResetSelection()
        {
            IsSelected = false;
            TotalForStay = 0;
        }

        // Метод для клонирования объекта (опционально)
        public TypeRoomDTO Clone()
        {
            return new TypeRoomDTO
            {
                Id = this.Id,
                ComfortName = this.ComfortName,
                CapacityName = this.CapacityName,
                IdComfort = this.IdComfort,
                IdCapacity = this.IdCapacity,
                Cost = this.Cost,
                Description = this.Description,
                PhotoBytes = this.PhotoBytes,
                PhotoPath = this.PhotoPath,
                CreateDate = this.CreateDate,
                DeleteDate = this.DeleteDate,
                RoomCount = this.RoomCount,
                IsSelected = this.IsSelected,
                TotalForStay = this.TotalForStay
            };
        }

        // Событие для уведомления об изменениях свойств
        public event PropertyChangedEventHandler PropertyChanged;

        // Метод для вызова события PropertyChanged
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        // Переопределение метода ToString для удобства отладки
        public override string ToString()
        {
            return $"{FullName} - {CostDisplay}";
        }

        // Метод для проверки равенства объектов
        public override bool Equals(object obj)
        {
            if (obj is TypeRoomDTO other)
            {
                return Id == other.Id;
            }
            return false;
        }

        // Переопределение GetHashCode
        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }

        // Статический метод для создания пустого объекта
        public static TypeRoomDTO Empty()
        {
            return new TypeRoomDTO
            {
                Id = 0,
                ComfortName = "Не указано",
                CapacityName = "Не указано",
                Cost = 0,
                Description = "Описание отсутствует"
            };
        }

        // Метод для проверки, является ли объект пустым
        public bool IsEmpty()
        {
            return Id == 0 && string.IsNullOrEmpty(ComfortName) && string.IsNullOrEmpty(CapacityName);
        }
    }
}