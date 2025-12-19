using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using BLL.DTO;
using BLL.Services;
using _1.Admin.ViewModels;

namespace _1.Admin
{
    public partial class TypeRoomEditDialog : Window
    {
        private TypeRoomEditViewModel ViewModel => (TypeRoomEditViewModel)DataContext;

        public TypeRoomEditDialog(TypeRoomService service, TypeRoomDTO typeRoom)
        {
            InitializeComponent();
            DataContext = new TypeRoomEditViewModel(service, typeRoom);
            ViewModel.DialogClosed += OnDialogClosed;
        }

        private void OnDialogClosed(object sender, bool? result)
        {
            DialogResult = result;
            Close();
        }

        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }
    }
}