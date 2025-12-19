using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using BLL.DTO;
using BLL.Services;
using _1.Admin.ViewModels;

namespace _1.Admin
{
    public partial class EditRoomDialog : Window
    {
        private EditRoomViewModel ViewModel => (EditRoomViewModel)DataContext;

        public EditRoomDialog(RoomService roomService, TypeRoomService typeRoomService, RoomDTO room)
        {
            InitializeComponent();
            DataContext = new EditRoomViewModel(roomService, typeRoomService, room);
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