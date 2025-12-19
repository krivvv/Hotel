using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using System.IO;
using BLL.DTO;
using DAL;

namespace BLL.Services
{
    public class TypeRoomService : IDisposable
    {
        private readonly HotelContext _context;

        public TypeRoomService()
        {
            _context = new HotelContext();
        }

        public void Dispose()
        {
            _context?.Dispose();
        }

        // Получение всех типов номеров
        public List<TypeRoomDTO> GetAllTypeRooms()
        {
            try
            {
                var typeRooms = _context.TypeRoom
                    .Include(tr => tr.Comfort)
                    .Include(tr => tr.Capacity)
                    .Include(tr => tr.Room)
                    //.Where(tr => tr.deleteDate == null)
                    .ToList();

                var result = typeRooms.Select(tr => new TypeRoomDTO
                {
                    Id = tr.Id,
                    ComfortName = tr.Comfort?.name ?? "Не указано",
                    CapacityName = tr.Capacity?.name ?? "Не указано",
                    IdComfort = tr.IdComfort,
                    IdCapacity = tr.IdSize,
                    Cost = tr.cost,
                    Description = tr.description,
                    PhotoBytes = tr.photo,
                    CreateDate = tr.CreateDate,
                    DeleteDate = tr.deleteDate,
                    RoomCount = tr.Room?.Count(r => r.DeleteDate == null) ?? 0
                }).ToList();

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке типов номеров: {ex.Message}");
                return new List<TypeRoomDTO>();
            }
        }

        // Получение всех уровней комфорта
        public List<ComfortDTO> GetComfortLevels()
        {
            try
            {
                return _context.Comfort
                    .Select(c => new ComfortDTO
                    {
                        Id = c.Id,
                        Name = c.name
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке уровней комфорта: {ex.Message}");
                return new List<ComfortDTO>();
            }
        }

        // Получение всех вместимостей
        public List<CapacityDTO> GetCapacities()
        {
            try
            {
                return _context.Capacity
                    .Select(c => new CapacityDTO
                    {
                        Id = c.Id,
                        Name = c.name
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке вместимостей: {ex.Message}");
                return new List<CapacityDTO>();
            }
        }

        // Получение номера по типу
        public List<RoomDTO> GetRoomsByType(int typeRoomId)
        {
            try
            {
                var rooms = _context.Room
                    .Include(r => r.TypeRoom)
                    .Include(r => r.TypeRoom.Comfort)
                    .Include(r => r.TypeRoom.Capacity)
                    .Where(r => r.IdTypeRoom == typeRoomId && r.DeleteDate == null)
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
                    Description = r.TypeRoom?.description
                }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке номеров: {ex.Message}");
                return new List<RoomDTO>();
            }
        }

        // Добавление нового типа номера
        public bool AddTypeRoom(TypeRoomDTO typeRoomDto)
        {
            try
            {
                // Проверяем, нет ли уже такого типа
                if (_context.TypeRoom.Any(tr =>
                    tr.IdComfort == typeRoomDto.IdComfort &&
                    tr.IdSize == typeRoomDto.IdCapacity &&
                    tr.deleteDate == null))
                {
                    return false;
                }

                var newTypeRoom = new DAL.TypeRoom
                {
                    IdComfort = typeRoomDto.IdComfort,
                    IdSize = typeRoomDto.IdCapacity,
                    cost = typeRoomDto.Cost,
                    description = typeRoomDto.Description,
                    photo = typeRoomDto.PhotoBytes,
                    CreateDate = DateTime.Now
                };

                _context.TypeRoom.Add(newTypeRoom);
                _context.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при добавлении типа номера: {ex.Message}");
                return false;
            }
        }

        // Обновление типа номера
        // Обновление типа номера
        public bool UpdateTypeRoom(TypeRoomDTO typeRoomDto)
        {
            try
            {
                var typeRoom = _context.TypeRoom.FirstOrDefault(tr => tr.Id == typeRoomDto.Id);
                if (typeRoom == null) return false;

                // Проверяем, не занята ли комбинация другим типом (только для активных)
                if (_context.TypeRoom.Any(tr =>
                    tr.IdComfort == typeRoomDto.IdComfort &&
                    tr.IdSize == typeRoomDto.IdCapacity &&
                    tr.Id != typeRoomDto.Id &&
                    tr.deleteDate == null))  // Только проверяем активные типы
                {
                    return false;
                }

                typeRoom.IdComfort = typeRoomDto.IdComfort;
                typeRoom.IdSize = typeRoomDto.IdCapacity;
                typeRoom.cost = typeRoomDto.Cost;
                typeRoom.description = typeRoomDto.Description;

                if (typeRoomDto.PhotoBytes != null)
                {
                    typeRoom.photo = typeRoomDto.PhotoBytes;
                }

                // ВОССТАНОВЛЕНИЕ: если тип был удален, сбрасываем дату удаления
                if (typeRoom.deleteDate != null)
                {
                    typeRoom.deleteDate = null;
                }

                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при обновлении типа номера: {ex.Message}");
                return false;
            }
        }
        // Восстановление удаленного типа номера
        public bool RestoreTypeRoom(int typeRoomId)
        {
            try
            {
                var typeRoom = _context.TypeRoom.FirstOrDefault(tr => tr.Id == typeRoomId);
                if (typeRoom == null) return false;

                // Проверяем, не занята ли комбинация другим активным типом
                if (_context.TypeRoom.Any(tr =>
                    tr.IdComfort == typeRoom.IdComfort &&
                    tr.IdSize == typeRoom.IdSize &&
                    tr.Id != typeRoomId &&
                    tr.deleteDate == null))
                {
                    return false;
                }

                typeRoom.deleteDate = null;  // Сбрасываем дату удаления
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при восстановлении типа номера: {ex.Message}");
                return false;
            }
        }

        // Удаление типа номера (мягкое удаление)
        public bool DeleteTypeRoom(int typeRoomId)
        {
            try
            {
                var typeRoom = _context.TypeRoom
                    .Include(tr => tr.Room)
                    .FirstOrDefault(tr => tr.Id == typeRoomId);

                if (typeRoom == null) return false;

                // Проверяем, есть ли активные номера этого типа
                var hasActiveRooms = typeRoom.Room?.Any(r => r.DeleteDate == null) ?? false;
                if (hasActiveRooms)
                {
                    return false;
                }

                // Проверяем, есть ли активные бронирования
                var hasActiveBookings = _context.Booking
                    .Any(b => b.Room.TypeRoom.Id == typeRoomId &&
                             b.DepatureDate >= DateTime.Now &&
                             (b.Status.name == "Подтверждено" || b.Status.name == "Активно"));

                if (hasActiveBookings)
                {
                    return false;
                }

                typeRoom.deleteDate = DateTime.Now;
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при удалении типа номера: {ex.Message}");
                return false;
            }
        }

        // В классе TypeRoomService добавьте метод:

        public byte[] LoadPhotoFromPath(string filePath)
        {
            try
            {
                if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
                {
                    Console.WriteLine($"Файл не найден: {filePath}");
                    return null;
                }

                // Проверяем размер файла
                var fileInfo = new FileInfo(filePath);
                if (fileInfo.Length > 10 * 1024 * 1024) // 10 MB максимум
                {
                    Console.WriteLine($"Файл слишком большой: {fileInfo.Length} bytes");
                    return null;
                }

                // Проверяем расширение файла
                var extension = Path.GetExtension(filePath).ToLower();
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".bmp", ".gif" };
                if (!allowedExtensions.Contains(extension))
                {
                    Console.WriteLine($"Неподдерживаемый формат файла: {extension}");
                    return null;
                }

                return File.ReadAllBytes(filePath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке фото: {ex.Message}");
                return null;
            }
        }

        // Получение статистики по типам номеров
        public Dictionary<string, int> GetTypeRoomStats()
        {
            try
            {
                var stats = _context.TypeRoom
                    .Include(tr => tr.Room)
                    .Where(tr => tr.deleteDate == null)
                    .Select(tr => new
                    {
                        TypeName = tr.Comfort.name,
                        RoomCount = tr.Room.Count(r => r.DeleteDate == null)
                    })
                    .ToList();

                return stats.ToDictionary(s => s.TypeName, s => s.RoomCount);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при получении статистики: {ex.Message}");
                return new Dictionary<string, int>();
            }
        }
    }
}