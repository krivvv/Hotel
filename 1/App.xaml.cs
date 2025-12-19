
////using BLL.Services;
////using System;
////using System.Windows;

////namespace _1
////{
////    public partial class App : Application
////    {
////        public static UserService UserService { get; private set; }
////        public static BookingService BookingService { get; private set; }
////        public static RoomService RoomService { get; private set; }
////        public static ServiceService ServiceService { get; private set; }
////        public static BLL.DTO.UserDTO CurrentUser { get; private set; }

////        private void Application_Startup(object sender, StartupEventArgs e)
////        {
////            try
////            {
////                // Инициализация сервисов
////                UserService = new UserService();
////                BookingService = new BookingService();
////                RoomService = new RoomService();
////                ServiceService = new ServiceService();

////                // Получаем тестового пользователя через сервис
////                CurrentUser = UserService.GetFirstClientUser();

////                if (CurrentUser == null)
////                {
////                    MessageBox.Show("Не удалось загрузить пользователя.", "Ошибка",
////                        MessageBoxButton.OK, MessageBoxImage.Error);
////                    Shutdown();
////                    return;
////                }

////                var mainWindow = new MainWindow();
////                mainWindow.Show();
////            }
////            catch (Exception ex)
////            {
////                MessageBox.Show($"Ошибка при запуске приложения: {ex.Message}", "Ошибка",
////                    MessageBoxButton.OK, MessageBoxImage.Error);
////                Shutdown();
////            }
////        }
////    }
////}
//using BLL.Services;
//using System;
//using System.Windows;

//namespace _1
//{
//    public partial class App : Application
//    {
//        public static UserService UserService { get; private set; }
//        public static BookingService BookingService { get; private set; }
//        public static RoomService RoomService { get; private set; }
//        public static ServiceService ServiceService { get; private set; }
//        public static BLL.DTO.UserDTO CurrentUser { get; private set; }

//        private void Application_Startup(object sender, StartupEventArgs e)
//        {
//            try
//            {
//                // Инициализация сервисов
//                UserService = new UserService();
//                BookingService = new BookingService();
//                RoomService = new RoomService();
//                ServiceService = new ServiceService();

//                // Получаем пользователя с ID = 8 через сервис
//                CurrentUser = UserService.GetUserById(11);

//                if (CurrentUser == null)
//                {
//                    MessageBox.Show("Пользователь с ID 8 не найден.", "Ошибка",
//                        MessageBoxButton.OK, MessageBoxImage.Error);
//                    Shutdown();
//                    return;
//                }

//                var mainWindow = new MainWindow();
//                mainWindow.Show();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Ошибка при запуске приложения: {ex.Message}", "Ошибка",
//                    MessageBoxButton.OK, MessageBoxImage.Error);
//                Shutdown();
//            }
//        }
//    }
//}
using BLL.Services;
using System;
using System.Windows;

namespace _1
{
    public partial class App : Application
    {
        public static AuthService AuthService { get; private set; }
        public static TypeRoomService TypeRoomService { get; private set; }
        public static UserService UserService { get; private set; }
        public static BookingService BookingService { get; private set; }
        public static RoomService RoomService { get; private set; }
        public static ServiceService ServiceService { get; private set; }
        public static BLL.DTO.UserDTO CurrentUser { get; set; }

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            try
            {
                // Инициализация сервисов
                AuthService = new AuthService();
                TypeRoomService = new TypeRoomService();
                UserService = new UserService();
                BookingService = new BookingService();
                RoomService = new RoomService();
                ServiceService = new ServiceService();

                // Показываем окно входа
                var loginWindow = new LoginWindow();
                loginWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при запуске приложения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
            }
        }
    }
}