using _1.Admin;
using BLL.DTO;
using BLL.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace _1.ViewModels
{
    public class ClientsViewModel : INotifyPropertyChanged
    {
        private readonly UserDTO _currentUser;
        private readonly ClientService _clientService;

        // Поля для свойств
        private int _totalClients;
        private decimal _totalRevenue;
        private string _searchText = "Введите ФИО";
        private ObservableCollection<UserDTO> _clients;
        private UserDTO _selectedClient;

        public event PropertyChangedEventHandler PropertyChanged;

        public ClientsViewModel(UserDTO currentUser)
        {
            _currentUser = currentUser;
            _clientService = new ClientService();

            // Инициализация команд
            LoadClientsCommand = new RelayCommand(LoadClients);
            SearchClientsCommand = new RelayCommand(SearchClients);
            AddClientCommand = new RelayCommand(AddClient);
            EditClientCommand = new RelayCommand<UserDTO>(EditClient);
            RefreshCommand = new RelayCommand(RefreshData);

            // Загрузка начальных данных
            InitializeData();
        }

        #region Свойства

        public int TotalClients
        {
            get => _totalClients;
            set
            {
                if (_totalClients != value)
                {
                    _totalClients = value;
                    OnPropertyChanged(nameof(TotalClients));
                }
            }
        }

        public decimal TotalRevenue
        {
            get => _totalRevenue;
            set
            {
                if (_totalRevenue != value)
                {
                    _totalRevenue = value;
                    OnPropertyChanged(nameof(TotalRevenue));
                    OnPropertyChanged(nameof(TotalRevenueDisplay));
                }
            }
        }

        public string TotalRevenueDisplay => $"{TotalRevenue:N0} руб.";

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (_searchText != value)
                {
                    _searchText = value;
                    OnPropertyChanged(nameof(SearchText));
                }
            }
        }

        public ObservableCollection<UserDTO> Clients
        {
            get => _clients;
            set
            {
                if (_clients != value)
                {
                    _clients = value;
                    OnPropertyChanged(nameof(Clients));
                }
            }
        }

        public UserDTO SelectedClient
        {
            get => _selectedClient;
            set
            {
                if (_selectedClient != value)
                {
                    _selectedClient = value;
                    OnPropertyChanged(nameof(SelectedClient));
                }
            }
        }

        #endregion

        #region Команды

        public ICommand LoadClientsCommand { get; }
        public ICommand SearchClientsCommand { get; }
        public ICommand AddClientCommand { get; }
        public ICommand EditClientCommand { get; }
        public ICommand RefreshCommand { get; }

        #endregion

        #region Методы

        private void InitializeData()
        {
            LoadClients();
            LoadStatistics();
        }

        private void LoadClients()
        {
            try
            {
                var clients = _clientService.GetAllClients();
                Clients = new ObservableCollection<UserDTO>(clients);

                // Принудительное обновление UI
                OnPropertyChanged(nameof(Clients));
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при загрузке клиентов: {ex.Message}");
                Clients = new ObservableCollection<UserDTO>();
            }
        }

        private void LoadStatistics()
        {
            try
            {
                var stats = _clientService.GetClientsStats();
                TotalClients = stats.totalClients;
                TotalRevenue = stats.totalRevenue;
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при загрузке статистики: {ex.Message}");
                TotalClients = 0;
                TotalRevenue = 0;
            }
        }

        private void SearchClients()
        {
            try
            {
                var searchText = SearchText?.Trim();

                // Если поле пустое или содержит текст по умолчанию - загружаем всех клиентов
                if (string.IsNullOrWhiteSpace(searchText) || searchText == "Введите ФИО")
                {
                    LoadClients();
                    return;
                }

                // Ищем клиентов по ФИО
                var clients = _clientService.SearchClientsByFio(searchText);
                Clients = new ObservableCollection<UserDTO>(clients);

                if (!clients.Any())
                {
                    ShowInformation("Клиенты с указанным ФИО не найдены.", "Информация");
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при поиске по ФИО: {ex.Message}");
            }
        }

        private void AddClient()
        {
            try
            {
                var addWindow = new AddClientWindow();
                addWindow.Owner = Application.Current.MainWindow;
                addWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;

                var result = addWindow.ShowDialog();

                if (result == true && addWindow.NewClient != null)
                {
                    if (_clientService.AddClient(addWindow.NewClient))
                    {
                        ShowInformation("Клиент успешно добавлен!", "Успех");
                        RefreshData();
                    }
                    else
                    {
                        ShowError("Не удалось добавить клиента. Возможно, пользователь с таким логином уже существует.");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при добавлении клиента: {ex.Message}");
            }
        }

        private void EditClient(UserDTO client)
        {
            if (client == null) return;

            try
            {
                // Получаем текущий пароль клиента из базы данных
                string currentPassword = _clientService.GetClientPassword(client.Id);

                // Создаем окно для редактирования клиента с передачей пароля
                var editWindow = new EditClientWindow(client, currentPassword);
                editWindow.Owner = Application.Current.MainWindow;
                editWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;

                var result = editWindow.ShowDialog();

                if (result == true && editWindow.UpdatedClient != null)
                {
                    if (_clientService.UpdateClient(editWindow.UpdatedClient))
                    {
                        ShowInformation("Данные клиента успешно обновлены!", "Успех");
                        RefreshData();
                    }
                    else
                    {
                        ShowError("Не удалось обновить данные клиента.");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при редактировании клиента: {ex.Message}");
            }
        }

        private void RefreshData()
        {
            LoadClients();
            LoadStatistics();

            // Сброс поиска
            SearchText = "Введите ФИО";
            OnPropertyChanged(nameof(SearchText));
        }

        #endregion

        #region Вспомогательные методы

        private void ShowError(string message)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            });
        }

        private void ShowInformation(string message, string caption = "Информация")
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                MessageBox.Show(message, caption, MessageBoxButton.OK, MessageBoxImage.Information);
            });
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion
    }
}