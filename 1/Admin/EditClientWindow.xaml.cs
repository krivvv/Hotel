using _1.ViewModels;
using BLL.DTO;
using System.Windows;

namespace _1.Admin
{
    public partial class EditClientWindow : Window
    {
        public UserDTO UpdatedClient => (DataContext as EditClientViewModel)?.UpdatedClient;

        public EditClientWindow(UserDTO client, string currentPassword = null)
        {
            InitializeComponent();
            DataContext = new EditClientViewModel(client, currentPassword);
            Loaded += EditClientWindow_Loaded;
        }

        private void EditClientWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Фокус на первое поле
            if (Content is FrameworkElement element)
            {
                var textBox = element.FindName("txtFIO") as System.Windows.Controls.TextBox;
                textBox?.Focus();
                textBox?.SelectAll();
            }
        }
    }
}