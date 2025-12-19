// AdminBookingsPage2.xaml.cs
using System.Windows.Controls;
using BLL.DTO;
using _1.Admin.ViewModels;

namespace _1.Admin
{
    public partial class AdminBookingsPage2 : Page
    {
        public AdminBookingsPage2(UserDTO currentUser)
        {
            InitializeComponent();
            DataContext = new AdminBookingsViewModel2(currentUser);
        }
    }
}