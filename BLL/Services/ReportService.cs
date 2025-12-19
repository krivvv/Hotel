// ReportService.cs
using System;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;
using BLL.DTO;
using DAL;
using System.Data.Entity;

namespace BLL.Services
{
    public class ReportService : IDisposable
    {
        private readonly HotelContext _context;
        private readonly BookingService _bookingService;
        private readonly ServiceService _serviceService;
        private readonly TypeRoomService _typeRoomService;

        public ReportService()
        {
            _context = new HotelContext();
            _bookingService = new BookingService();
            _serviceService = new ServiceService();
            _typeRoomService = new TypeRoomService();
        }

        public void Dispose()
        {
            _context?.Dispose();
            _bookingService?.Dispose();
            _serviceService?.Dispose();
            _typeRoomService?.Dispose();
        }

        public ReportDataDTO GenerateReport(DateTime startDate, DateTime endDate)
        {
            Debug.WriteLine($"=== ГЕНЕРАЦИЯ ОТЧЕТА ===");
            Debug.WriteLine($"Период: {startDate:dd.MM.yyyy} - {endDate:dd.MM.yyyy}");

            var report = new ReportDataDTO
            {
                StartDate = startDate,
                EndDate = endDate,
                GeneratedDate = DateTime.Now
            };

            try
            {
                // Получаем все бронирования за период
                var bookings = GetBookingsFromDatabase(startDate, endDate);
                Debug.WriteLine($"Получено бронирований из БД: {bookings?.Count ?? 0}");

                report.TotalBookings = bookings.Count;

                // Анализ заполняемости по типам номеров
                AnalyzeRoomOccupancy(report, bookings, startDate, endDate);

                // Анализ выручки
                AnalyzeRevenue(report, bookings);

                // Анализ популярности
                AnalyzePopularity(report, bookings);

                // Расчет общей статистики
                CalculateSummary(report, bookings, startDate, endDate);

                Debug.WriteLine($"Отчет сгенерирован: Revenue={report.TotalRevenue}, Bookings={report.TotalBookings}");

                return report;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"КРИТИЧЕСКАЯ ОШИБКА в GenerateReport: {ex.Message}");
                Debug.WriteLine($"StackTrace: {ex.StackTrace}");

                // Возвращаем отчет с реальными данными или пустой
                return CreateRealReportFromDatabase(startDate, endDate);
            }
        }

        //private void AnalyzeRoomOccupancy(ReportDataDTO report, List<BookingDTO> bookings, DateTime startDate, DateTime endDate)
        //{
        //    try
        //    {
        //        // Получаем все типы номеров из базы данных
        //        var roomTypes = _typeRoomService.GetAllTypeRooms();

        //        // Получаем ID бронирований
        //        var bookingIds = bookings.Select(b => b.Id).ToList();

        //        // Получаем все комнаты и их типы
        //        var allRooms = _context.Room
        //            .Where(r => r.DeleteDate == null)
        //            .Include(r => r.TypeRoom)
        //            .Include(r => r.TypeRoom.Comfort)
        //            .Include(r => r.TypeRoom.Capacity)
        //            .ToList();

        //        // Группируем комнаты по типу
        //        var roomsByType = allRooms
        //            .Where(r => r.TypeRoom != null && r.TypeRoom.deleteDate == null)
        //            .GroupBy(r => new
        //            {
        //                TypeId = r.TypeRoom.Id,
        //                ComfortName = r.TypeRoom.Comfort.name ?? "Не указан",
        //                CapacityName = r.TypeRoom.Capacity.name ?? "Не указана"
        //            })
        //            .ToDictionary(
        //                g => $"{g.Key.ComfortName} ({g.Key.CapacityName})",
        //                g => (totalRooms: g.Count(), roomIds: g.Select(r => r.Id).ToList())
        //            );

        //        // Получаем забронированные номера за период
        //        var bookedRooms = _context.Booking
        //            .Where(b => b.ArrivalDate < endDate &&
        //                       b.DepatureDate > startDate &&
        //                       (b.Status.name == "Подтверждено" || b.Status.name == "Активно"))
        //            .Select(b => b.IdRoom)
        //            .Distinct()
        //            .ToList();

        //        // Рассчитываем заполняемость для каждого типа
        //        report.RoomOccupancy = new List<OccupancyData>();

        //        foreach (var roomType in roomsByType)
        //        {
        //            var bookedCount = roomType.Value.roomIds.Count(roomId => bookedRooms.Contains(roomId));
        //            decimal occupancyRate = 0;

        //            if (roomType.Value.totalRooms > 0)
        //            {
        //                occupancyRate = (decimal)bookedCount / roomType.Value.totalRooms * 100;
        //            }

        //            // Количество бронирований этого типа за период
        //            var typeNameParts = roomType.Key.Split('(');
        //            var comfortName = typeNameParts[0].Trim();
        //            var capacityName = typeNameParts.Length > 1 ? typeNameParts[1].Trim(' ', ')') : "";

        //            var bookingsCount = bookings.Count(b =>
        //                (b.ComfortLevel == comfortName && b.Capacity == capacityName) ||
        //                b.RoomType == roomType.Key
        //            );

        //            report.RoomOccupancy.Add(new OccupancyData
        //            {
        //                Category = roomType.Key,
        //                OccupancyRate = Math.Round(occupancyRate, 1),
        //                BookingsCount = bookingsCount
        //            });
        //        }

        //        // Сортируем по заполняемости
        //        report.RoomOccupancy = report.RoomOccupancy
        //            .OrderByDescending(r => r.OccupancyRate)
        //            .ToList();

        //        // Если нет данных, используем простую группировку по бронированиям
        //        if (!report.RoomOccupancy.Any() && bookings.Any())
        //        {
        //            var grouped = bookings
        //                .Where(b => !string.IsNullOrEmpty(b.RoomType))
        //                .GroupBy(b => b.RoomType)
        //                .Select(g => new OccupancyData
        //                {
        //                    Category = g.Key,
        //                    BookingsCount = g.Count(),
        //                    OccupancyRate = report.TotalBookings > 0
        //                        ? Math.Round((decimal)g.Count() / report.TotalBookings * 100, 1)
        //                        : 0
        //                })
        //                .OrderByDescending(r => r.OccupancyRate)
        //                .ToList();

        //            report.RoomOccupancy = grouped;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Debug.WriteLine($"Ошибка в AnalyzeRoomOccupancy: {ex.Message}");
        //        Debug.WriteLine($"StackTrace: {ex.StackTrace}");
        //        report.RoomOccupancy = GetFallbackRoomOccupancy(bookings);
        //    }
        //}
        private void AnalyzeRoomOccupancy(ReportDataDTO report, List<BookingDTO> bookings, DateTime startDate, DateTime endDate)
        {
            try
            {
                // Получаем все типы номеров из базы данных
                var roomTypes = _typeRoomService.GetAllTypeRooms();

                report.RoomOccupancy = new List<OccupancyData>();

                if (!bookings.Any())
                {
                    Debug.WriteLine("Нет завершенных бронирований для анализа заполняемости");
                    return;
                }

                // Группируем бронирования по типу номера и считаем количество
                var bookingsByType = bookings
                    .Where(b => !string.IsNullOrEmpty(b.RoomType))
                    .GroupBy(b => b.RoomType)
                    .Select(g => new
                    {
                        Category = g.Key,
                        BookingsCount = g.Count()
                    })
                    .ToList();

                if (!bookingsByType.Any())
                {
                    // Альтернативная группировка по уровню комфорта и вместимости
                    bookingsByType = bookings
                        .Where(b => !string.IsNullOrEmpty(b.ComfortLevel) && !string.IsNullOrEmpty(b.Capacity))
                        .GroupBy(b => $"{b.ComfortLevel} ({b.Capacity})")
                        .Select(g => new
                        {
                            Category = g.Key,
                            BookingsCount = g.Count()
                        })
                        .ToList();
                }

                int totalBookings = bookings.Count;

                foreach (var roomType in bookingsByType)
                {
                    decimal occupancyRate = totalBookings > 0
                        ? Math.Round((decimal)roomType.BookingsCount / totalBookings * 100, 1)
                        : 0;

                    report.RoomOccupancy.Add(new OccupancyData
                    {
                        Category = roomType.Category,
                        OccupancyRate = occupancyRate,
                        BookingsCount = roomType.BookingsCount
                    });
                }

                // Сортируем по количеству бронирований (по убыванию)
                report.RoomOccupancy = report.RoomOccupancy
                    .OrderByDescending(r => r.BookingsCount)
                    .ToList();

                Debug.WriteLine($"Анализ заполняемости: найдено {report.RoomOccupancy.Count} типов номеров");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка в AnalyzeRoomOccupancy: {ex.Message}");
                Debug.WriteLine($"StackTrace: {ex.StackTrace}");
                report.RoomOccupancy = GetFallbackRoomOccupancy(bookings);
            }
        }

        private List<OccupancyData> GetFallbackRoomOccupancy(List<BookingDTO> bookings)
        {
            try
            {
                if (!bookings.Any())
                {
                    return new List<OccupancyData>
            {
                new OccupancyData { Category = "Нет данных", OccupancyRate = 0, BookingsCount = 0 }
            };
                }

                // Простая группировка по типу номера из бронирований
                var occupancyData = bookings
                    .Where(b => !string.IsNullOrEmpty(b.RoomType))
                    .GroupBy(b => b.RoomType)
                    .Select(g => new OccupancyData
                    {
                        Category = g.Key,
                        BookingsCount = g.Count(),
                        OccupancyRate = Math.Round((decimal)g.Count() / bookings.Count * 100, 1)
                    })
                    .OrderByDescending(r => r.BookingsCount)
                    .ToList();

                return occupancyData.Any()
                    ? occupancyData
                    : new List<OccupancyData>
                    {
                new OccupancyData { Category = "Все типы", BookingsCount = bookings.Count, OccupancyRate = 100 }
                    };
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка в GetFallbackRoomOccupancy: {ex.Message}");
                return new List<OccupancyData>();
            }
        }

        // Исправленный метод AnalyzePopularity:
        private void AnalyzePopularity(ReportDataDTO report, List<BookingDTO> bookings)
        {
            try
            {
                // Получаем ID бронирований
                var bookingIds = bookings.Select(b => b.Id).ToList();

                if (!bookingIds.Any())
                {
                    report.RoomPopularity = new List<PopularityData>();
                    report.ServicePopularity = new List<PopularityData>();
                    return;
                }

                // ПОПУЛЯРНОСТЬ НОМЕРОВ - исправленная версия
                // Сначала получаем данные из БД, затем форматируем
                var roomPopularityData = _context.Booking
                    .Include(b => b.Room)
                    .Where(b => bookingIds.Contains(b.Id))
                    .ToList()  // Materialize the query first
                    .GroupBy(b => b.Room)
                    .Select(g => new
                    {
                        Room = g.Key,
                        UsageCount = g.Count(),
                        Revenue = g.Sum(b => b.FinalCost)
                    })
                    .Where(x => x.Room != null)
                    .OrderByDescending(x => x.UsageCount)
                    .Take(10)
                    .ToList();

                // Теперь преобразуем в PopularityData
                report.RoomPopularity = roomPopularityData
                    .Select(x => new PopularityData
                    {
                        Name = $"Номер {x.Room.number}",
                        UsageCount = x.UsageCount,
                        Revenue = (decimal)x.Revenue
                    })
                    .ToList();

                // ПОПУЛЯРНОСТЬ УСЛУГ - исправленная версия
                var servicePopularityData = _context.StringService
                    .Include(ss => ss.AddService)
                    .Where(ss => bookingIds.Contains(ss.IdBooking))
                    .ToList()  // Materialize the query first
                    .GroupBy(ss => ss.AddService)
                    .Select(g => new
                    {
                        Service = g.Key,
                        UsageCount = g.Sum(ss => ss.count),
                        Revenue = g.Sum(ss => ss.cost)
                    })
                    .Where(x => x.Service != null)
                    .OrderByDescending(x => x.UsageCount)
                    .Take(10)
                    .ToList();

                report.ServicePopularity = servicePopularityData
                    .Select(x => new PopularityData
                    {
                        Name = x.Service.name,
                        UsageCount = x.UsageCount,
                        Revenue = (decimal)x.Revenue
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка в AnalyzePopularity: {ex.Message}");
                Debug.WriteLine($"StackTrace: {ex.StackTrace}");
                report.RoomPopularity = new List<PopularityData>();
                report.ServicePopularity = new List<PopularityData>();
            }
        }

        //// Исправленный метод GetServiceRevenueFromDatabase:
        //private List<RevenueData> GetServiceRevenueFromDatabase(List<int> bookingIds = null)
        //{
        //    try
        //    {
        //        IQueryable<StringService> query = _context.StringService
        //            .Include(ss => ss.AddService);

        //        if (bookingIds != null && bookingIds.Any())
        //        {
        //            query = query.Where(ss => bookingIds.Contains(ss.IdBooking));
        //        }

        //        // Materialize query first, then group in memory
        //        var servicesData = query
        //            .ToList()  // Execute query and bring data to memory
        //            .GroupBy(ss => ss.AddService?.name ?? "Неизвестная услуга")
        //            .Select(g => new
        //            {
        //                Category = g.Key,
        //                Amount = g.Sum(ss => ss.cost)
        //            })
        //            .Where(x => !string.IsNullOrEmpty(x.Category))
        //            .ToList();

        //        var totalAmount = servicesData.Sum(s => s.Amount);

        //        var serviceRevenue = servicesData
        //            .Select(s => new RevenueData
        //            {
        //                Category = s.Category,
        //                Amount = (decimal)s.Amount,
        //                Percentage = totalAmount > 0
        //                    ? Math.Round((decimal)s.Amount / (decimal)totalAmount * 100, 1)
        //                    : 0
        //            })
        //            .OrderByDescending(sr => sr.Amount)
        //            .ToList();

        //        return serviceRevenue;
        //    }
        //    catch (Exception ex)
        //    {
        //        Debug.WriteLine($"Ошибка при получении выручки по услугам: {ex.Message}");
        //        Debug.WriteLine($"StackTrace: {ex.StackTrace}");
        //        return new List<RevenueData>();
        //    }
        //}
        private List<RevenueData> GetServiceRevenueFromDatabase(List<int> bookingIds = null)
        {
            try
            {
                Debug.WriteLine($"Получение выручки по услугам. BookingIds: {bookingIds?.Count ?? 0}");

                IQueryable<StringService> query = _context.StringService
                    .Include(ss => ss.AddService);

                if (bookingIds != null && bookingIds.Any())
                {
                    query = query.Where(ss => bookingIds.Contains(ss.IdBooking));
                }

                // Получаем данные
                var servicesData = query
                    .ToList()
                    .Where(ss => ss.AddService != null) // Фильтруем null услуги
                    .GroupBy(ss => ss.AddService.name)
                    .Select(g => new
                    {
                        Category = g.Key,
                        Amount = g.Sum(ss => ss.cost)
                    })
                    .Where(x => !string.IsNullOrEmpty(x.Category))
                    .ToList();

                var totalAmount = servicesData.Sum(s => s.Amount);
                Debug.WriteLine($"Общая выручка по услугам: {totalAmount} руб.");

                var serviceRevenue = servicesData
                    .Select(s => new RevenueData
                    {
                        Category = s.Category,
                        Amount = (decimal)s.Amount,
                        Percentage = totalAmount > 0
                            ? Math.Round((decimal)s.Amount / (decimal)totalAmount * 100, 1)
                            : 0
                    })
                    .OrderByDescending(sr => sr.Amount)
                    .ToList();

                Debug.WriteLine($"Найдено услуг: {serviceRevenue.Count}");
                return serviceRevenue;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка при получении выручки по услугам: {ex.Message}");
                Debug.WriteLine($"StackTrace: {ex.StackTrace}");
                return new List<RevenueData>();
            }
        }

        // Исправленный метод CalculateSummary:
        private void CalculateSummary(ReportDataDTO report, List<BookingDTO> bookings, DateTime startDate, DateTime endDate)
        {
            try
            {
                // Расчет средней заполняемости
                if (report.RoomOccupancy.Any())
                {
                    report.AverageOccupancyRate = Math.Round(report.RoomOccupancy.Average(r => r.OccupancyRate), 1);
                }
                else
                {
                    // Альтернативный расчет заполняемости
                    var totalDays = Math.Max(1, (endDate - startDate).Days);
                    var totalRooms = _context.Room.Count(r => r.DeleteDate == null);

                    if (totalRooms > 0 && totalDays > 0)
                    {
                        var totalRoomNights = bookings.Sum(b => (b.DepartureDate - b.ArrivalDate).Days);
                        var availableRoomNights = totalRooms * totalDays;
                        report.AverageOccupancyRate = availableRoomNights > 0
                            ? Math.Round((decimal)totalRoomNights / availableRoomNights * 100, 1)
                            : 0;
                    }
                    else
                    {
                        report.AverageOccupancyRate = bookings.Any() ? 100 : 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка в CalculateSummary: {ex.Message}");
                report.AverageOccupancyRate = 0;
            }
        }



        // И метод CreateRealReportFromDatabase:
        //private ReportDataDTO CreateRealReportFromDatabase(DateTime startDate, DateTime endDate)
        //{
        //    try
        //    {
        //        Debug.WriteLine("Создаю отчет из реальных данных БД");

        //        var report = new ReportDataDTO
        //        {
        //            StartDate = startDate,
        //            EndDate = endDate,
        //            GeneratedDate = DateTime.Now
        //        };

        //        // Базовые запросы к БД
        //        var bookings = _context.Booking
        //            .Include("Room.TypeRoom.Comfort")
        //            .Include("Room.TypeRoom.Capacity")
        //            .Where(b => b.ArrivalDate >= startDate && b.ArrivalDate <= endDate)
        //            .ToList();

        //        report.TotalBookings = bookings.Count;
        //        report.TotalRevenue = (decimal)bookings.Sum(b => b.FinalCost);

        //        // Простой расчет заполняемости
        //        var totalRooms = _context.Room.Count(r => r.DeleteDate == null);
        //        if (totalRooms > 0)
        //        {
        //            var totalDays = Math.Max(1, (endDate - startDate).Days); // Минимум 1 день
        //            var bookedDays = bookings.Sum(b => (b.DepatureDate - b.ArrivalDate).Days);
        //            report.AverageOccupancyRate = (decimal)bookedDays / (totalRooms * totalDays) * 100;
        //        }

        //        // Простая группировка по типам номеров
        //        var roomTypes = _context.TypeRoom
        //            .Include("Comfort")
        //            .Include("Capacity")
        //            .Where(tr => tr.deleteDate == null)
        //            .ToList();

        //        foreach (var roomType in roomTypes)
        //        {
        //            var typeBookings = bookings
        //                .Where(b => b.Room != null && b.Room.TypeRoom != null && b.Room.TypeRoom.Id == roomType.Id)
        //                .ToList();

        //            if (typeBookings.Any())
        //            {
        //                report.RoomOccupancy.Add(new OccupancyData
        //                {
        //                    Category = $"{roomType.Comfort?.name} ({roomType.Capacity?.name})",
        //                    BookingsCount = typeBookings.Count,
        //                    OccupancyRate = report.TotalBookings > 0
        //                        ? (decimal)typeBookings.Count / report.TotalBookings * 100
        //                        : 0
        //                });

        //                report.RoomRevenue.Add(new RevenueData
        //                {
        //                    Category = $"{roomType.Comfort?.name} ({roomType.Capacity?.name})",
        //                    Amount = (decimal)typeBookings.Sum(b => b.FinalCost),
        //                    Percentage = report.TotalRevenue > 0
        //                        ? (decimal)typeBookings.Sum(b => b.FinalCost) / report.TotalRevenue * 100
        //                        : 0
        //                });
        //            }
        //        }

        //        // Услуги - получаем ID бронирований для запроса
        //        var bookingIds = bookings.Select(b => b.Id).ToList();
        //        var services = _context.StringService
        //            .Include("AddService")
        //            .Where(ss => bookingIds.Contains(ss.IdBooking))
        //            .GroupBy(ss => ss.AddService)
        //            .Select(g => new RevenueData
        //            {
        //                Category = g.Key.name,
        //                Amount = (decimal)g.Sum(ss => ss.cost),
        //                Percentage = report.TotalRevenue > 0
        //                    ? (decimal)g.Sum(ss => ss.cost) / report.TotalRevenue * 100
        //                    : 0
        //            })
        //            .ToList();

        //        report.ServiceRevenue = services;

        //        // Популярность номеров
        //        var roomPopularity = bookings
        //            .GroupBy(b => b.Room)
        //            .Select(g => new PopularityData
        //            {
        //                Name = $"Номер {g.Key?.number}",
        //                UsageCount = g.Count(),
        //                Revenue = (decimal)g.Sum(b => b.FinalCost)
        //            })
        //            .OrderByDescending(r => r.UsageCount)
        //            .Take(10)
        //            .ToList();

        //        report.RoomPopularity = roomPopularity;

        //        // Популярность услуг
        //        var servicePopularity = _context.StringService
        //            .Include("AddService")
        //            .Where(ss => bookingIds.Contains(ss.IdBooking))
        //            .GroupBy(ss => ss.AddService)
        //            .Select(g => new PopularityData
        //            {
        //                Name = g.Key.name,
        //                UsageCount = g.Sum(ss => ss.count),
        //                Revenue = (decimal)g.Sum(ss => ss.cost)
        //            })
        //            .OrderByDescending(s => s.UsageCount)
        //            .Take(10)
        //            .ToList();

        //        report.ServicePopularity = servicePopularity;

        //        return report;
        //    }
        //    catch (Exception ex)
        //    {
        //        Debug.WriteLine($"Ошибка при создании отчета из БД: {ex.Message}");
        //        return new ReportDataDTO
        //        {
        //            StartDate = startDate,
        //            EndDate = endDate,
        //            GeneratedDate = DateTime.Now
        //        };
        //    }
        //}
        private ReportDataDTO CreateRealReportFromDatabase(DateTime startDate, DateTime endDate)
        {
            try
            {
                Debug.WriteLine("Создаю отчет из реальных данных БД");

                var report = new ReportDataDTO
                {
                    StartDate = startDate,
                    EndDate = endDate,
                    GeneratedDate = DateTime.Now
                };

                // Получаем завершенные бронирования за период
                var bookings = _context.Booking
                    .Include("Room.TypeRoom.Comfort")
                    .Include("Room.TypeRoom.Capacity")
                    .Include("Status")
                    .Where(b => b.ArrivalDate >= startDate &&
                               b.ArrivalDate <= endDate &&
                               b.Status.name == "Завершено")
                    .ToList();

                Debug.WriteLine($"Найдено завершенных бронирований: {bookings.Count}");

                report.TotalBookings = bookings.Count;
                report.TotalRevenue = (decimal)bookings.Sum(b => b.FinalCost);

                // Группировка по типам номеров для заполняемости
                var roomOccupancy = bookings
                    .Where(b => b.Room != null && b.Room.TypeRoom != null)
                    .GroupBy(b => new
                    {
                        Comfort = b.Room.TypeRoom.Comfort?.name ?? "Не указан",
                        Capacity = b.Room.TypeRoom.Capacity?.name ?? "Не указана"
                    })
                    .Select(g => new OccupancyData
                    {
                        Category = $"{g.Key.Comfort} ({g.Key.Capacity})",
                        BookingsCount = g.Count(),
                        OccupancyRate = report.TotalBookings > 0
                            ? Math.Round((decimal)g.Count() / report.TotalBookings * 100, 1)
                            : 0
                    })
                    .OrderByDescending(r => r.BookingsCount)
                    .ToList();

                report.RoomOccupancy = roomOccupancy;

                // Выручка по типам номеров
                var roomRevenue = bookings
                    .Where(b => b.Room != null && b.Room.TypeRoom != null)
                    .GroupBy(b => new
                    {
                        Comfort = b.Room.TypeRoom.Comfort?.name ?? "Не указан",
                        Capacity = b.Room.TypeRoom.Capacity?.name ?? "Не указана"
                    })
                    .Select(g => new RevenueData
                    {
                        Category = $"{g.Key.Comfort} ({g.Key.Capacity})",
                        Amount = (decimal)g.Sum(b => b.FinalCost),
                        Percentage = report.TotalRevenue > 0
                            ? Math.Round((decimal)g.Sum(b => b.FinalCost) / report.TotalRevenue * 100, 1)
                            : 0
                    })
                    .OrderByDescending(r => r.Amount)
                    .ToList();

                report.RoomRevenue = roomRevenue;

                // Выручка по услугам
                var bookingIds = bookings.Select(b => b.Id).ToList();
                var services = GetServiceRevenueFromDatabase(bookingIds);
                report.ServiceRevenue = services;

                Debug.WriteLine($"Отчет создан: бронирований={report.TotalBookings}, выручка={report.TotalRevenue:N0} руб.");
                return report;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка при создании отчета из БД: {ex.Message}");
                return new ReportDataDTO
                {
                    StartDate = startDate,
                    EndDate = endDate,
                    GeneratedDate = DateTime.Now
                };
            }
        }
        //private List<BookingDTO> GetBookingsFromDatabase(DateTime startDate, DateTime endDate)
        //{
        //    try
        //    {
        //        // Используем LINQ запрос к базе данных с фильтром по завершенным бронированиям
        //        var bookings = _context.Booking
        //            .Include("Room")
        //            .Include("Room.TypeRoom")
        //            .Include("Room.TypeRoom.Comfort")
        //            .Include("Room.TypeRoom.Capacity")
        //            .Include("Status")
        //            .Include("StringService")
        //            .Include("StringService.AddService")
        //            .Where(b => b.ArrivalDate >= startDate && b.ArrivalDate <= endDate)
        //            .Where(b => b.Status != null && b.Status.name == "Завершено") // ТОЛЬКО ЗАВЕРШЕННЫЕ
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
        //                Capacity = b.Room?.TypeRoom?.Capacity?.name
        //            })
        //            .ToList();

        //        Debug.WriteLine($"Найдено завершенных бронирований: {bookings.Count}");
        //        return bookings;
        //    }
        //    catch (Exception ex)
        //    {
        //        Debug.WriteLine($"Ошибка при получении бронирований из БД: {ex.Message}");
        //        return new List<BookingDTO>();
        //    }
        //}
        private List<BookingDTO> GetBookingsFromDatabase(DateTime startDate, DateTime endDate)
        {
            try
            {
                var bookings = _context.Booking
                    .Include("Room")
                    .Include("Room.TypeRoom")
                    .Include("Room.TypeRoom.Comfort")
                    .Include("Room.TypeRoom.Capacity")
                    .Include("Status")
                    .Where(b => b.ArrivalDate >= startDate && b.ArrivalDate <= endDate)
                    .Where(b => b.Status != null && b.Status.name == "Завершено")
                    .ToList()
                    .Select(b => new BookingDTO
                    {
                        Id = b.Id,
                        UserId = b.IdUser,
                        RoomId = b.IdRoom,
                        ArrivalDate = b.ArrivalDate,
                        DepartureDate = b.DepatureDate,
                        FinalCost = (decimal)b.FinalCost,
                        StatusName = b.Status?.name,
                        RoomNumber = b.Room?.number,
                        Floor = b.Room?.floor,
                        // ВАЖНО: Правильное формирование RoomType
                        RoomType = GetRoomTypeDisplay(b.Room?.TypeRoom),
                        ComfortLevel = b.Room?.TypeRoom?.Comfort?.name,
                        Capacity = b.Room?.TypeRoom?.Capacity?.name
                    })
                    .ToList();

                Debug.WriteLine($"Найдено завершенных бронирований: {bookings.Count}");
                return bookings;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка при получении бронирований из БД: {ex.Message}");
                return new List<BookingDTO>();
            }
        }

        // Вспомогательный метод для формирования названия типа номера
        private string GetRoomTypeDisplay(TypeRoom typeRoom)
        {
            if (typeRoom == null) return "Не указан";

            var comfort = typeRoom.Comfort?.name ?? "Не указан";
            var capacity = typeRoom.Capacity?.name ?? "Не указана";

            return $"{comfort} ({capacity})";
        }

        //private void AnalyzeRevenue(ReportDataDTO report, List<BookingDTO> bookings)
        //{
        //    try
        //    {
        //        if (!bookings.Any())
        //        {
        //            report.TotalRevenue = 0;
        //            report.RoomRevenue = new List<RevenueData>();
        //            report.ServiceRevenue = GetServiceRevenueFromDatabase();
        //            return;
        //        }

        //        // Общая выручка из бронирований
        //        report.TotalRevenue = bookings.Sum(b => b.FinalCost);

        //        // Выручка по типам номеров
        //        var roomRevenue = bookings
        //            .Where(b => !string.IsNullOrEmpty(b.RoomType))
        //            .GroupBy(b => b.RoomType)
        //            .Select(g => new RevenueData
        //            {
        //                Category = g.Key,
        //                Amount = g.Sum(b => b.FinalCost),
        //                Percentage = report.TotalRevenue > 0
        //                    ? (g.Sum(b => b.FinalCost) / report.TotalRevenue) * 100
        //                    : 0
        //            })
        //            .OrderByDescending(r => r.Amount)
        //            .ToList();

        //        report.RoomRevenue = roomRevenue;

        //        // Выручка по услугам из базы данных
        //        report.ServiceRevenue = GetServiceRevenueFromDatabase(bookings.Select(b => b.Id).ToList());
        //    }
        //    catch (Exception ex)
        //    {
        //        Debug.WriteLine($"Ошибка в AnalyzeRevenue: {ex.Message}");
        //        report.TotalRevenue = 0;
        //        report.RoomRevenue = new List<RevenueData>();
        //        report.ServiceRevenue = GetServiceRevenueFromDatabase();
        //    }
        //}

        private void AnalyzeRevenue(ReportDataDTO report, List<BookingDTO> bookings)
        {
            try
            {
                if (!bookings.Any())
                {
                    report.TotalRevenue = 0;
                    report.RoomRevenue = new List<RevenueData>();
                    report.ServiceRevenue = GetServiceRevenueFromDatabase();
                    return;
                }

                // Общая выручка из бронирований
                report.TotalRevenue = bookings.Sum(b => b.FinalCost);
                Debug.WriteLine($"Общая выручка: {report.TotalRevenue:N0} руб.");

                // ВЫРУЧКА ПО ТИПАМ НОМЕРОВ - исправленная версия
                var roomRevenue = bookings
                    .Where(b => !string.IsNullOrEmpty(b.RoomType))
                    .GroupBy(b => b.RoomType)
                    .Select(g => new RevenueData
                    {
                        Category = g.Key,
                        Amount = g.Sum(b => b.FinalCost),
                        Percentage = report.TotalRevenue > 0
                            ? Math.Round((g.Sum(b => b.FinalCost) / report.TotalRevenue) * 100, 1)
                            : 0
                    })
                    .OrderByDescending(r => r.Amount)
                    .ToList();

                // Если нет данных по RoomType, пробуем по ComfortLevel и Capacity
                if (!roomRevenue.Any())
                {
                    roomRevenue = bookings
                        .Where(b => !string.IsNullOrEmpty(b.ComfortLevel) && !string.IsNullOrEmpty(b.Capacity))
                        .GroupBy(b => $"{b.ComfortLevel} ({b.Capacity})")
                        .Select(g => new RevenueData
                        {
                            Category = g.Key,
                            Amount = g.Sum(b => b.FinalCost),
                            Percentage = report.TotalRevenue > 0
                                ? Math.Round((g.Sum(b => b.FinalCost) / report.TotalRevenue) * 100, 1)
                                : 0
                        })
                        .OrderByDescending(r => r.Amount)
                        .ToList();
                }

                report.RoomRevenue = roomRevenue;
                Debug.WriteLine($"Выручка по типам номеров: {roomRevenue.Count} категорий");

                // ВЫРУЧКА ПО УСЛУГАМ из базы данных
                report.ServiceRevenue = GetServiceRevenueFromDatabase(bookings.Select(b => b.Id).ToList());
                Debug.WriteLine($"Выручка по услугам: {report.ServiceRevenue.Count} услуг");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка в AnalyzeRevenue: {ex.Message}");
                Debug.WriteLine($"StackTrace: {ex.StackTrace}");

                report.TotalRevenue = bookings.Sum(b => b.FinalCost);
                report.RoomRevenue = new List<RevenueData>();
                report.ServiceRevenue = GetServiceRevenueFromDatabase();
            }
        }





    }
}