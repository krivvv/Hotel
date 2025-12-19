using System.Windows;
using _1.Admin.ViewModels;

namespace _1.Admin
{
    public partial class AddClientWindow : Window
    {
        // Публичное свойство для обратной совместимости с вашим текущим кодом
        public BLL.DTO.UserDTO NewClient => ViewModel?.NewClient;

        private AddClientViewModel ViewModel => (AddClientViewModel)DataContext;

        public AddClientWindow()
        {
            InitializeComponent();
            DataContext = new AddClientViewModel();
            ViewModel.DialogClosed += OnDialogClosed;

            Loaded += (s, e) => txtFIO.Focus();
        }

        private void OnDialogClosed(object sender, bool? result)
        {
            DialogResult = result;
            Close();
        }

        // Альтернативный метод получения клиента (опционально)
        public BLL.DTO.UserDTO GetNewClient()
        {
            return ViewModel?.NewClient;
        }
    }
}