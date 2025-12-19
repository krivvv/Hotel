using System.Windows;
using _1.Admin.ViewModels;
using _1.ViewModels;

namespace _1.Admin
{
    public partial class EditBookingWindow2 : Window
    {
        private EditBookingViewModel2 _viewModel;

        public EditBookingWindow2(int bookingId)
        {
            InitializeComponent();
            _viewModel = new EditBookingViewModel2(bookingId);
            DataContext = _viewModel;

            // Подписка на события ViewModel
            _viewModel.OnSaveCompleted += (s, e) =>
            {
                DialogResult = true;
                Close();
            };

            _viewModel.OnCancelRequested += (s, e) =>
            {
                DialogResult = false;
                Close();
            };
        }
    }
}