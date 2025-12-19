using System.Windows;
using System.Windows.Controls;
using _1.Admin.ViewModels;
using BLL.DTO;



namespace _1.Admin
{
    public partial class TypeRoomsPage : Page
    {
        
        private UserDTO _currentUser;

        public TypeRoomsPage(UserDTO currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
            DataContext = new TypeRoomViewModel();
        }
    }
}