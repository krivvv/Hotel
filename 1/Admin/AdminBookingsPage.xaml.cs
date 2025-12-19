using System.Windows.Controls;
using BLL.DTO;
using _1.Admin.ViewModels;

namespace _1.Admin
{
    public partial class AdminBookingsPage : Page
    {
        public AdminBookingsPage(UserDTO currentUser)
        {
            InitializeComponent();

            // Создаем ViewModel с передачей текущего пользователя
            var viewModel = new AdminBookingsViewModel(currentUser);
            DataContext = viewModel;
        }
    }
}