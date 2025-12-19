using _1.ViewModels;
using BLL.Services;
using System.Windows;

namespace _1.Pages
{
    public partial class EditBookingWindow : Window
    {
        public EditBookingWindow(int bookingId)
        {
            InitializeComponent();

            // Создаем ViewModel и устанавливаем ее как DataContext
            var viewModel = new EditBookingViewModel(
                bookingId,
                App.BookingService,
                App.RoomService,
                App.ServiceService,
                App.UserService
            );
            this.DataContext = viewModel;
        }
    }
}