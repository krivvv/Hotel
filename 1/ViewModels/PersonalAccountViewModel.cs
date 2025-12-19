// PersonalAccountViewModel.cs
using _1.Pages;
using BLL.DTO;
using BLL.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace _1.ViewModels
{
    public class PersonalAccountViewModel : INotifyPropertyChanged
    {
        private readonly UserDTO _currentUser;
        private readonly UserService _userService;
        private readonly BookingService _bookingService;

        public PersonalAccountViewModel(UserDTO user, UserService userService, BookingService bookingService)
        {
            _currentUser = user;
            _userService = userService;
            _bookingService = bookingService;

            // Инициализация команд
            RefreshCommand = new RelayCommand(ExecuteRefresh);
            OpenBookingDetailsCommand = new RelayCommand<int>(ExecuteOpenBookingDetails);

            // Загрузка данных
            RefreshData();
        }

        #region Команды

        public ICommand RefreshCommand { get; }
        public ICommand OpenBookingDetailsCommand { get; }

        private void ExecuteRefresh(object parameter)
        {
            RefreshData();
        }

        private void ExecuteOpenBookingDetails(int bookingId)
        {
            try
            {
                // Здесь можно открыть окно с деталями бронирования
                var detailsWindow = new BookingDetailsWindow(bookingId);
                detailsWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии деталей бронирования: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        #region Свойства для привязки

        private string _userName;
        public string UserName
        {
            get => _userName;
            set { _userName = value; OnPropertyChanged(); }
        }

        private string _userLogin;
        public string UserLogin
        {
            get => _userLogin;
            set { _userLogin = value; OnPropertyChanged(); }
        }

        private string _userPhone;
        public string UserPhone
        {
            get => _userPhone;
            set { _userPhone = value; OnPropertyChanged(); }
        }

        private string _userPassword;
        public string UserPassword
        {
            get => _userPassword;
            set { _userPassword = value; OnPropertyChanged(); }
        }

        private string _userDiscount;
        public string UserDiscount
        {
            get => _userDiscount;
            set { _userDiscount = value; OnPropertyChanged(); }
        }

        private string _totalSpent;
        public string TotalSpent
        {
            get => _totalSpent;
            set { _totalSpent = value; OnPropertyChanged(); }
        }

        private string _currentDiscountLevel;
        public string CurrentDiscountLevel
        {
            get => _currentDiscountLevel;
            set { _currentDiscountLevel = value; OnPropertyChanged(); }
        }

        private string _progressPercentage;
        public string ProgressPercentage
        {
            get => _progressPercentage;
            set { _progressPercentage = value; OnPropertyChanged(); }
        }

        private string _nextLevelInfo;
        public string NextLevelInfo
        {
            get => _nextLevelInfo;
            set { _nextLevelInfo = value; OnPropertyChanged(); }
        }

        private double _progressBarWidth;
        public double ProgressBarWidth
        {
            get => _progressBarWidth;
            set { _progressBarWidth = value; OnPropertyChanged(); }
        }

        private double _progressContainerWidth = 300; // Значение по умолчанию
        public double ProgressContainerWidth
        {
            get => _progressContainerWidth;
            set
            {
                _progressContainerWidth = value;
                OnPropertyChanged();
                UpdateProgressBarWidth();
            }
        }

        private ObservableCollection<ReminderViewModel> _reminders;
        public ObservableCollection<ReminderViewModel> Reminders
        {
            get => _reminders;
            set { _reminders = value; OnPropertyChanged(); }
        }

        private ObservableCollection<DiscountLevelViewModel> _discountLevels;
        public ObservableCollection<DiscountLevelViewModel> DiscountLevels
        {
            get => _discountLevels;
            set { _discountLevels = value; OnPropertyChanged(); }
        }

        private bool _hasReminders;
        public bool HasReminders
        {
            get => _hasReminders;
            set { _hasReminders = value; OnPropertyChanged(); }
        }

        private int _urgentCount;
        public int UrgentCount
        {
            get => _urgentCount;
            set { _urgentCount = value; OnPropertyChanged(); }
        }

        private bool _showUrgentCounter;
        public bool ShowUrgentCounter
        {
            get => _showUrgentCounter;
            set { _showUrgentCounter = value; OnPropertyChanged(); }
        }

        #endregion

        #region Методы загрузки данных

        public void RefreshData()
        {
            LoadUserData();
            LoadDiscountProgress();
            LoadReminders();
            LoadDiscountLevels();
        }

        private void LoadUserData()
        {
            if (_currentUser != null)
            {
                // Обновляем данные пользователя из базы
                var updatedUser = _userService.GetUserById(_currentUser.Id);

                UserName = updatedUser.FIO;
                UserLogin = updatedUser.Login;
                UserPhone = !string.IsNullOrEmpty(updatedUser.PhoneNumber) ? updatedUser.PhoneNumber : "Не указан";
                UserPassword = updatedUser.Password;
                UserDiscount = updatedUser.Discount ?? "0% - Без скидки";

                var totalSpent = _userService.GetTotalSpent(_currentUser.Id);
                TotalSpent = $"{totalSpent:N0} руб.";
            }
        }

        private void LoadDiscountProgress()
        {
            if (_currentUser == null) return;

            var totalSpent = _userService.GetTotalSpent(_currentUser.Id);
            var currentDiscount = _userService.GetCurrentDiscountPercentage(_currentUser.Id);

            string currentLevel = GetDiscountLevelName(currentDiscount);
            string nextLevel = "";
            decimal currentThreshold = 0;
            decimal nextThreshold = 0;
            int progressPercentage = 0;

            if (totalSpent < 50000)
            {
                currentLevel = "Без скидки (0%)";
                nextLevel = "Серебряный (5%)";
                currentThreshold = 0;
                nextThreshold = 50000;
                progressPercentage = (int)((totalSpent / nextThreshold) * 100);
            }
            else if (totalSpent < 100000)
            {
                currentLevel = "Серебряный (5%)";
                nextLevel = "Золотой (10%)";
                currentThreshold = 50000;
                nextThreshold = 100000;
                progressPercentage = (int)(((totalSpent - currentThreshold) / (nextThreshold - currentThreshold)) * 100);
            }
            else if (totalSpent < 200000)
            {
                currentLevel = "Золотой (10%)";
                nextLevel = "Платиновый (15%)";
                currentThreshold = 100000;
                nextThreshold = 200000;
                progressPercentage = (int)(((totalSpent - currentThreshold) / (nextThreshold - currentThreshold)) * 100);
            }
            else
            {
                currentLevel = "Платиновый (15%)";
                nextLevel = "Максимальный уровень";
                progressPercentage = 100;
            }

            CurrentDiscountLevel = $"Текущий уровень: {currentLevel}";
            ProgressPercentage = $"{progressPercentage}%";

            // Сохраняем процент для обновления прогресс-бара
            _progressPercentageValue = progressPercentage;
            UpdateProgressBarWidth();

            if (totalSpent < 200000)
            {
                decimal needed = nextThreshold - totalSpent;
                decimal spentFromCurrentLevel = totalSpent - currentThreshold;
                decimal totalForLevel = nextThreshold - currentThreshold;

                NextLevelInfo = $"До {nextLevel} осталось: {needed:N0} руб. ({spentFromCurrentLevel:N0}/{totalForLevel:N0} руб.)";
            }
            else
            {
                NextLevelInfo = "Поздравляем! Вы достигли максимального уровня скидки!";
            }
        }

        private int _progressPercentageValue = 0;
        private void UpdateProgressBarWidth()
        {
            ProgressBarWidth = (_progressPercentageValue / 100.0) * ProgressContainerWidth;
        }

        private void LoadReminders()
        {
            if (_currentUser == null) return;

            try
            {
                var upcomingBookings = _bookingService.GetUpcomingBookings(_currentUser.Id, 7);
                var reminders = new ObservableCollection<ReminderViewModel>();
                int urgentCount = 0;

                foreach (var booking in upcomingBookings)
                {
                    var daysUntil = (booking.ArrivalDate - DateTime.Today).Days;
                    var reminder = CreateReminderViewModel(booking, daysUntil);
                    reminders.Add(reminder);

                    if (reminder.IsUrgent)
                        urgentCount++;
                }

                Reminders = reminders;
                HasReminders = reminders.Any();
                UrgentCount = urgentCount;
                ShowUrgentCounter = urgentCount > 0;

                if (urgentCount > 0)
                {
                    // Можно вызвать уведомление
                    ShowUrgentNotification(urgentCount);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке напоминаний: {ex.Message}");
                HasReminders = false;
            }
        }

        private void LoadDiscountLevels()
        {
            if (_currentUser == null) return;

            var totalSpent = _userService.GetTotalSpent(_currentUser.Id);
            var currentDiscount = _userService.GetCurrentDiscountPercentage(_currentUser.Id);
            decimal currentThreshold = GetDiscountThreshold(currentDiscount);

            var levels = new ObservableCollection<DiscountLevelViewModel>
            {
                new DiscountLevelViewModel
                {
                    Name = "Без скидки",
                    Amount = "0%",
                    Icon = "🔘",
                    Threshold = 0,
                    Color = Color.FromRgb(220, 220, 220),
                    IsAchieved = totalSpent >= 0,
                    IsCurrent = currentThreshold == 0
                },
                new DiscountLevelViewModel
                {
                    Name = "Серебряный",
                    Amount = "5%",
                    Icon = "🥈",
                    Threshold = 50000,
                    Color = Color.FromRgb(200, 200, 200),
                    IsAchieved = totalSpent >= 50000,
                    IsCurrent = currentThreshold == 50000
                },
                new DiscountLevelViewModel
                {
                    Name = "Золотой",
                    Amount = "10%",
                    Icon = "🥇",
                    Threshold = 100000,
                    Color = Color.FromRgb(255, 200, 0),
                    IsAchieved = totalSpent >= 100000,
                    IsCurrent = currentThreshold == 100000
                },
                new DiscountLevelViewModel
                {
                    Name = "Платиновый",
                    Amount = "15%",
                    Icon = "💎",
                    Threshold = 200000,
                    Color = Color.FromRgb(200, 200, 220),
                    IsAchieved = totalSpent >= 200000,
                    IsCurrent = currentThreshold == 200000
                }
            };

            DiscountLevels = levels;
        }

        #endregion

        #region Вспомогательные методы

        private ReminderViewModel CreateReminderViewModel(BookingDTO booking, int daysUntil)
        {
            var reminder = new ReminderViewModel
            {
                BookingId = booking.Id,
                Booking = booking
            };

            if (daysUntil == 0) // Сегодня
            {
                reminder.Title = "ЗАЕЗД СЕГОДНЯ!";
                reminder.Description = $"Ваше бронирование начинается сегодня. Приезжайте в удобное время.";
                reminder.DaysText = "СЕГОДНЯ";
                reminder.Icon = "⚠️";
                reminder.StyleKey = "Urgent"; // Измените здесь
                reminder.StatusColor = "#E74C3C";
                reminder.IsUrgent = true;
            }
            else if (daysUntil == 1) // Завтра
            {
                reminder.Title = "Заезд завтра!";
                reminder.Description = $"Бронирование начнется завтра. Подготовьте документы.";
                reminder.DaysText = "ЗАВТРА";
                reminder.Icon = "⏰";
                reminder.StyleKey = "Warning"; // Измените здесь
                reminder.StatusColor = "#F1C40F";
                reminder.IsUrgent = true;
            }
            else if (daysUntil <= 3) // Через 2-3 дня
            {
                reminder.Title = $"До заезда {daysUntil} дня";
                reminder.Description = $"Бронирование начнется через {daysUntil} дня. Проверьте наличие документов.";
                reminder.DaysText = $"{daysUntil} ДНЯ";
                reminder.Icon = "📅";
                reminder.StyleKey = "Warning"; // Измените здесь
                reminder.StatusColor = "#F1C40F";
                reminder.IsUrgent = false;
            }
            else // Более 3 дней
            {
                reminder.Title = $"Заезд через {daysUntil} дней";
                reminder.Description = $"Ваше бронирование начнется через {daysUntil} дней";
                reminder.DaysText = $"{daysUntil} ДНЕЙ";
                reminder.Icon = "📅";
                reminder.StyleKey = "Info"; // Измените здесь
                reminder.StatusColor = "#3498db";
                reminder.IsUrgent = false;
            }

            return reminder;
        }

        private string GetDiscountLevelName(decimal discountPercentage)
        {
            if (discountPercentage == 0)
            {
                return "Без скидки";
            }
            else if (discountPercentage == 5)
            {
                return "Серебряный";
            }
            else if (discountPercentage == 10)
            {
                return "Золотой";
            }
            else if (discountPercentage == 15)
            {
                return "Платиновый";
            }
            else
            {
                return "Неизвестно";
            }
        }

        private decimal GetDiscountThreshold(decimal discountPercentage)
        {
            if (discountPercentage == 5)
            {
                return 50000;
            }
            else if (discountPercentage == 10)
            {
                return 100000;
            }
            else if (discountPercentage == 15)
            {
                return 200000;
            }
            else
            {
                return 0;
            }
        }


        private void ShowUrgentNotification(int urgentCount)
        {
            System.Media.SystemSounds.Exclamation.Play();
            // В MVVM можно использовать сервис для уведомлений
        }

        #endregion

        #region INotifyPropertyChanged

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion
    }

    // ViewModel для напоминаний
    public class ReminderViewModel
    {
        public int BookingId { get; set; }
        public BookingDTO Booking { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string DaysText { get; set; }
        public string Icon { get; set; }
        public string StyleKey { get; set; }
        public string StatusColor { get; set; }
        public bool IsUrgent { get; set; }
    }

    // ViewModel для уровней скидок
    public class DiscountLevelViewModel
    {
        public string Name { get; set; }
        public string Amount { get; set; }
        public string Icon { get; set; }
        public decimal Threshold { get; set; }
        public Color Color { get; set; }
        public bool IsAchieved { get; set; }
        public bool IsCurrent { get; set; }
    }
}