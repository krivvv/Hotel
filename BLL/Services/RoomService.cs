////using DAL;
////using BLL.DTO;
////using System;
////using System.Collections.Generic;
////using System.Linq;

////namespace BLL.Services
////{
////    public class RoomService : IDisposable
////    {
////        private readonly HotelContext _context;

////        public RoomService()
////        {
////            _context = new HotelContext();
////        }
////        public void Dispose()
////        {
////            _context?.Dispose();
////        }

////        public List<RoomDTO> GetAvailableRooms(DateTime arrivalDate, DateTime departureDate, int guests)
////        {
////            if (arrivalDate >= departureDate)
////                return new List<RoomDTO>();

////            var availableRooms = _context.Room
////                .Include("TypeRoom")
////                .Include("TypeRoom.Capacity")
////                .Include("TypeRoom.Comfort")
////                .Where(r => r.DeleteDate == null &&
////                           r.TypeRoom.Capacity.Id >= guests &&
////                           !_context.Booking.Any(b => b.IdRoom == r.Id &&
////                                                     b.ArrivalDate < departureDate &&
////                                                     b.DepatureDate > arrivalDate &&
////                                                     (b.Status.name == "Подтверждено" ||
////                                                      b.Status.name == "Активно")))
////                .ToList();

////            var uniqueRooms = availableRooms
////                .GroupBy(r => r.TypeRoom.Id)
////                .Select(g => g.First())
////                .ToList();

////            return uniqueRooms.Select(r => new RoomDTO
////            {
////                Id = r.Id,
////                Number = r.number,
////                Floor = r.floor,
////                TypeName = r.TypeRoom.Comfort.name,
////                ComfortLevel = r.TypeRoom.Comfort.name,
////                Capacity = r.TypeRoom.Capacity.name,
////                Cost = r.TypeRoom.cost,
////                Description = r.TypeRoom.description
////            }).ToList();
////        }


////        public RoomDTO GetRoomById(int roomId)
////        {
////            try
////            {
////                var room = _context.Room
////                    .Include("TypeRoom")
////                    .Include("TypeRoom.Comfort")
////                    .Include("TypeRoom.Capacity")
////                    .FirstOrDefault(r => r.Id == roomId);

////                if (room == null) return null;

////                return new RoomDTO
////                {
////                    Id = room.Id,
////                    Number = room.number,
////                    Floor = room.floor,
////                    Cost = room.TypeRoom.cost,
////                    ComfortLevel = room.TypeRoom.Comfort?.name,
////                    Capacity = room.TypeRoom.Capacity?.name
////                };
////            }
////            catch (Exception ex)
////            {
////                Console.WriteLine($"Ошибка при загрузке номера: {ex.Message}");
////                return null;
////            }
////        }
////    }
////}
//using DAL;
//using BLL.DTO;
//using System;
//using System.Collections.Generic;
//using System.Linq;

//namespace BLL.Services
//{
//    public class RoomService : IDisposable
//    {
//        private readonly HotelContext _context;

//        public RoomService()
//        {
//            _context = new HotelContext();
//        }

//        public void Dispose()
//        {
//            _context?.Dispose();
//        }

//        // Получение всех номеров
//        public List<RoomDTO> GetAllRooms()
//        {
//            try
//            {
//                var rooms = _context.Room
//                    .Include("TypeRoom")
//                    .Include("TypeRoom.Capacity")
//                    .Include("TypeRoom.Comfort")
//                    .Where(r => r.DeleteDate == null)
//                    .ToList();

//                return rooms.Select(r => new RoomDTO
//                {
//                    Id = r.Id,
//                    Number = r.number,
//                    Floor = r.floor,
//                    TypeName = r.TypeRoom.Comfort?.name ?? "Не указан",
//                    ComfortLevel = r.TypeRoom.Comfort?.name ?? "Не указан",
//                    Capacity = r.TypeRoom.Capacity?.name ?? "Не указана",
//                    Cost = r.TypeRoom?.cost ?? 0,
//                    Description = r.TypeRoom?.description
//                }).ToList();
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"Ошибка при загрузке номеров: {ex.Message}");
//                return new List<RoomDTO>();
//            }
//        }

//        // Получение типов номеров для ComboBox
//        public List<RoomDTO> GetRoomTypes()
//        {
//            try
//            {
//                return _context.TypeRoom
//                    .Include("Comfort")
//                    .Include("Capacity")
//                    .Where(rt => rt.deleteDate == null)
//                    .Select(rt => new RoomDTO
//                    {
//                        Id = rt.Id,
//                        TypeName = $"{rt.Comfort.name} ({rt.Capacity.name}) - {rt.cost} руб.",
//                        Cost = rt.cost,
//                        ComfortLevel = rt.Comfort.name,
//                        Capacity = rt.Capacity.name
//                    }).ToList();
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"Ошибка при загрузке типов номеров: {ex.Message}");
//                return new List<RoomDTO>();
//            }
//        }

//        // Добавление номера
//        public bool AddRoom(RoomDTO room)
//        {
//            try
//            {
//                // Проверяем, существует ли уже номер с таким номером
//                if (_context.Room.Any(r => r.number == room.Number && r.DeleteDate == null))
//                {
//                    return false;
//                }

//                var newRoom = new DAL.Room
//                {
//                    number = room.Number,
//                    floor = room.Floor,
//                    IdTypeRoom = room.IdTypeRoom,
//                    CreateDate = DateTime.Now
//                };

//                _context.Room.Add(newRoom);
//                _context.SaveChanges();
//                return true;
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"Ошибка при добавлении номера: {ex.Message}");
//                return false;
//            }
//        }

//        // Обновление номера
//        public bool UpdateRoom(RoomDTO room)
//        {
//            try
//            {
//                var existingRoom = _context.Room.FirstOrDefault(r => r.Id == room.Id);
//                if (existingRoom == null) return false;

//                // Проверяем, не занят ли новый номер другим номером
//                if (_context.Room.Any(r => r.number == room.Number && r.Id != room.Id && r.DeleteDate == null))
//                {
//                    return false;
//                }

//                existingRoom.number = room.Number;
//                existingRoom.floor = room.Floor;
//                existingRoom.IdTypeRoom = room.IdTypeRoom;

//                _context.SaveChanges();
//                return true;
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"Ошибка при обновлении номера: {ex.Message}");
//                return false;
//            }
//        }

//        // Удаление номера (мягкое удаление)
//        public bool DeleteRoom(int roomId)
//        {
//            try
//            {
//                var room = _context.Room.FirstOrDefault(r => r.Id == roomId);
//                if (room == null) return false;

//                // Проверяем, есть ли активные бронирования
//                var hasActiveBookings = _context.Booking.Any(b =>
//                    b.IdRoom == roomId &&
//                    b.DepatureDate >= DateTime.Now &&
//                    (b.Status.name == "Подтверждено" || b.Status.name == "Активно"));

//                if (hasActiveBookings)
//                {
//                    return false;
//                }

//                room.DeleteDate = DateTime.Now;
//                _context.SaveChanges();
//                return true;
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"Ошибка при удалении номера: {ex.Message}");
//                return false;
//            }
//        }

//        // Ваши существующие методы
//        public List<RoomDTO> GetAvailableRooms(DateTime arrivalDate, DateTime departureDate, int guests)
//        {
//            if (arrivalDate >= departureDate)
//                return new List<RoomDTO>();

//            var availableRooms = _context.Room
//                .Include("TypeRoom")
//                .Include("TypeRoom.Capacity")
//                .Include("TypeRoom.Comfort")
//                .Where(r => r.DeleteDate == null &&
//                           r.TypeRoom.Capacity.Id >= guests &&
//                           !_context.Booking.Any(b => b.IdRoom == r.Id &&
//                                                     b.ArrivalDate < departureDate &&
//                                                     b.DepatureDate > arrivalDate &&
//                                                     (b.Status.name == "Подтверждено" ||
//                                                      b.Status.name == "Активно")))
//                .ToList();

//            var uniqueRooms = availableRooms
//                .GroupBy(r => r.TypeRoom.Id)
//                .Select(g => g.First())
//                .ToList();

//            return uniqueRooms.Select(r => new RoomDTO
//            {
//                Id = r.Id,
//                Number = r.number,
//                Floor = r.floor,
//                TypeName = r.TypeRoom.Comfort.name,
//                ComfortLevel = r.TypeRoom.Comfort.name,
//                Capacity = r.TypeRoom.Capacity.name,
//                Cost = r.TypeRoom.cost,
//                Description = r.TypeRoom.description
//            }).ToList();
//        }

//        public RoomDTO GetRoomById(int roomId)
//        {
//            try
//            {
//                var room = _context.Room
//                    .Include("TypeRoom")
//                    .Include("TypeRoom.Comfort")
//                    .Include("TypeRoom.Capacity")
//                    .FirstOrDefault(r => r.Id == roomId);

//                if (room == null) return null;

//                return new RoomDTO
//                {
//                    Id = room.Id,
//                    Number = room.number,
//                    Floor = room.floor,
//                    Cost = room.TypeRoom.cost,
//                    ComfortLevel = room.TypeRoom.Comfort?.name,
//                    Capacity = room.TypeRoom.Capacity?.name
//                };
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"Ошибка при загрузке номера: {ex.Message}");
//                return null;
//            }
//        }

//    }
//}
using DAL;
using BLL.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;

namespace BLL.Services
{
    public class RoomService : IDisposable
    {
        private readonly HotelContext _context;

        public RoomService()
        {
            _context = new HotelContext();
        }

        public void Dispose()
        {
            _context?.Dispose();
        }

        // Получение всех номеров
        public List<RoomDTO> GetAllRooms()
        {
            try
            {
                var rooms = _context.Room
                    .Include("TypeRoom")
                    .Include("TypeRoom.Capacity")
                    .Include("TypeRoom.Comfort")
                    .Where(r => r.DeleteDate == null)
                    .ToList();

                return rooms.Select(r => new RoomDTO
                {
                    Id = r.Id,
                    Number = r.number,
                    Floor = r.floor,
                    TypeName = r.TypeRoom.Comfort?.name ?? "Не указан",
                    ComfortLevel = r.TypeRoom.Comfort?.name ?? "Не указан",
                    Capacity = r.TypeRoom.Capacity?.name ?? "Не указана",
                    Cost = r.TypeRoom?.cost ?? 0,
                    Description = r.TypeRoom?.description,
                    IdTypeRoom = r.IdTypeRoom // Добавляем IdTypeRoom
                }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке номеров: {ex.Message}");
                return new List<RoomDTO>();
            }
        }

        // Проверка доступности номера на конкретные даты
        public bool IsRoomAvailable(int roomId, DateTime arrivalDate, DateTime departureDate)
        {
            try
            {
                // 1. Проверяем корректность входных данных
                if (roomId <= 0)
                {
                    return false;
                }

                if (arrivalDate >= departureDate)
                {
                    return false;
                }

                // 2. Получаем список бронирований для этой комнаты в указанный период
                var bookings = GetBookingsForRoom(roomId, arrivalDate, departureDate);

                // 3. Если есть хоть одно активное бронирование в этот период - комната занята
                if (bookings != null && bookings.Any())
                {
                    return false;
                }

                // 4. Комната свободна
                return true;
            }
            catch (Exception ex)
            {
                // Логируем ошибку
                Console.WriteLine($"Ошибка при проверке доступности комнаты {roomId}: {ex.Message}");

                // В случае ошибки предполагаем, что комната недоступна (более безопасный вариант)
                return false;
            }
        }

        // Получение бронирований для комнаты в указанный период
        private List<Booking> GetBookingsForRoom(int roomId, DateTime arrivalDate, DateTime departureDate)
        {
            try
            {
                // Получаем активные бронирования для комнаты на указанный период
                var bookings = _context.Booking
                    .Include(b => b.Status)
                    .Where(b => b.IdRoom == roomId
                        && b.ArrivalDate < departureDate
                        && b.DepatureDate > arrivalDate
                        && (b.Status.name == "Подтверждено" || b.Status.name == "Активно"))
                    .ToList();

                return bookings;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при получении бронирований для комнаты {roomId}: {ex.Message}");
                return new List<Booking>();
            }
        }

        //// Получение доступных номеров на период
        //public List<RoomDTO> GetAvailableRooms(DateTime arrivalDate, DateTime departureDate, int guestsCount)
        //{
        //    try
        //    {
        //        if (arrivalDate >= departureDate)
        //            return new List<RoomDTO>();

        //        var availableRooms = _context.Room
        //            .Include("TypeRoom")
        //            .Include("TypeRoom.Capacity")
        //            .Include("TypeRoom.Comfort")
        //            .Where(r => r.DeleteDate == null &&
        //                       r.TypeRoom.Capacity.name != null &&
        //                       Convert.ToInt32(r.TypeRoom.Capacity.name) >= guestsCount &&
        //                       !_context.Booking.Any(b => b.IdRoom == r.Id &&
        //                                                 b.ArrivalDate < departureDate &&
        //                                                 b.DepatureDate > arrivalDate &&
        //                                                 (b.Status.name == "Подтверждено" ||
        //                                                  b.Status.name == "Активно")))
        //            .ToList();

        //        var uniqueRooms = availableRooms
        //            .GroupBy(r => r.TypeRoom.Id)
        //            .Select(g => g.First())
        //            .ToList();

        //        return uniqueRooms.Select(r => new RoomDTO
        //        {
        //            Id = r.Id,
        //            Number = r.number,
        //            Floor = r.floor,
        //            TypeName = r.TypeRoom.Comfort?.name ?? "Не указан",
        //            ComfortLevel = r.TypeRoom.Comfort?.name ?? "Не указан",
        //            Capacity = r.TypeRoom.Capacity?.name ?? "Не указана",
        //            Cost = r.TypeRoom?.cost ?? 0,
        //            Description = r.TypeRoom?.description,
        //            IdTypeRoom = r.IdTypeRoom
        //        }).ToList();
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Ошибка при поиске доступных номеров: {ex.Message}");
        //        return new List<RoomDTO>();
        //    }
        //}

        // Получение комнаты по ID
        public RoomDTO GetRoomById(int roomId)
        {
            try
            {
                var room = _context.Room
                    .Include("TypeRoom")
                    .Include("TypeRoom.Comfort")
                    .Include("TypeRoom.Capacity")
                    .FirstOrDefault(r => r.Id == roomId);

                if (room == null) return null;

                return new RoomDTO
                {
                    Id = room.Id,
                    Number = room.number,
                    Floor = room.floor,
                    Cost = room.TypeRoom.cost,
                    ComfortLevel = room.TypeRoom.Comfort?.name,
                    Capacity = room.TypeRoom.Capacity?.name,
                    TypeName = room.TypeRoom.Comfort?.name,
                    Description = room.TypeRoom?.description,
                    IdTypeRoom = room.IdTypeRoom
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке номера: {ex.Message}");
                return null;
            }
        }

        // Получение типов номеров для ComboBox
        public List<RoomDTO> GetRoomTypes()
        {
            try
            {
                return _context.TypeRoom
                    .Include("Comfort")
                    .Include("Capacity")
                    .Where(rt => rt.deleteDate == null)
                    .Select(rt => new RoomDTO
                    {
                        Id = rt.Id,
                        TypeName = $"{rt.Comfort.name} ({rt.Capacity.name}) - {rt.cost} руб.",
                        Cost = rt.cost,
                        ComfortLevel = rt.Comfort.name,
                        Capacity = rt.Capacity.name
                    }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке типов номеров: {ex.Message}");
                return new List<RoomDTO>();
            }
        }

        // Добавление номера
        public bool AddRoom(RoomDTO room)
        {
            try
            {
                // Проверяем, существует ли уже номер с таким номером
                if (_context.Room.Any(r => r.number == room.Number && r.DeleteDate == null))
                {
                    return false;
                }

                var newRoom = new DAL.Room
                {
                    number = room.Number,
                    floor = room.Floor,
                    IdTypeRoom = room.IdTypeRoom,
                    CreateDate = DateTime.Now
                };

                _context.Room.Add(newRoom);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при добавлении номера: {ex.Message}");
                return false;
            }
        }

        // Обновление номера
        public bool UpdateRoom(RoomDTO room)
        {
            try
            {
                var existingRoom = _context.Room.FirstOrDefault(r => r.Id == room.Id);
                if (existingRoom == null) return false;

                // Проверяем, не занят ли новый номер другим номером
                if (_context.Room.Any(r => r.number == room.Number && r.Id != room.Id && r.DeleteDate == null))
                {
                    return false;
                }

                existingRoom.number = room.Number;
                existingRoom.floor = room.Floor;
                existingRoom.IdTypeRoom = room.IdTypeRoom;

                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при обновлении номера: {ex.Message}");
                return false;
            }
        }

        // Удаление номера (мягкое удаление)
        public bool DeleteRoom(int roomId)
        {
            try
            {
                var room = _context.Room.FirstOrDefault(r => r.Id == roomId);
                if (room == null) return false;

                // Проверяем, есть ли активные бронирования
                var hasActiveBookings = _context.Booking.Any(b =>
                    b.IdRoom == roomId &&
                    b.DepatureDate >= DateTime.Now &&
                    (b.Status.name == "Подтверждено" || b.Status.name == "Активно"));

                if (hasActiveBookings)
                {
                    return false;
                }

                room.DeleteDate = DateTime.Now;
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при удалении номера: {ex.Message}");
                return false;
            }
        }




        // В RoomService.cs замените метод GetAvailableRooms на этот:
        public List<RoomDTO> GetAvailableRooms(DateTime arrivalDate, DateTime departureDate, int guestsCount)
        {
            try
            {
                Console.WriteLine($"=== ПОИСК НОМЕРОВ ===");
                Console.WriteLine($"Даты: {arrivalDate:dd.MM.yyyy} - {departureDate:dd.MM.yyyy}");
                Console.WriteLine($"Гостей: {guestsCount}");

                if (arrivalDate >= departureDate)
                {
                    Console.WriteLine("ОШИБКА: Дата заезда позже или равна дате выезда");
                    return new List<RoomDTO>();
                }

                // 1. Получаем все активные статусы (которые означают, что комната занята)
                var activeStatuses = _context.Status
                    .Where(s => s.name == "Подтверждено" || s.name == "Активно" || s.name == "Завершено")
                    .Select(s => s.Id)
                    .ToList();

                Console.WriteLine($"Активных статусов: {activeStatuses.Count}");

                // 2. Получаем все номера, которые не удалены
                var allRooms = _context.Room
                    .Include(r => r.TypeRoom)
                    .Include(r => r.TypeRoom.Comfort)
                    .Include(r => r.TypeRoom.Capacity)
                    .Where(r => r.DeleteDate == null)
                    .ToList();

                Console.WriteLine($"Всего номеров в отеле: {allRooms.Count}");

                // 3. Получаем ВСЕ бронирования (для отладки)
                var allBookings = _context.Booking.ToList();
                Console.WriteLine($"Всего бронирований в базе: {allBookings.Count}");

                // 4. Получаем бронирования, которые пересекаются с нашими датами и имеют активный статус
                var conflictingBookings = _context.Booking
                    .Where(b =>
                        // Проверяем пересечение дат
                        !(b.DepatureDate <= arrivalDate || b.ArrivalDate >= departureDate) &&
                        // Проверяем статус (комната занята)
                        activeStatuses.Contains(b.IdStatus))
                    .Select(b => b.IdRoom)
                    .Distinct()
                    .ToList();

                Console.WriteLine($"Занятых номеров на указанные даты: {conflictingBookings.Count}");

                // 5. Отладочная информация по каждому номеру
                foreach (var room in allRooms)
                {
                    var bookingsForRoom = _context.Booking
                        .Where(b => b.IdRoom == room.Id)
                        .ToList();

                    Console.WriteLine($"\nНомер {room.number} (ID: {room.Id}):");
                    Console.WriteLine($"  Всего бронирований: {bookingsForRoom.Count}");

                    var activeBookingsForRoom = bookingsForRoom
                        .Where(b => activeStatuses.Contains(b.IdStatus))
                        .ToList();

                    foreach (var booking in activeBookingsForRoom)
                    {
                        var status = _context.Status.FirstOrDefault(s => s.Id == booking.IdStatus);
                        Console.WriteLine($"  Бронирование ID:{booking.Id}: {booking.ArrivalDate:dd.MM.yyyy} - {booking.DepatureDate:dd.MM.yyyy} (Статус: {status?.name})");

                        // Проверяем пересечение дат
                        bool overlaps = !(booking.DepatureDate <= arrivalDate || booking.ArrivalDate >= departureDate);
                        Console.WriteLine($"    Пересекается с нашими датами: {overlaps}");
                    }
                }

                // 6. Фильтруем номера
                var availableRooms = allRooms
                    .Where(r => {
                        // Проверяем, есть ли конфликтующие бронирования
                        bool isOccupied = conflictingBookings.Contains(r.Id);

                        // Проверяем вместимость
                        bool hasCapacity = CheckRoomCapacity(r, guestsCount);

                        if (!isOccupied && hasCapacity)
                        {
                            Console.WriteLine($"✓ Номер {r.number} - ДОСТУПЕН");
                            return true;
                        }
                        else
                        {
                            Console.WriteLine($"✗ Номер {r.number} - НЕДОСТУПЕН (Занят: {isOccupied}, Вместимость: {hasCapacity})");
                            return false;
                        }
                    })
                    .ToList();

                Console.WriteLine($"\nИТОГО: Найдено {availableRooms.Count} доступных номеров");

                // 7. Преобразуем в DTO
                var result = availableRooms.Select(r => new RoomDTO
                {
                    Id = r.Id,
                    Number = r.number,
                    Floor = r.floor,
                    TypeName = r.TypeRoom?.Comfort?.name ?? "Не указан",
                    ComfortLevel = r.TypeRoom?.Comfort?.name ?? "Не указан",
                    Capacity = r.TypeRoom?.Capacity?.name ?? "Не указана",
                    Cost = r.TypeRoom?.cost ?? 0,
                    Description = r.TypeRoom?.description,
                    IdTypeRoom = r.IdTypeRoom
                }).ToList();

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ОШИБКА при поиске номеров: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
                return new List<RoomDTO>();
            }
        }

        // Вспомогательный метод для проверки вместимости
        private bool CheckRoomCapacity(DAL.Room room, int requestedGuests)
        {
            if (room.TypeRoom?.Capacity?.name == null)
                return true; // Если вместимость не указана, считаем что подходит

            string capacityName = room.TypeRoom.Capacity.name;

            // Сначала пытаемся извлечь число из названия
            var match = System.Text.RegularExpressions.Regex.Match(capacityName, @"\d+");
            if (match.Success && int.TryParse(match.Value, out int capacity))
            {
                return capacity >= requestedGuests;
            }

            // Если нет числа, используем словарь соответствий
            var capacityMapping = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
    {
        {"Одноместный", 1},
        {"Двухместный", 2},
        {"Двуместный", 2},
        {"Трехместный", 3},
        {"Треместный", 3},
        {"Четырехместный", 4},
        {"Четыреместный", 4},
        {"Семейный", 4},
        {"Для одного", 1},
        {"Для двоих", 2},
        {"Для троих", 3},
        {"Для четверых", 4},
        {"Single", 1},
        {"Double", 2},
        {"Triple", 3},
        {"Quad", 4}
    };

            if (capacityMapping.TryGetValue(capacityName, out int mappedCapacity))
            {
                return mappedCapacity >= requestedGuests;
            }

            // Если не можем определить, считаем что подходит
            Console.WriteLine($"Не удалось определить вместимость: '{capacityName}'");
            return true;
        }


        // Метод для восстановления номера
        public bool RestoreRoom(int roomId)
        {
            try
            {
                var room = _context.Room.FirstOrDefault(r => r.Id == roomId);
                if (room == null) return false;

                room.DeleteDate = null;
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при восстановлении номера: {ex.Message}");
                return false;
            }
        }

        // Метод для проверки, используется ли номер в активных бронированиях
        public bool IsRoomUsedInActiveBookings(int roomId)
        {
            try
            {
                var hasActiveBookings = _context.Booking.Any(b =>
                    b.IdRoom == roomId &&
                    b.DepatureDate >= DateTime.Now &&
                    (b.Status.name == "Подтверждено" || b.Status.name == "Активно"));

                return hasActiveBookings;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка проверки бронирований: {ex.Message}");
                return true; // В случае ошибки предполагаем, что номер используется
            }
        }
        // RoomService.cs

        // RoomService.cs - метод GetAllRooms
        public List<RoomDTO> GetAllRooms2()
        {
            try
            {
                var rooms = _context.Room
                    .Include("TypeRoom")
                    .Include("TypeRoom.Capacity")
                    .Include("TypeRoom.Comfort")
                    .ToList(); // Убрали условие Where(r => r.DeleteDate == null)

                return rooms.Select(r => new RoomDTO
                {
                    Id = r.Id,
                    Number = r.number,
                    Floor = r.floor,
                    TypeName = r.TypeRoom.Comfort?.name ?? "Не указан",
                    ComfortLevel = r.TypeRoom.Comfort?.name ?? "Не указан",
                    Capacity = r.TypeRoom.Capacity?.name ?? "Не указана",
                    Cost = r.TypeRoom?.cost ?? 0,
                    Description = r.TypeRoom?.description,
                    IdTypeRoom = r.IdTypeRoom,
                    // Добавляем даты
                    DeleteDate = r.DeleteDate,
                    CreateDate = r.CreateDate
                }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке номеров: {ex.Message}");
                return new List<RoomDTO>();
            }
        }
        
    }

}