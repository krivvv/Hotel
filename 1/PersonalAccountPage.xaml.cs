using _1.ViewModels;
using BLL.DTO;
using System.Windows;
using System.Windows.Controls;

namespace _1.Pages
{
    public partial class PersonalAccountPage : Page
    {
        public PersonalAccountPage(UserDTO user)
        {
            InitializeComponent();

            // Создаем ViewModel
            var viewModel = new PersonalAccountViewModel(
                user,
                App.UserService,
                App.BookingService
            );
            this.DataContext = viewModel;
        }

        private void ProgressBarContainer_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (DataContext is PersonalAccountViewModel viewModel)
            {
                viewModel.ProgressContainerWidth = e.NewSize.Width;
            }
        }
    }
}