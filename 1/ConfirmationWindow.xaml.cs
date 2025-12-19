using _1.ViewModels;
using System.Windows;

namespace _1.Windows
{
    public partial class ConfirmationWindow : Window
    {
        public ConfirmationViewModel ViewModel { get; private set; }

        public ConfirmationWindow()
        {
            InitializeComponent();
            ViewModel = new ConfirmationViewModel();
            DataContext = ViewModel;

            // Подписываемся на изменение DialogResult
            ViewModel.PropertyChanged += ViewModel_PropertyChanged;
        }

        private void ViewModel_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ViewModel.DialogResult))
            {
                this.DialogResult = ViewModel.DialogResult;
                if (ViewModel.DialogResult == true)
                {
                    this.Close();
                }
            }
        }

        public void SetBookingInfo(int bookingId, string roomNumber, string period, int guests,
                                 decimal totalAmount, string discountInfo = null,
                                 System.Collections.Generic.Dictionary<string, (int Quantity, decimal Cost)> services = null)
        {
            ViewModel.SetBookingInfo(bookingId, roomNumber, period, guests, totalAmount, discountInfo, services);
        }

        protected override void OnClosed(System.EventArgs e)
        {
            // Отписываемся от события
            ViewModel.PropertyChanged -= ViewModel_PropertyChanged;
            base.OnClosed(e);
        }
    }
}