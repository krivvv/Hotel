using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using _1.ViewModels; 

namespace _1.ViewModels
{
    public class ConfirmationViewModel : INotifyPropertyChanged
    {
        private string _bookingId;
        private string _roomNumber;
        private string _period;
        private string _guests;
        private string _totalAmount;
        private string _discountInfo;
        private Visibility _discountVisibility = Visibility.Collapsed;
        private Visibility _servicesVisibility = Visibility.Collapsed;
        private List<string> _servicesList;

        public ICommand OkCommand { get; private set; }

        // Свойство для передачи результата диалога
        private bool? _dialogResult;
        public bool? DialogResult
        {
            get => _dialogResult;
            set
            {
                _dialogResult = value;
                OnPropertyChanged();
            }
        }

        public ConfirmationViewModel()
        {
            // Используем RelayCommand без параметра
            OkCommand = new RelayCommand(() =>
            {
                DialogResult = true;
            });
        }

        public string BookingId
        {
            get => _bookingId;
            set
            {
                _bookingId = value;
                OnPropertyChanged();
            }
        }

        public string RoomNumber
        {
            get => _roomNumber;
            set
            {
                _roomNumber = value;
                OnPropertyChanged();
            }
        }

        public string Period
        {
            get => _period;
            set
            {
                _period = value;
                OnPropertyChanged();
            }
        }

        public string Guests
        {
            get => _guests;
            set
            {
                _guests = value;
                OnPropertyChanged();
            }
        }

        public string TotalAmount
        {
            get => _totalAmount;
            set
            {
                _totalAmount = value;
                OnPropertyChanged();
            }
        }

        public string DiscountInfo
        {
            get => _discountInfo;
            set
            {
                _discountInfo = value;
                OnPropertyChanged();
            }
        }

        public Visibility DiscountVisibility
        {
            get => _discountVisibility;
            set
            {
                _discountVisibility = value;
                OnPropertyChanged();
            }
        }

        public Visibility ServicesVisibility
        {
            get => _servicesVisibility;
            set
            {
                _servicesVisibility = value;
                OnPropertyChanged();
            }
        }

        public List<string> ServicesList
        {
            get => _servicesList;
            set
            {
                _servicesList = value;
                OnPropertyChanged();
            }
        }

        public void SetBookingInfo(int bookingId, string roomNumber, string period, int guests,
                                 decimal totalAmount, string discountInfo = null,
                                 Dictionary<string, (int Quantity, decimal Cost)> services = null)
        {
            BookingId = $"#{bookingId}";
            RoomNumber = roomNumber;
            Period = period;
            Guests = $"{guests} гостей";
            TotalAmount = $"{totalAmount:N0} руб.";

            if (!string.IsNullOrEmpty(discountInfo))
            {
                DiscountVisibility = Visibility.Visible;
                DiscountInfo = discountInfo;
            }

            if (services != null && services.Count > 0)
            {
                ServicesVisibility = Visibility.Visible;

                var serviceList = new List<string>();
                foreach (var service in services)
                {
                    serviceList.Add($"{service.Key} ×{service.Value.Quantity} - {service.Value.Cost:N0} руб.");
                }
                ServicesList = serviceList;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}