// BookingDetailsWindow.xaml.cs
using _1.ViewModels;
using BLL.Services;
using System;
using System.Windows;

namespace _1.Pages
{
    public partial class BookingDetailsWindow : Window
    {
        // ДОБАВЬТЕ ЭТО СВОЙСТВО
        public int BookingId { get; private set; }
        private BookingDetailsViewModel _viewModel;

        public BookingDetailsWindow(int bookingId)
        {
            InitializeComponent();

            // СОХРАНЯЕМ ID БРОНИРОВАНИЯ
            BookingId = bookingId;

            // Создаем ViewModel с нужными сервисами
            var bookingService = new BookingService();
            var serviceService = new ServiceService();

            _viewModel = new BookingDetailsViewModel(bookingId, bookingService, serviceService);
            DataContext = _viewModel;
        }

        // ДОБАВЬТЕ ЭТОТ МЕТОД ДЛЯ ПЕРЕЗАГРУЗКИ ДАННЫХ
        public void ReloadData()
        {
            // Если метод LoadBookingDetails приватный в ViewModel,
            // нужно либо сделать его публичным, либо создать новый ViewModel
            var bookingService = new BookingService();
            var serviceService = new ServiceService();

            _viewModel = new BookingDetailsViewModel(BookingId, bookingService, serviceService);
            DataContext = _viewModel;
        }

        // Не забудьте освободить ресурсы при закрытии окна
        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            _viewModel?.Cleanup();
        }
    }
}