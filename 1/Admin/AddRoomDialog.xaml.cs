using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using BLL.Services;
using _1.Admin.ViewModels;

namespace _1.Admin
{
    public partial class AddRoomDialog : Window
    {
        private AddRoomViewModel ViewModel => (AddRoomViewModel)DataContext;

        public AddRoomDialog(RoomService roomService, TypeRoomService typeRoomService)
        {
            InitializeComponent();
            DataContext = new AddRoomViewModel(roomService, typeRoomService);
            ViewModel.DialogClosed += OnDialogClosed;
        }

        private void OnDialogClosed(object sender, bool? result)
        {
            DialogResult = result;
            Close();
        }

        // Обработчик валидации чисел
        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }
    }
}