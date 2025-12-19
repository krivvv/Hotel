using DAL;
using BLL.DTO;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Data.Entity;

namespace BLL.Services
{
    public class ServiceService : IDisposable
    {
        private readonly HotelContext _context;

        public ServiceService()
        {
            _context = new HotelContext();
        }
        public void Dispose()
        {
            _context?.Dispose();
        }

        public List<ServiceDTO> GetAvailableServices()
        {
            return _context.AddService
                .Where(s => s.deleteDate == null)
                .Select(s => new ServiceDTO
                {
                    Id = s.Id,
                    Name = s.name,
                    Cost = s.cost,
                    Count = 0,
                    DiscountedCost = s.cost // По умолчанию без скидки
                })
                .ToList();
        }
        public List<ServiceDTO> GetAllServices()
        {
            return _context.AddService
                .Select(s => new ServiceDTO
                {
                    Id = s.Id,
                    Name = s.name,
                    Cost = s.cost,
                   // Description = s.description ?? "",
                    Count = 0,
                    DiscountedCost = s.cost,
                    IsActive = s.deleteDate == null // Добавляем признак активности
                })
                .ToList();
        }
        // Получить полную информацию об услуге
        public ServiceDTO GetServiceWithDescription(int serviceId)
        {
            var service = _context.AddService.FirstOrDefault(s => s.Id == serviceId);
            if (service == null) return null;

            return new ServiceDTO
            {
                Id = service.Id,
                Name = service.name,
                Cost = service.cost,
               // Description = service.description ?? "",
                Count = 0,
                IsActive = service.deleteDate == null
            };
        }

        public ServiceDTO GetServiceById(int serviceId)
        {
            var service = _context.AddService.FirstOrDefault(s => s.Id == serviceId);
            if (service == null) return null;

            return new ServiceDTO
            {
                Id = service.Id,
                Name = service.name,
                Cost = service.cost,
                Count = 0
            };
        }

        public List<ServiceDTO> GetBookingServices(int bookingId)
        {
            try
            {
                var services = _context.StringService
                    .Where(ss => ss.IdBooking == bookingId)
                    .Include("AddService")
                    .ToList();

                return services.Select(ss => new ServiceDTO
                {
                    Id = ss.IdAddService,
                    Name = ss.AddService.name,
                    Cost = ss.AddService.cost,
                    Count = ss.count
                    // TotalCost вычисляется автоматически в getter'е ServiceDTO
                }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке услуг бронирования: {ex.Message}");
                return new List<ServiceDTO>();
            }
        }
        public bool UpdateBookingServices(int bookingId, Dictionary<int, int> services)
        {
            try
            {
                var existingServices = _context.StringService
                    .Where(ss => ss.IdBooking == bookingId)
                    .ToList();

                // Удаляем услуги, которых нет в новом списке
                foreach (var existing in existingServices)
                {
                    if (!services.ContainsKey(existing.IdAddService))
                    {
                        _context.StringService.Remove(existing);
                    }
                }

                // Получаем информацию о стоимости услуг
                var serviceIds = services.Keys.ToList();
                var addServices = _context.AddService
                    .Where(s => serviceIds.Contains(s.Id))
                    .ToDictionary(s => s.Id, s => s.cost);

                // Обновляем или добавляем услуги
                foreach (var service in services)
                {
                    var existing = existingServices.FirstOrDefault(es => es.IdAddService == service.Key);

                    if (addServices.TryGetValue(service.Key, out int serviceCost))
                    {
                        var totalCost = serviceCost * service.Value;

                        if (existing != null)
                        {
                            existing.count = service.Value;
                            existing.cost = (int)totalCost; // Обновляем стоимость
                        }
                        else
                        {
                            _context.StringService.Add(new StringService
                            {
                                IdBooking = bookingId,
                                IdAddService = service.Key,
                                count = service.Value,
                                cost = (int)totalCost // Устанавливаем стоимость
                            });
                        }
                    }
                }

                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при обновлении услуг: {ex.Message}");
                return false;
            }
        }
        //public bool UpdateBookingServices(int bookingId, Dictionary<int, int> services)
        //{
        //    try
        //    {
        //        var existingServices = _context.StringService
        //            .Where(ss => ss.IdBooking == bookingId)
        //            .ToList();

        //        // Удаляем услуги, которых нет в новом списке
        //        foreach (var existing in existingServices)
        //        {
        //            if (!services.ContainsKey(existing.IdAddService))
        //            {
        //                _context.StringService.Remove(existing);
        //            }
        //        }

        //        // Обновляем или добавляем услуги
        //        foreach (var service in services)
        //        {
        //            var existing = existingServices.FirstOrDefault(es => es.IdAddService == service.Key);

        //            if (existing != null)
        //            {
        //                existing.count = service.Value;
        //            }
        //            else
        //            {
        //                _context.StringService.Add(new StringService
        //                {
        //                    IdBooking = bookingId,
        //                    IdAddService = service.Key,
        //                    count = service.Value
        //                });
        //            }
        //        }

        //        _context.SaveChanges();
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Ошибка при обновлении услуг: {ex.Message}");
        //        return false;
        //    }
        //}
        //// Получить услугу с описанием
        //public ServiceDTO GetServiceWithDescription(int serviceId)
        //{
        //    var service = _context.AddService.FirstOrDefault(s => s.Id == serviceId);
        //    if (service == null) return null;

        //    return new ServiceDTO
        //    {
        //        Id = service.Id,
        //        Name = service.name,
        //        Cost = service.cost,
        //        //Description = service.description ?? ""
        //    };
        //}

        // Добавить услугу
        public bool AddService(ServiceDTO serviceDto)
        {
            try
            {
                // Проверяем, нет ли уже услуги с таким названием
                if (_context.AddService.Any(s => s.name == serviceDto.Name && s.deleteDate == null))
                    return false;

                var newService = new DAL.AddService
                {
                    name = serviceDto.Name,
                    cost = serviceDto.Cost,
                   // description = serviceDto.Description ?? "",
                    CreateDate = DateTime.Now
                };

                _context.AddService.Add(newService);
                _context.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при добавлении услуги: {ex.Message}");
                return false;
            }
        }

        // Обновить услугу
        public bool UpdateService(ServiceDTO serviceDto)
        {
            try
            {
                var service = _context.AddService.FirstOrDefault(s => s.Id == serviceDto.Id);
                if (service == null) return false;

                // Проверяем, не занято ли название другой услугой
                if (_context.AddService.Any(s => s.name == serviceDto.Name &&
                                                s.Id != serviceDto.Id &&
                                                s.deleteDate == null))
                    return false;

                service.name = serviceDto.Name;
                service.cost = serviceDto.Cost;
                //service.description = serviceDto.Description ?? "";

                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при обновлении услуги: {ex.Message}");
                return false;
            }
        }
        // Принудительное удаление (без проверок)
        public bool ForceDeleteService(int serviceId)
        {
            try
            {
                var service = _context.AddService.FirstOrDefault(s => s.Id == serviceId);
                if (service == null) return false;

                service.deleteDate = DateTime.Now;
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при принудительном удалении услуги: {ex.Message}");
                return false;
            }
        }
        // Удалить услугу (мягкое удаление)
        public bool DeleteService(int serviceId)
        {
            try
            {
                var service = _context.AddService.FirstOrDefault(s => s.Id == serviceId);
                if (service == null) return false;

                // Проверяем, используется ли услуга в активных бронированиях
                var isUsedInBookings = _context.StringService
                    .Include(ss => ss.Booking)
                    .Any(ss => ss.IdAddService == serviceId &&
                               ss.Booking.DepatureDate >= DateTime.Today &&
                               (ss.Booking.Status.name == "Подтверждено" ||
                                ss.Booking.Status.name == "Активно"));

                if (isUsedInBookings)
                {                    
                    return false;
                }

                service.deleteDate = DateTime.Now;
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при удалении услуги: {ex.Message}");
                return false;
            }
        }
        // Восстановить удаленную услугу
        public bool RestoreService(int serviceId)
        {
            try
            {
                var service = _context.AddService.FirstOrDefault(s => s.Id == serviceId);
                if (service == null) return false;

                service.deleteDate = null; // Убираем дату удаления
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при восстановлении услуги: {ex.Message}");
                return false;
            }
        }



    }
}