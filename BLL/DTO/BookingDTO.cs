//using System;
//using System.ComponentModel;

//namespace BLL.DTO
//{
//    public class BookingDTO : INotifyPropertyChanged
//    {
//        private string _statusColor;
//        private bool _canEdit;
//        private bool _canCancel;

//        public int Id { get; set; }
//        public int UserId { get; set; }
//        public int RoomId { get; set; }
//        public DateTime ArrivalDate { get; set; }
//        public DateTime DepartureDate { get; set; }
//        public decimal FinalCost { get; set; }
//        public string StatusName { get; set; }
//        public string RoomInfo { get; set; }
//        public string GuestInfo { get; set; }
//        public string ServicesInfo { get; set; }
//        public string RoomType { get; set; }
//        public int? RoomNumber { get; set; }
//        public int? Floor { get; set; }
//        public string ComfortLevel { get; set; }
//        public string Capacity { get; set; }

//        // Вычисляемые свойства
//        public string DateRange => $"{ArrivalDate:dd.MM.yyyy} - {DepartureDate:dd.MM.yyyy}";
//        public string TotalCost => $"{FinalCost:N0} руб.";
//        public string NightsCount => $"{(DepartureDate - ArrivalDate).Days} ночей";
//        public string DateWithRoomType => $"{DateRange} • {RoomType}";

//        // Свойства для отображения
//        public string StatusColor
//        {
//            get => _statusColor;
//            set
//            {
//                if (_statusColor != value)
//                {
//                    _statusColor = value;
//                    OnPropertyChanged(nameof(StatusColor));
//                }
//            }
//        }

//        public bool CanEdit
//        {
//            get => _canEdit;
//            set
//            {
//                if (_canEdit != value)
//                {
//                    _canEdit = value;
//                    OnPropertyChanged(nameof(CanEdit));
//                }
//            }
//        }

//        public bool CanCancel
//        {
//            get => _canCancel;
//            set
//            {
//                if (_canCancel != value)
//                {
//                    _canCancel = value;
//                    OnPropertyChanged(nameof(CanCancel));
//                }
//            }
//        }

//        public event PropertyChangedEventHandler PropertyChanged;

//        protected virtual void OnPropertyChanged(string propertyName)
//        {
//            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
//        }
//    }
//}
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BLL.DTO
{
    public class BookingDTO : INotifyPropertyChanged
    {
        private string _statusColor;
        private bool _canEdit;
        private bool _canCancel;
        private decimal _finalCost;
        private string _servicesInfo;
        private string _statusName;

        public int Id { get; set; }
        public int UserId { get; set; }
        public int RoomId { get; set; }
        public DateTime ArrivalDate { get; set; }
        public DateTime DepartureDate { get; set; }

        public decimal FinalCost
        {
            get => _finalCost;
            set
            {
                if (_finalCost != value)
                {
                    _finalCost = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(TotalCost)); // Обновляем зависимое свойство
                }
            }
        }

        public string StatusName
        {
            get => _statusName;
            set
            {
                if (_statusName != value)
                {
                    _statusName = value;
                    OnPropertyChanged();
                    // Автоматически обновляем вычисляемые свойства
                    UpdateComputedProperties();
                }
            }
        }

        public string RoomInfo { get; set; }
        public string GuestInfo { get; set; }

        public string ServicesInfo
        {
            get => _servicesInfo;
            set
            {
                if (_servicesInfo != value)
                {
                    _servicesInfo = value;
                    OnPropertyChanged();
                }
            }
        }

        public string RoomType { get; set; }
        public int? RoomNumber { get; set; }
        public int? Floor { get; set; }
        public string ComfortLevel { get; set; }
        public string Capacity { get; set; }

        // Вычисляемые свойства
        public string DateRange => $"{ArrivalDate:dd.MM.yyyy} - {DepartureDate:dd.MM.yyyy}";
        public string TotalCost => $"{FinalCost:N0} руб.";
        public string NightsCount => $"{(DepartureDate - ArrivalDate).Days} ночей";
        public string DateWithRoomType => $"{DateRange} • {RoomType}";

        // Свойства для отображения
        public string StatusColor
        {
            get
            {
                // Вычисляем цвет на основе статуса
                if (string.IsNullOrEmpty(StatusName)) return "#95a5a6";

                switch (StatusName)
                {
                    case "Подтверждено": return "#27ae60";
                    case "Активно": return "#e67e22";
                    case "Завершено": return "#95a5a6";
                    case "Отменено": return "#e74c3c";
                    default: return "#95a5a6";
                }
            }
            set
            {
                if (_statusColor != value)
                {
                    _statusColor = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool CanEdit
        {
            get => StatusName == "Подтверждено" || StatusName == "Активно";
            set
            {
                if (_canEdit != value)
                {
                    _canEdit = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool CanCancel
        {
            get => StatusName == "Подтверждено" || StatusName == "Активно";
            set
            {
                if (_canCancel != value)
                {
                    _canCancel = value;
                    OnPropertyChanged();
                }
            }
        }

        // Метод для обновления вычисляемых свойств
        private void UpdateComputedProperties()
        {
            OnPropertyChanged(nameof(StatusColor));
            OnPropertyChanged(nameof(CanEdit));
            OnPropertyChanged(nameof(CanCancel));
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}