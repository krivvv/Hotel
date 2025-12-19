using _1.ViewModels;
using BLL.DTO;
using System.Windows;
using System.Windows.Controls;

namespace _1.Pages
{
    public partial class BookRoomPage : Page
    {
        public BookRoomPage(UserDTO user)
        {
            InitializeComponent();

            // Создаем ViewModel и устанавливаем ее как DataContext
            var viewModel = new BookRoomViewModel(
                user,
                App.TypeRoomService,
                App.RoomService,
                App.ServiceService,
                App.UserService,
                App.BookingService
            );
            this.DataContext = viewModel;
        }
    }
}