using _1.ViewModels;
using BLL.DTO;
using System.Windows.Controls;

namespace _1.Pages
{
    public partial class MyBookingsPage : Page
    {
        public MyBookingsPage(UserDTO user)
        {
            InitializeComponent();

            // Создаем ViewModel и устанавливаем ее как DataContext
            var viewModel = new MyBookingsViewModel(
                user,
                App.BookingService
            );
            this.DataContext = viewModel;
        }
    }
}