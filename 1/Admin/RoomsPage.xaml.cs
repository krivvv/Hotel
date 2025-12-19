using System.Windows.Controls;
using BLL.DTO;
using _1.Admin.ViewModels;
using _1.ViewModels;

namespace _1.Admin
{
    public partial class RoomsPage : Page
    {
        private RoomViewModel _viewModel;

        public RoomsPage(UserDTO currentUser)
        {
            InitializeComponent();
            _viewModel = new RoomViewModel(currentUser);
            DataContext = _viewModel;
        }
    }
}