using _1.ViewModels;
using System;
using System.Linq;
using System.Windows;

namespace _1
{
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _viewModel;

        public MainWindow()
        {
            InitializeComponent();
            _viewModel = new MainViewModel();
            DataContext = _viewModel;

            // Подписываемся на события ViewModel
            _viewModel.OnPageNavigationRequested += ViewModel_OnPageNavigationRequested;
            _viewModel.OnActiveButtonChanged += ViewModel_OnActiveButtonChanged;
            _viewModel.OnWindowCloseRequested += ViewModel_OnWindowCloseRequested;
            _viewModel.OnLogoutRequested += ViewModel_OnLogoutRequested;

            // Выполняем инициализацию после загрузки
            Loaded += (s, e) => _viewModel.LoadedCommand.Execute(null);
        }

        private void ViewModel_OnPageNavigationRequested(System.Windows.Controls.Page page)
        {
            MainFrame.Navigate(page);
        }

        private void ViewModel_OnActiveButtonChanged(string pageType)
        {
            // Находим кнопку по CommandParameter
            var button = FindButtonByCommandParameter(pageType);
            if (button != null)
            {
                UpdateActiveButton(button);
            }
        }

        private void ViewModel_OnWindowCloseRequested()
        {
            this.Close();
        }

        private void ViewModel_OnLogoutRequested()
        {
            // Открываем окно входа
            var loginWindow = new LoginWindow();
            loginWindow.Show();
        }

        private System.Windows.Controls.Button FindButtonByCommandParameter(string parameter)
        {
            // Ищем все кнопки в StackPanel'ах навигации
            var stackPanels = new[] {
                this.FindName("ClientMenuStackPanel") as System.Windows.Controls.StackPanel,
                this.FindName("AdminMenuStackPanel") as System.Windows.Controls.StackPanel
            };

            foreach (var panel in stackPanels.Where(p => p != null))
            {
                foreach (var child in panel.Children)
                {
                    if (child is System.Windows.Controls.Button button)
                    {
                        if (button.CommandParameter?.ToString() == parameter)
                        {
                            return button;
                        }
                    }
                }
            }

            return null;
        }

        private void UpdateActiveButton(System.Windows.Controls.Button activeButton)
        {
            // Получаем все кнопки навигации
            var allButtons = FindButtonsInNavigation();

            // Сбрасываем стили для всех кнопок
            foreach (var button in allButtons)
            {
                button.Style = (Style)FindResource("SidebarButtonStyle");
            }

            // Устанавливаем активный стиль для выбранной кнопки
            if (activeButton != null)
            {
                activeButton.Style = (Style)FindResource("ActiveSidebarButtonStyle");
            }
        }

        private System.Windows.Controls.Button[] FindButtonsInNavigation()
        {
            var clientPanel = this.FindName("ClientMenuStackPanel") as System.Windows.Controls.StackPanel;
            var adminPanel = this.FindName("AdminMenuStackPanel") as System.Windows.Controls.StackPanel;

            var buttons = new System.Collections.Generic.List<System.Windows.Controls.Button>();

            if (clientPanel != null)
            {
                buttons.AddRange(clientPanel.Children.OfType<System.Windows.Controls.Button>());
            }

            if (adminPanel != null)
            {
                buttons.AddRange(adminPanel.Children.OfType<System.Windows.Controls.Button>());
            }

            return buttons.ToArray();
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);

            // Отписываемся от событий
            _viewModel.OnPageNavigationRequested -= ViewModel_OnPageNavigationRequested;
            _viewModel.OnActiveButtonChanged -= ViewModel_OnActiveButtonChanged;
            _viewModel.OnWindowCloseRequested -= ViewModel_OnWindowCloseRequested;
            _viewModel.OnLogoutRequested -= ViewModel_OnLogoutRequested;
        }
    }
}