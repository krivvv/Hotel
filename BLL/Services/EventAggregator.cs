using System;

namespace BLL.Services
{
    // Аргументы события с ID бронирования
    public class BookingUpdatedEventArgs : EventArgs
    {
        public int BookingId { get; set; }
    }

    // Централизованный агрегатор событий
    public static class EventAggregator
    {
        public static event EventHandler<BookingUpdatedEventArgs> BookingUpdated;

        // Метод для отправки уведомления об обновлении конкретного бронирования
        public static void PublishBookingUpdated(int bookingId)
        {
            BookingUpdated?.Invoke(null, new BookingUpdatedEventArgs { BookingId = bookingId });
        }

        // Метод для отправки уведомления об обновлении всех бронирований
        public static void PublishAllBookingsUpdated()
        {
            BookingUpdated?.Invoke(null, new BookingUpdatedEventArgs { BookingId = 0 });
        }
    }
}