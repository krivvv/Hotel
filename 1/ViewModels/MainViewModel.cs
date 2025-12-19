using BLL.DTO;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace _1.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private UserDTO _currentUser;
        private string _userName;
        private string _userRole;
        private string _currentPageTitle;
        private string _currentPageDescription;
        private Brush _roleBadgeColor;
        private Visibility _clientMenuVisibility;
        private Visibility _adminMenuVisibility;

        public ICommand NavigateCommand { get; private set; }
        public ICommand LogoutCommand { get; private set; }
        public ICommand LoadedCommand { get; private set; }

        public MainViewModel()
        {
            _currentUser = App.CurrentUser;
            NavigateCommand = new RelayCommand<string>(NavigateToPage);
            LogoutCommand = new RelayCommand(Logout);
            LoadedCommand = new RelayCommand(OnLoaded);

            InitializeUserData();
        }

        public string UserName
        {
            get => _userName;
            set
            {
                _userName = value;
                OnPropertyChanged();
            }
        }

        public string UserRole
        {
            get => _userRole;
            set
            {
                _userRole = value;
                OnPropertyChanged();
            }
        }

        public Brush RoleBadgeColor
        {
            get => _roleBadgeColor;
            set
            {
                _roleBadgeColor = value;
                OnPropertyChanged();
            }
        }

        public string CurrentPageTitle
        {
            get => _currentPageTitle;
            set
            {
                _currentPageTitle = value;
                OnPropertyChanged();
            }
        }

        public string CurrentPageDescription
        {
            get => _currentPageDescription;
            set
            {
                _currentPageDescription = value;
                OnPropertyChanged();
            }
        }

        public Visibility ClientMenuVisibility
        {
            get => _clientMenuVisibility;
            set
            {
                _clientMenuVisibility = value;
                OnPropertyChanged();
            }
        }

        public Visibility AdminMenuVisibility
        {
            get => _adminMenuVisibility;
            set
            {
                _adminMenuVisibility = value;
                OnPropertyChanged();
            }
        }

        private void OnLoaded()
        {
            SetupNavigationBasedOnRole();
        }

        private void InitializeUserData()
        {
            if (_currentUser != null)
            {
                UserName = _currentUser.FIO;
                UserRole = _currentUser.RoleName;

                // Определяем цвет бейджа в зависимости от роли
                if (_currentUser.RoleName == "Администратор")
                {
                    RoleBadgeColor = new SolidColorBrush(Color.FromRgb(231, 76, 60)); // Красный
                }
                else if (_currentUser.RoleName == "Сотрудник")
                {
                    RoleBadgeColor = new SolidColorBrush(Color.FromRgb(241, 196, 15)); // Желтый
                }
                else // Клиент
                {
                    RoleBadgeColor = new SolidColorBrush(Color.FromRgb(39, 174, 96)); // Зеленый
                }
            }
        }

        private void SetupNavigationBasedOnRole()
        {
            if (_currentUser == null)
            {
                MessageBox.Show("Ошибка: пользователь не авторизован", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                OnWindowCloseRequested?.Invoke();
                return;
            }

            // Определяем роли, которые считаются административными
            bool isAdmin = _currentUser.RoleName == "Администратор" ||
                          _currentUser.RoleName == "Сотрудник";

            // Показываем соответствующее меню
            if (isAdmin)
            {
                ClientMenuVisibility = Visibility.Collapsed;
                AdminMenuVisibility = Visibility.Visible;
                NavigateToPage("clients");
            }
            else
            {
                ClientMenuVisibility = Visibility.Visible;
                AdminMenuVisibility = Visibility.Collapsed;
                NavigateToPage("personal");
            }
        }

        private void NavigateToPage(string pageType)
        {
            try
            {
                bool isAdmin = _currentUser?.RoleName == "Администратор" ||
                              _currentUser?.RoleName == "Сотрудник";

                // Проверяем доступ к странице в зависимости от роли
                if (!isAdmin && (pageType == "clients" || pageType == "rooms" ||
                    pageType == "roomtypes" || pageType == "services" ||
                    pageType == "bookings_admin" || pageType == "bookings_admin2" ||
                    pageType == "reports"))
                {
                    MessageBox.Show("У вас нет доступа к этой странице", "Доступ запрещен",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                switch (pageType)
                {
                    case "personal":
                        CurrentPageTitle = "Личный кабинет";
                        CurrentPageDescription = "Управление вашим личным кабинетом";
                        OnPageNavigationRequested?.Invoke(new Pages.PersonalAccountPage(_currentUser));
                        break;
                    case "book":
                        CurrentPageTitle = "Бронирование номера";
                        CurrentPageDescription = "Поиск и бронирование доступных номеров";
                        OnPageNavigationRequested?.Invoke(new Pages.BookRoomPage(_currentUser));
                        break;
                    case "bookings":
                        CurrentPageTitle = "Мои бронирования";
                        CurrentPageDescription = "Просмотр и управление вашими бронированиями";
                        OnPageNavigationRequested?.Invoke(new Pages.MyBookingsPage(_currentUser));
                        break;
                    case "clients":
                        CurrentPageTitle = "Управление клиентами";
                        CurrentPageDescription = "Просмотр и редактирование данных клиентов";
                        OnPageNavigationRequested?.Invoke(new Admin.ClientsPage(_currentUser));
                        break;
                    case "rooms":
                        CurrentPageTitle = "Управление номерами";
                        CurrentPageDescription = "Просмотр и управление номерами отеля";
                        OnPageNavigationRequested?.Invoke(new Admin.RoomsPage(_currentUser));
                        break;
                    case "roomtypes":
                        CurrentPageTitle = "Управление типами номеров";
                        CurrentPageDescription = "Управление типами номеров отеля";
                        OnPageNavigationRequested?.Invoke(new Admin.TypeRoomsPage(_currentUser));
                        break;
                    case "services":
                        CurrentPageTitle = "Услуги";
                        CurrentPageDescription = "Управление дополнительными услугами";
                        OnPageNavigationRequested?.Invoke(new Admin.ServicesPage(_currentUser));
                        break;
                    case "bookings_admin":
                        CurrentPageTitle = "Бронирование";
                        CurrentPageDescription = "Поиск и бронирование доступных номеров";
                        OnPageNavigationRequested?.Invoke(new Admin.AdminBookingsPage(_currentUser));
                        break;
                    case "bookings_admin2":
                        CurrentPageTitle = "Все бронирования";
                        CurrentPageDescription = "Поиск и управление бронированиями";
                        OnPageNavigationRequested?.Invoke(new Admin.AdminBookingsPage2(_currentUser));
                        break;
                    case "reports":
                        CurrentPageTitle = "Отчеты";
                        CurrentPageDescription = "Просмотр отчетов и статистики";
                        OnPageNavigationRequested?.Invoke(new Admin.ReportsPage(_currentUser));
                        break;
                }

                // Обновляем активную кнопку через событие
                OnActiveButtonChanged?.Invoke(pageType);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке страницы: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Logout()
        {
            var result = MessageBox.Show("Вы действительно хотите выйти из системы?",
                "Подтверждение выхода",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                // Очищаем данные пользователя
                App.CurrentUser = null;

                // Уведомляем о необходимости закрытия окна
                OnWindowCloseRequested?.Invoke();
                OnLogoutRequested?.Invoke();
            }
        }

        // События для уведомления View
        public event Action<System.Windows.Controls.Page> OnPageNavigationRequested;
        public event Action<string> OnActiveButtonChanged;
        public event Action OnWindowCloseRequested;
        public event Action OnLogoutRequested;

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}