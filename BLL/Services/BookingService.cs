using DAL;
using BLL.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;

namespace BLL.Services
{
    public class BookingService : IDisposable
    {
        private readonly HotelContext _context;

        public BookingService()
        {
            _context = new HotelContext();
        }
        public void Dispose()
        {
            _context?.Dispose();
        }

        public List<BookingDTO> GetUserBookings(int userId, string statusFilter = "all")
        {
            // Всегда обновляем статусы перед получением бронирований
            UpdateCompletedBookings();

            // Загружаем данные отдельными запросами
            var bookings = _context.Booking
                .Where(b => b.IdUser == userId)
                .ToList();

            if (!bookings.Any())
                return new List<BookingDTO>();

            var bookingIds = bookings.Select(b => b.Id).ToList();

            // Загружаем связанные данные
            var statuses = _context.Status.ToList();
            var roomIds = bookings.Select(b => b.IdRoom).Distinct().ToList();
            var rooms = _context.Room
                .Where(r => roomIds.Contains(r.Id))
                .ToList();

            var roomTypeIds = rooms.Select(r => r.IdTypeRoom).Distinct().ToList();
            var roomTypes = _context.TypeRoom
                .Where(rt => roomTypeIds.Contains(rt.Id))
                .ToList();

            var comfortIds = roomTypes.Select(rt => rt.IdComfort).Distinct().ToList();
            var comforts = _context.Comfort
                .Where(c => comfortIds.Contains(c.Id))
                .ToList();

            // Загружаем услуги
            var services = _context.StringService
                .Where(ss => bookingIds.Contains(ss.IdBooking))
                .ToList();

            var serviceIds = services.Select(s => s.IdAddService).Distinct().ToList();
            var addServices = _context.AddService
                .Where(s => serviceIds.Contains(s.Id))
                .ToList();

            // Применяем фильтр
            if (statusFilter != "all")
            {
                var today = DateTime.Today;
                // В методе GetUserBookings обновим фильтр для active
                if (statusFilter == "active")
                {
                    bookings = bookings.Where(b =>
                    {
                        var status = statuses.FirstOrDefault(s => s.Id == b.IdStatus);
                        return (status?.name == "Подтверждено" || status?.name == "Активно") &&
                               b.ArrivalDate <= today &&
                               b.DepatureDate >= today;
                    }).ToList();
                }
                else
                {
                    var statusFilterMap = new Dictionary<string, string>
                    {
                        {"confirmed", "Подтверждено"},
                        {"completed", "Завершено"},
                        {"cancelled", "Отменено"}
                    };

                    if (statusFilterMap.ContainsKey(statusFilter))
                    {
                        bookings = bookings.Where(b =>
                        {
                            var status = statuses.FirstOrDefault(s => s.Id == b.IdStatus);
                            return status?.name == statusFilterMap[statusFilter];
                        }).ToList();
                    }
                }
            }

            var result = new List<BookingDTO>();

            foreach (var booking in bookings.OrderByDescending(b => b.ArrivalDate))
            {
                var status = statuses.FirstOrDefault(s => s.Id == booking.IdStatus);
                var room = rooms.FirstOrDefault(r => r.Id == booking.IdRoom);
                var roomType = roomTypes.FirstOrDefault(rt => rt.Id == room?.IdTypeRoom);
                var comfort = comforts.FirstOrDefault(c => c.Id == roomType?.IdComfort);

                var bookingServices = services.Where(s => s.IdBooking == booking.Id).ToList();
                var servicesList = new List<string>();

                foreach (var service in bookingServices)
                {
                    var addService = addServices.FirstOrDefault(s => s.Id == service.IdAddService);
                    if (addService != null)
                    {
                        servicesList.Add($"{addService.name} x{service.count}");
                    }
                }

                // Формируем информацию о номере
                string roomInfo = room != null && roomType != null && comfort != null
                    ? $"{comfort.name} - Номер {room.number}"
                    : "Информация о номере недоступна";

                // Формируем информацию о гостях


                // Формируем информацию об услугах
                string servicesInfo = servicesList.Any()
                    ? string.Join(" • ", servicesList)
                    : "Без дополнительных услуг";

                result.Add(new BookingDTO
                {
                    Id = booking.Id,
                    ArrivalDate = booking.ArrivalDate,
                    DepartureDate = booking.DepatureDate,
                    FinalCost = (decimal)booking.FinalCost,
                    StatusName = status?.name ?? "Неизвестно",
                    RoomInfo = roomInfo,
                    ServicesInfo = servicesInfo,
                    CanEdit = status?.name == "Подтверждено" || status?.name == "Активно",
                    CanCancel = status?.name == "Подтверждено" || status?.name == "Активно",
                    StatusColor = GetStatusColor(status?.name)
                });
            }

            return result;
        }

        //private void UpdateCompletedBookings()
        //{
        //    var today = DateTime.Today;

        //    var bookings = _context.Booking.ToList();
        //    var statuses = _context.Status.ToList();

        //    var activeStatus = statuses.FirstOrDefault(s => s.name == "Активно");
        //    var completedStatus = statuses.FirstOrDefault(s => s.name == "Завершено");

        //    bool hasChanges = false;

        //    foreach (var booking in bookings)
        //    {
        //        var status = statuses.FirstOrDefault(s => s.Id == booking.IdStatus);

        //        // Если бронирование "Подтверждено" и наступила дата заезда - меняем на "Активно"
        //        if (status?.name == "Подтверждено" &&
        //            booking.ArrivalDate <= today &&
        //            booking.DepatureDate >= today &&
        //            activeStatus != null)
        //        {
        //            booking.IdStatus = activeStatus.Id;
        //            hasChanges = true;
        //        }
        //        // Если бронирование "Подтверждено" или "Активно" и дата выезда прошла - меняем на "Завершено"
        //        else if ((status?.name == "Подтверждено" || status?.name == "Активно") &&
        //                 booking.DepatureDate < today &&
        //                 completedStatus != null)
        //        {
        //            booking.IdStatus = completedStatus.Id;
        //            hasChanges = true;
        //        }
        //    }

        //    if (hasChanges)
        //    {
        //        _context.SaveChanges();

        //        // Обновляем скидки пользователей для завершенных бронирований
        //        var completedBookings = bookings.Where(b =>
        //            statuses.FirstOrDefault(s => s.Id == b.IdStatus)?.name == "Завершено").ToList();

        //        if (completedBookings.Any())
        //        {
        //            UpdateUsersDiscounts(completedBookings);
        //        }
        //    }
        //}

        private void UpdateUsersDiscounts(List<Booking> completedBookings)
        {
            try
            {
                var userIds = completedBookings.Select(b => b.IdUser).Distinct().ToList();

                foreach (var userId in userIds)
                {
                    var user = _context.User
                        .Include("Discount")
                        .FirstOrDefault(u => u.Id == userId);

                    if (user != null)
                    {
                        // Пересчитываем общую сумму завершенных бронирований
                        var totalSpent = _context.Booking
                            .Include("Status")
                            .Where(b => b.IdUser == userId && b.Status.name == "Завершено")
                            .Sum(b => (double?)b.FinalCost) ?? 0;

                        // Обновляем moneySpent
                        user.moneySpent = totalSpent;

                        // Определяем новую скидку
                        int newDiscountId = DetermineDiscountLevel(totalSpent);

                        // Обновляем если изменилась
                        if (user.IdDiscount != newDiscountId)
                        {
                            user.IdDiscount = newDiscountId;
                        }
                    }
                }

                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при обновлении скидок: {ex.Message}");
            }
        }

        private int DetermineDiscountLevel(double totalSpent)
        {
            if (totalSpent >= 200000)
                return 4; // Платиновый (15%)
            else if (totalSpent >= 100000)
                return 3; // Золотой (10%)
            else if (totalSpent >= 50000)
                return 2; // Серебряный (5%)
            else
                return 1; // Без скидки (0%)
        }

        private string GetStatusColor(string statusName)
        {
            if (string.IsNullOrEmpty(statusName)) return "#95a5a6";

            var statusColors = new Dictionary<string, string>
    {
        { "Подтверждено", "#27ae60" },
        { "Активно", "#e67e22" }, // Оранжевый для активных
        { "Завершено", "#95a5a6" },
        { "Отменено", "#e74c3c" }
    };

            return statusColors.TryGetValue(statusName, out var color) ? color : "#95a5a6";
        }

        public bool CancelBooking(int bookingId)
        {
            try
            {
                var booking = _context.Booking.FirstOrDefault(b => b.Id == bookingId);
                if (booking == null) return false;

                var cancelledStatus = _context.Status.FirstOrDefault(s => s.name == "Отменено");
                if (cancelledStatus == null) return false;

                booking.IdStatus = cancelledStatus.Id;
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public BookingDTO CreateBooking(int userId, int roomId, DateTime arrivalDate,
                                      DateTime departureDate, Dictionary<int, int> services)
        {
            try
            {
                var room = _context.Room.FirstOrDefault(r => r.Id == roomId);
                var user = _context.User
                    .Include("Discount")
                    .FirstOrDefault(u => u.Id == userId);
                var confirmedStatus = _context.Status.FirstOrDefault(s => s.name == "Подтверждено");

                if (room == null || user == null || confirmedStatus == null)
                    return null;

                var roomType = _context.TypeRoom.FirstOrDefault(rt => rt.Id == room.IdTypeRoom);
                if (roomType == null) return null;

                var nights = (departureDate - arrivalDate).Days;

                // Базовая стоимость номера (без скидки)
                var baseRoomCost = roomType.cost * nights;

                // Базовая стоимость услуг (без скидки)
                decimal baseServicesCost = 0;
                foreach (var service in services)
                {
                    var addService = _context.AddService.FirstOrDefault(s => s.Id == service.Key);
                    if (addService != null)
                    {
                        baseServicesCost += addService.cost * service.Value;
                    }
                }

                // Общая базовая стоимость
                var totalBaseCost = baseRoomCost + baseServicesCost;

                // Применяем скидку к общей стоимости
                decimal finalCost = totalBaseCost;
                if (user.Discount != null && user.Discount.size > 0)
                {
                    finalCost = totalBaseCost * (1 - (decimal)user.Discount.size / 100);
                }

                var booking = new Booking
                {
                    ArrivalDate = arrivalDate,
                    DepatureDate = departureDate,
                    FinalCost = (double)finalCost,
                    IdStatus = confirmedStatus.Id,
                    IdRoom = roomId,
                    IdUser = userId
                };

                _context.Booking.Add(booking);
                _context.SaveChanges();

                // Сохраняем услуги с базовой стоимостью (без скидки)
                foreach (var service in services.Where(s => s.Value > 0))
                {
                    var addService = _context.AddService.FirstOrDefault(s => s.Id == service.Key);
                    if (addService != null)
                    {
                        var stringService = new StringService
                        {
                            IdBooking = booking.Id,
                            IdAddService = addService.Id,
                            count = service.Value,
                            cost = addService.cost * service.Value // Базовая стоимость услуги
                        };
                        _context.StringService.Add(stringService);
                    }
                }

                // Обновляем потраченную сумму пользователя
                user.moneySpent = (user.moneySpent ?? 0) + (double)finalCost;

                // Обновляем скидку пользователя
                UpdateUserDiscount(userId);

                _context.SaveChanges();

                return new BookingDTO
                {
                    Id = booking.Id,
                    ArrivalDate = booking.ArrivalDate,
                    DepartureDate = booking.DepatureDate,
                    FinalCost = (decimal)booking.FinalCost,
                    StatusName = confirmedStatus.name
                };
            }
            catch
            {
                return null;
            }
        }

        private void UpdateUserDiscount(int userId)
        {
            var user = _context.User.FirstOrDefault(u => u.Id == userId);
            if (user == null) return;

            var bookings = _context.Booking.ToList();
            var statuses = _context.Status.ToList();

            var totalSpent = bookings
                .Where(b => b.IdUser == userId &&
                           statuses.FirstOrDefault(s => s.Id == b.IdStatus)?.name == "Завершено")
                .Sum(b => (double?)b.FinalCost) ?? 0;

            var discounts = _context.Discount.ToList();

            if (totalSpent >= 200000)
                user.IdDiscount = discounts.FirstOrDefault(d => d.size == 15)?.Id ?? 4;
            else if (totalSpent >= 100000)
                user.IdDiscount = discounts.FirstOrDefault(d => d.size == 10)?.Id ?? 3;
            else if (totalSpent >= 50000)
                user.IdDiscount = discounts.FirstOrDefault(d => d.size == 5)?.Id ?? 2;
            else
                user.IdDiscount = 1;

            _context.SaveChanges();
        }
        public BookingDTO GetBookingById(int bookingId)
        {
            try
            {
                // Используем новый контекст
                using (var freshContext = new HotelContext())
                {
                    var booking = freshContext.Booking
                        .Include(b => b.Status)
                        .Include(b => b.Room)
                        .Include(b => b.Room.TypeRoom)
                        .Include(b => b.Room.TypeRoom.Comfort)
                        .Include(b => b.Room.TypeRoom.Capacity)
                        .Include(b => b.StringService.Select(ss => ss.AddService))
                        .AsNoTracking() // Важно!
                        .FirstOrDefault(b => b.Id == bookingId);

                    if (booking == null) return null;

                    return new BookingDTO
                    {
                        Id = booking.Id,
                        UserId = booking.IdUser,
                        RoomId = booking.IdRoom,
                        ArrivalDate = booking.ArrivalDate,
                        DepartureDate = booking.DepatureDate,
                        FinalCost = (decimal)booking.FinalCost, // Актуальная стоимость
                        StatusName = booking.Status?.name,
                        RoomNumber = booking.Room?.number,
                        Floor = booking.Room?.floor,
                        RoomType = booking.Room?.TypeRoom?.Comfort?.name,
                        ComfortLevel = booking.Room?.TypeRoom?.Comfort?.name,
                        Capacity = booking.Room?.TypeRoom?.Capacity?.name,
                        ServicesInfo = GetServicesInfoForBooking(booking.StringService.ToList())
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке бронирования: {ex.Message}");
                return null;
            }
        }
        // Добавьте вспомогательный метод для получения информации об услугах
        private string GetServicesInfoForBooking(List<StringService> stringServices)
        {
            if (stringServices == null || !stringServices.Any())
                return "Без дополнительных услуг";

            var servicesList = new List<string>();
            foreach (var ss in stringServices)
            {
                if (ss.AddService != null)
                {
                    servicesList.Add($"{ss.AddService.name} x{ss.count}");
                }
            }

            return string.Join(", ", servicesList);
        }
        //public BookingDTO GetBookingById(int bookingId)
        //{
        //    try
        //    {
        //        var booking = _context.Booking
        //            .Include(b => b.Status)
        //            .Include(b => b.Room)
        //            .Include(b => b.Room.TypeRoom)
        //            .Include(b => b.Room.TypeRoom.Comfort)
        //            .Include(b => b.Room.TypeRoom.Capacity)
        //            .Include(b => b.StringService.Select(ss => ss.AddService)) // Исправлено
        //            .FirstOrDefault(b => b.Id == bookingId);

        //        if (booking == null) return null;

        //        return new BookingDTO
        //        {
        //            Id = booking.Id,
        //            UserId = booking.IdUser,
        //            RoomId = booking.IdRoom,
        //            ArrivalDate = booking.ArrivalDate,
        //            DepartureDate = booking.DepatureDate,
        //            FinalCost = (decimal)booking.FinalCost,
        //            StatusName = booking.Status?.name,
        //            RoomNumber = booking.Room?.number,
        //            Floor = booking.Room?.floor,
        //            RoomType = booking.Room?.TypeRoom?.Comfort?.name,
        //            ComfortLevel = booking.Room?.TypeRoom?.Comfort?.name,
        //            Capacity = booking.Room?.TypeRoom?.Capacity?.name
        //        };
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Ошибка при загрузке бронирования: {ex.Message}");
        //        return null;
        //    }
        //}

        //public void UpdateCompletedBookings()
        //{
        //    try
        //    {
        //        var today = DateTime.Today;
        //        var completedBookings = _context.Booking
        //            .Include(b => b.Status)
        //            .Where(b => b.Status.name == "Подтверждено" && b.DepatureDate < today)
        //            .ToList();

        //        if (completedBookings.Any())
        //        {
        //            var completedStatus = _context.Status.FirstOrDefault(s => s.name == "Завершено");
        //            if (completedStatus != null)
        //            {
        //                foreach (var booking in completedBookings)
        //                {
        //                    booking.IdStatus = completedStatus.Id;
        //                }
        //                _context.SaveChanges();
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Ошибка при обновлении завершенных бронирований: {ex.Message}");
        //    }
        //}
        public void UpdateCompletedBookings()
        {
            try
            {
                var today = DateTime.Today;

                // Обновляем статусы в базе данных
                var bookingsToUpdate = _context.Booking
                    .Include(b => b.Status)
                    .Where(b =>
                        (b.Status.name == "Подтверждено" || b.Status.name == "Активно") &&
                        b.DepatureDate < today)
                    .ToList();

                if (bookingsToUpdate.Any())
                {
                    var completedStatus = _context.Status.FirstOrDefault(s => s.name == "Завершено");
                    if (completedStatus != null)
                    {
                        foreach (var booking in bookingsToUpdate)
                        {
                            booking.IdStatus = completedStatus.Id;
                            Console.WriteLine($"Бронирование #{booking.Id} переведено в статус 'Завершено'");
                        }
                        _context.SaveChanges();
                    }
                }

                // Также проверяем бронирования, которые должны стать активными
                var bookingsToActivate = _context.Booking
                    .Include(b => b.Status)
                    .Where(b =>
                        b.Status.name == "Подтверждено" &&
                        b.ArrivalDate <= today &&
                        b.DepatureDate >= today)
                    .ToList();

                if (bookingsToActivate.Any())
                {
                    var activeStatus = _context.Status.FirstOrDefault(s => s.name == "Активно");
                    if (activeStatus != null)
                    {
                        foreach (var booking in bookingsToActivate)
                        {
                            booking.IdStatus = activeStatus.Id;
                            Console.WriteLine($"Бронирование #{booking.Id} переведено в статус 'Активно'");
                        }
                        _context.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при обновлении статусов бронирований: {ex.Message}");
            }
        }
        public bool RecalculateBookingTotal(int bookingId, decimal discountPercentage)
        {
            try
            {
                var booking = _context.Booking
                    .Include(b => b.Room.TypeRoom)
                    .Include(b => b.StringService)
                    .FirstOrDefault(b => b.Id == bookingId);

                if (booking == null) return false;

                // Пересчитываем стоимость номера
                var nights = (booking.DepatureDate - booking.ArrivalDate).Days;
                var roomCost = booking.Room.TypeRoom.cost * nights;

                // Пересчитываем стоимость услуг
                var servicesCost = booking.StringService.Sum(ss => (decimal)ss.cost);

                // Применяем скидку
                var totalBaseCost = roomCost + servicesCost;
                var finalCost = totalBaseCost * (1 - discountPercentage / 100);

                booking.FinalCost = (double)finalCost;
                _context.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при пересчете стоимости: {ex.Message}");
                return false;
            }
        }
        //public bool RecalculateBookingTotal(int bookingId, decimal discountPercentage)
        //{
        //    try
        //    {
        //        var booking = _context.Booking
        //            .Include(b => b.StringService.Select(ss => ss.AddService)) // Исправлено
        //            .FirstOrDefault(b => b.Id == bookingId);

        //        if (booking == null) return false;

        //        // Пересчитываем стоимость номера
        //        var nights = (booking.DepatureDate - booking.ArrivalDate).Days;
        //        var roomCost = booking.Room.TypeRoom.cost * nights;

        //        // Пересчитываем стоимость услуг
        //        var servicesCost = booking.StringService.Sum(ss => (ss.AddService.cost * ss.count));

        //        // Применяем скидку
        //        var totalBaseCost = roomCost + servicesCost;
        //        var finalCost = totalBaseCost * (1 - discountPercentage / 100);

        //        booking.FinalCost = (double)finalCost;
        //        _context.SaveChanges();

        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Ошибка при пересчете стоимости: {ex.Message}");
        //        return false;
        //    }
        //}
        //public List<BookingDTO> GetBookingsByPeriod(DateTime startDate, DateTime endDate)
        //{
        //    try
        //    {
        //        var bookings = _context.Booking
        //             .Include(b => b.User) // Добавьте это
        //            .Include(b => b.Room)
        //            .Include(b => b.Room.TypeRoom)
        //            .Include(b => b.Room.TypeRoom.Comfort)
        //            .Include(b => b.Room.TypeRoom.Capacity)
        //            .Include(b => b.Status)
        //            .Include(b => b.StringService.Select(ss => ss.AddService))
        //            .Where(b => b.ArrivalDate >= startDate && b.ArrivalDate <= endDate)
        //            .ToList()
        //            .Select(b => new BookingDTO
        //            {
        //                Id = b.Id,
        //                UserId = b.IdUser,
        //                RoomId = b.IdRoom,
        //                ArrivalDate = b.ArrivalDate,
        //                DepartureDate = b.DepatureDate,
        //                FinalCost = (decimal)b.FinalCost,
        //                StatusName = b.Status?.name,
        //                RoomNumber = b.Room?.number,
        //                Floor = b.Room?.floor,
        //                RoomType = b.Room?.TypeRoom?.Comfort?.name + " (" + b.Room?.TypeRoom?.Capacity?.name + ")",
        //                ComfortLevel = b.Room?.TypeRoom?.Comfort?.name,
        //                Capacity = b.Room?.TypeRoom?.Capacity?.name,
        //                GuestInfo = b.User?.FIO ?? "Неизвестно" // Добавьте эту строку
        //            })
        //            .ToList();

        //        return bookings;
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Ошибка получения бронирований по периоду: {ex.Message}");
        //        return new List<BookingDTO>();
        //    }
        //}
        public List<BookingDTO> GetBookingsByPeriod(DateTime startDate, DateTime endDate)
        {
            try
            {
                // Используем новый контекст для гарантии свежих данных
                using (var freshContext = new HotelContext())
                {
                    var bookings = freshContext.Booking
                        .Include(b => b.User)
                        .Include(b => b.Room)
                        .Include(b => b.Room.TypeRoom)
                        .Include(b => b.Room.TypeRoom.Comfort)
                        .Include(b => b.Room.TypeRoom.Capacity)
                        .Include(b => b.Status)
                        .Include(b => b.StringService.Select(ss => ss.AddService))
                        .Where(b => b.ArrivalDate >= startDate && b.ArrivalDate <= endDate)
                        .AsNoTracking() // Важно: отключаем отслеживание для чистых данных
                        .ToList()
                        .Select(b => new BookingDTO
                        {
                            Id = b.Id,
                            UserId = b.IdUser,
                            RoomId = b.IdRoom,
                            ArrivalDate = b.ArrivalDate,
                            DepartureDate = b.DepatureDate,
                            FinalCost = (decimal)b.FinalCost, // Актуальная стоимость из БД
                            StatusName = b.Status?.name,
                            RoomNumber = b.Room?.number,
                            Floor = b.Room?.floor,
                            RoomType = b.Room?.TypeRoom?.Comfort?.name + " (" + b.Room?.TypeRoom?.Capacity?.name + ")",
                            ComfortLevel = b.Room?.TypeRoom?.Comfort?.name,
                            Capacity = b.Room?.TypeRoom?.Capacity?.name,
                            GuestInfo = b.User?.FIO ?? "Неизвестно",
                            ServicesInfo = GetServicesInfoForBooking(b.StringService.ToList())
                        })
                        .ToList();

                    return bookings;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка получения бронирований по периоду: {ex.Message}");
                return new List<BookingDTO>();
            }
        }
        public Dictionary<string, int> GetRoomTypeBookingStats(DateTime startDate, DateTime endDate)
        {
            try
            {
                var stats = _context.Booking
                    .Include(b => b.Room)
                    .Include(b => b.Room.TypeRoom)
                    .Include(b => b.Room.TypeRoom.Comfort)
                    .Where(b => b.ArrivalDate >= startDate && b.ArrivalDate <= endDate)
                    .GroupBy(b => b.Room.TypeRoom.Comfort.name)
                    .Select(g => new
                    {
                        TypeName = g.Key,
                        BookingCount = g.Count()
                    })
                    .ToList();

                return stats.ToDictionary(s => s.TypeName, s => s.BookingCount);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при получении статистики бронирований: {ex.Message}");
                return new Dictionary<string, int>();
            }
        }
        // BookingService.cs - добавить этот метод
        public List<BookingDTO> GetUpcomingBookings(int userId, int daysThreshold = 3)
        {
            try
            {
                var today = DateTime.Today;
                var upcomingDate = today.AddDays(daysThreshold);

                // Сначала обновляем статусы
                UpdateCompletedBookings();

                var bookings = _context.Booking
                    .Include(b => b.Status)
                    .Include(b => b.Room)
                    .Include(b => b.Room.TypeRoom)
                    .Include(b => b.Room.TypeRoom.Comfort)
                    .Include(b => b.Room.TypeRoom.Capacity)
                    .Where(b => b.IdUser == userId &&
                               b.Status.name == "Подтверждено" &&
                               b.ArrivalDate >= today &&
                               b.ArrivalDate <= upcomingDate)
                    .OrderBy(b => b.ArrivalDate)
                    .ToList()
                    .Select(b => new BookingDTO
                    {
                        Id = b.Id,
                        ArrivalDate = b.ArrivalDate,
                        DepartureDate = b.DepatureDate,
                        FinalCost = (decimal)b.FinalCost,
                        StatusName = b.Status?.name,
                        RoomNumber = b.Room?.number,
                        RoomType = b.Room?.TypeRoom?.Comfort?.name,
                        Capacity = b.Room?.TypeRoom?.Capacity?.name,
                        ComfortLevel = b.Room?.TypeRoom?.Comfort?.name
                    })
                    .ToList();

                return bookings;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при получении предстоящих бронирований: {ex.Message}");
                return new List<BookingDTO>();
            }
        }
        public bool UpdateBookingTotalCost(int bookingId, decimal totalCost)
        {
            try
            {
                var booking = _context.Booking.FirstOrDefault(b => b.Id == bookingId);
                if (booking == null) return false;

                // Сохраняем финальную стоимость
                booking.FinalCost = (double)totalCost;

                // Также обновляем базовую стоимость для истории
                var user = _context.User.FirstOrDefault(u => u.Id == booking.IdUser);
                if (user?.Discount != null && user.Discount.size > 0)
                {
                    decimal baseCost = totalCost / (1 - (decimal)user.Discount.size / 100);
                    // Можно сохранить baseCost если нужно
                }

                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при сохранении стоимости: {ex.Message}");
                return false;
            }
        }

    }
}