////using System.ComponentModel;
////using System.Runtime.CompilerServices;

////namespace BLL.DTO
////{
////    public class ServiceDTO : INotifyPropertyChanged
////    {
////        private int _count;
////        private int _quantity;

////        public int Id { get; set; }
////        public string Name { get; set; }
////        public int Cost { get; set; }

////        // Оригинальное свойство (возможно используется в других местах)
////        //public int Count
////        //{
////        //    get => _count;
////        //    set
////        //    {
////        //        _count = value;
////        //        OnPropertyChanged();
////        //        OnPropertyChanged(nameof(TotalCost));
////        //    }
////        //}

////        //// Новое свойство для MVVM бронирования
////        //public int Quantity
////        //{
////        //    get => _quantity;
////        //    set
////        //    {
////        //        _quantity = value;
////        //        OnPropertyChanged();
////        //        OnPropertyChanged(nameof(TotalCost));
////        //        OnPropertyChanged(nameof(ServiceTotalCost));
////        //    }
////        //}

////        public decimal DiscountedCost { get; set; }
////        public decimal TotalDiscountedCost => DiscountedCost * Count;

////        // Общая стоимость (для оригинального использования)
////        public int TotalCost => Cost * Count;

////        // Общая стоимость для услуг (для MVVM бронирования)
////        //public int ServiceTotalCost => Cost * Quantity;

////        public bool IsActive { get; set; } = true;

////        // Используем bool вместо Visibility
////        public bool ShowDeleteButton => IsActive;
////        public bool ShowRestoreButton => !IsActive;
////        public string StatusText => IsActive ? "Активна" : "Удалена";

////        public bool IsSelected { get; set; }

////        //public event PropertyChangedEventHandler PropertyChanged;

////        //protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
////        //{
////        //    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
////        //}

////        // Метод для сброса количества
////        public void ResetQuantity()
////        {
////            Quantity = 0;
////        }
////        public int Quantity
////        {
////            get => _quantity;
////            set
////            {
////                _quantity = value;
////                _count = value; // Синхронизируем
////                OnPropertyChanged();
////                OnPropertyChanged(nameof(Count));
////                OnPropertyChanged(nameof(TotalCost));
////                OnPropertyChanged(nameof(ServiceTotalCost));
////            }
////        }

////        public int Count
////        {
////            get => _count;
////            set
////            {
////                _count = value;
////                _quantity = value; // Синхронизируем
////                OnPropertyChanged();
////                OnPropertyChanged(nameof(Quantity));
////                OnPropertyChanged(nameof(TotalCost));
////            }
////        }
////        public decimal ServiceTotalCost => (decimal)Cost * Quantity;
////        public event PropertyChangedEventHandler PropertyChanged;

////        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
////        {
////            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
////            // Также уведомляем об изменении ServiceTotalCost при изменении Quantity или Cost
////            if (propertyName == nameof(Quantity) || propertyName == nameof(Cost))
////            {
////                OnPropertyChanged(nameof(ServiceTotalCost));
////            }
////        }
////    }
////}
//using System.ComponentModel;
//using System.Runtime.CompilerServices;

//namespace BLL.DTO
//{
//    public class ServiceDTO : INotifyPropertyChanged
//    {
//        private int _quantity;

//        public int Id { get; set; }
//        public string Name { get; set; }
//        public int Cost { get; set; }

//        // Унифицированное свойство для количества (используется везде)
//        public int Quantity
//        {
//            get => _quantity;
//            set
//            {
//                _quantity = value;
//                OnPropertyChanged();
//                OnPropertyChanged(nameof(TotalCost));
//                OnPropertyChanged(nameof(ServiceTotalCost));
//                OnPropertyChanged(nameof(TotalDiscountedCost));
//            }
//        }

//        // Alias для Quantity для обратной совместимости
//        public int Count
//        {
//            get => Quantity;
//            set => Quantity = value;
//        }

//        public decimal DiscountedCost { get; set; }
//        public decimal TotalDiscountedCost => DiscountedCost * Quantity;

//        // Общая стоимость (для всех использований)
//        public int TotalCost => Cost * Quantity;

//        // Общая стоимость для услуг (для MVVM бронирования)
//        public decimal ServiceTotalCost => (decimal)Cost * Quantity;

//        public bool IsActive { get; set; } = true;

//        // Используем bool вместо Visibility
//        public bool ShowDeleteButton => IsActive;
//        public bool ShowRestoreButton => !IsActive;
//        public string StatusText => IsActive ? "Активна" : "Удалена";

//        public bool IsSelected { get; set; }

//        public event PropertyChangedEventHandler PropertyChanged;

//        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
//        {
//            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
//        }
//        // Добавляем свойство Description
//        private string _description;
//        public string Description
//        {
//            get => _description;
//            set
//            {
//                if (_description != value)
//                {
//                    _description = value;
//                    OnPropertyChanged();
//                }
//            }
//        }
//        // Метод для сброса количества
//        public void ResetQuantity()
//        {
//            Quantity = 0;
//        }
//    }
//}
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BLL.DTO
{
    public class ServiceDTO : INotifyPropertyChanged
    {
        private int _quantity;
        private decimal _discountedCost;
        private string _description;

        public int Id { get; set; }
        public string Name { get; set; }
        public int Cost { get; set; }

        // Унифицированное свойство для количества (используется везде)
        public int Quantity
        {
            get => _quantity;
            set
            {
                if (_quantity != value)
                {
                    _quantity = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(Count));
                    OnPropertyChanged(nameof(TotalCost));
                    OnPropertyChanged(nameof(ServiceTotalCost));
                    OnPropertyChanged(nameof(TotalDiscountedCost));
                }
            }
        }

        // Alias для Quantity для обратной совместимости
        public int Count
        {
            get => Quantity;
            set => Quantity = value;
        }

        public decimal DiscountedCost
        {
            get => _discountedCost;
            set
            {
                if (_discountedCost != value)
                {
                    _discountedCost = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(TotalDiscountedCost));
                }
            }
        }

        public decimal TotalDiscountedCost => DiscountedCost * Quantity;

        // Общая стоимость (для всех использований)
        public int TotalCost => Cost * Quantity;

        // Общая стоимость для услуг (для MVVM бронирования)
        public decimal ServiceTotalCost => (decimal)Cost * Quantity;

        public bool IsActive { get; set; } = true;

        // Используем bool вместо Visibility
        public bool ShowDeleteButton => IsActive;
        public bool ShowRestoreButton => !IsActive;
        public string StatusText => IsActive ? "Активна" : "Удалена";

        public bool IsSelected { get; set; }

        // Добавляем свойство Description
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

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        // Метод для сброса количества
        public void ResetQuantity()
        {
            Quantity = 0;
        }

    }
}