using System.Windows.Controls;
using _1.Admin.ViewModels;
using BLL.DTO;

namespace _1.Admin
{
    public partial class ReportsPage : Page
    {
        private ReportViewModel _viewModel;

        public ReportsPage(UserDTO currentUser)
        {
            InitializeComponent();

            // Создание ViewModel
            _viewModel = new ReportViewModel();

            // Установка DataContext
            this.DataContext = _viewModel;
        }
    }
}