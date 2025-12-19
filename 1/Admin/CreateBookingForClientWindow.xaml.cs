using System;
using System.Windows;
using BLL.DTO;
using _1.Admin.ViewModels;

namespace _1.Admin
{
    public partial class CreateBookingForClientWindow : Window
    {
        private CreateBookingViewModel _viewModel;

        public CreateBookingForClientWindow(RoomDTO room, DateTime arrivalDate, DateTime departureDate, int guestsCount)
        {
            InitializeComponent();

            // Создаем ViewModel с передачей данных
            _viewModel = new CreateBookingViewModel(room, arrivalDate, departureDate, guestsCount);
            DataContext = _viewModel;

            // Подписываемся на событие закрытия
            _viewModel.OnCloseRequested += ViewModel_OnCloseRequested;
        }

        private void ViewModel_OnCloseRequested(CreateBookingViewModel sender, bool dialogResult)
        {
            DialogResult = dialogResult;
            Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            // Отписываемся от событий
            if (_viewModel != null)
            {
                _viewModel.OnCloseRequested -= ViewModel_OnCloseRequested;
            }

            base.OnClosed(e);
        }
    }
}