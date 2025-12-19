using DAL;
using BLL.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;

namespace BLL.Services
{
    public class ClientService : IDisposable
    {
        private readonly HotelContext _context;

        public ClientService()
        {
            _context = new HotelContext();
        }

        public void Dispose()
        {
            _context?.Dispose();
        }

        public List<UserDTO> GetAllClients()
        {
            try
            {
                // Сначала обновим потраченные суммы для всех клиентов
                UpdateAllClientsMoneySpent();

                var clients = _context.User
                    .Include(u => u.Role)
                    .Include(u => u.Discount)
                    .Where(u => u.Role.name == "Клиент" || u.Role.name == "Client")
                    .ToList()
                    .Select(u => new UserDTO
                    {
                        Id = u.Id,
                        FIO = u.FIO,
                        Login = u.login,
                        PhoneNumber = u.number,
                        RoleName = u.Role?.name ?? "Клиент",
                        MoneySpent = u.moneySpent.HasValue ? (decimal)u.moneySpent.Value : 0,
                        Discount = GetDiscountDisplay(u.Discount),
                        Password = u.password
                    })
                    .ToList();

                return clients;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке клиентов: {ex.Message}");
                return new List<UserDTO>();
            }
        }

        private void UpdateAllClientsMoneySpent()
        {
            try
            {
                var clientUsers = _context.User
                    .Where(u => u.Role.name == "Клиент" || u.Role.name == "Client")
                    .ToList();

                foreach (var user in clientUsers)
                {
                    // Пересчитываем сумму завершенных бронирований для каждого пользователя
                    var totalSpent = _context.Booking
                        .Include(b => b.Status)
                        .Where(b => b.IdUser == user.Id && b.Status.name == "Завершено")
                        .Sum(b => (double?)b.FinalCost) ?? 0;

                    // Обновляем moneySpent в профиле пользователя
                    user.moneySpent = totalSpent;
                }

                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при обновлении потраченных сумм: {ex.Message}");
            }
        }

        // Метод для поиска по ФИО
        public List<UserDTO> SearchClientsByFio(string fio)
        {
            try
            {
                var clients = GetAllClients();
                return clients.Where(c =>
                    c.FIO.IndexOf(fio, StringComparison.OrdinalIgnoreCase) >= 0
                ).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при поиске клиентов по ФИО: {ex.Message}");
                return new List<UserDTO>();
            }
        }

        public (int totalClients, decimal totalRevenue, int activeBookings) GetClientsStats()
        {
            try
            {
                var totalClients = _context.User
                    .Count(u => u.Role.name == "Клиент" || u.Role.name == "Client");

                // Суммируем все завершенные бронирования
                var completedBookings = _context.Booking
                    .Include(b => b.Status)
                    .Where(b => b.Status.name == "Завершено")
                    .ToList();

                var totalRevenue = completedBookings.Sum(b => (decimal?)b.FinalCost) ?? 0;

                var activeBookings = _context.Booking
                    .Include(b => b.Status)
                    .Count(b => b.Status.name == "Подтверждено" || b.Status.name == "Активно");

                return (totalClients, totalRevenue, activeBookings);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке статистики: {ex.Message}");
                return (0, 0, 0);
            }
        }

        // Метод для получения актуальной суммы потраченных денег для конкретного пользователя
        public decimal GetUserMoneySpent(int userId)
        {
            try
            {
                var totalSpent = _context.Booking
                    .Include(b => b.Status)
                    .Where(b => b.IdUser == userId && b.Status.name == "Завершено")
                    .Sum(b => (double?)b.FinalCost) ?? 0;

                return (decimal)totalSpent;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при получении потраченной суммы для пользователя {userId}: {ex.Message}");
                return 0;
            }
        }

        //public bool AddClient(UserDTO clientDto)
        //{
        //    try
        //    {
        //        // Проверяем, нет ли пользователя с таким логином
        //        if (_context.User.Any(u => u.login == clientDto.Login))
        //            return false;

        //        var clientRole = _context.Role.FirstOrDefault(r => r.name == "Клиент" || r.name == "Client");
        //        if (clientRole == null) return false;

        //        var newUser = new User
        //        {
        //            FIO = clientDto.FIO,
        //            login = clientDto.Login,
        //            password = clientDto.Password,
        //            number = clientDto.PhoneNumber,
        //            IdRole = clientRole.Id,
        //            IdDiscount = 1, // Базовая скидка
        //            moneySpent = 0
        //        };

        //        _context.User.Add(newUser);
        //        _context.SaveChanges();

        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Ошибка при добавлении клиента: {ex.Message}");
        //        return false;
        //    }
        //}
        public bool AddClient(UserDTO clientDto)
        {
            try
            {
                // Проверяем, нет ли пользователя с таким логином
                if (_context.User.Any(u => u.login == clientDto.Login))
                    return false;

                var clientRole = _context.Role.FirstOrDefault(r => r.name == "Клиент" || r.name == "Client");
                if (clientRole == null) return false;

                var newUser = new User
                {
                    FIO = clientDto.FIO,
                    login = clientDto.Login,
                    password = clientDto.Password,
                    number = clientDto.PhoneNumber,
                    IdRole = clientRole.Id,
                    IdDiscount = 1, // Базовая скидка
                    moneySpent = 0
                };

                _context.User.Add(newUser);
                _context.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при добавлении клиента: {ex.Message}");
                return false;
            }
        }

        public bool UpdateClient(UserDTO clientDto)
        {
            try
            {
                var user = _context.User.FirstOrDefault(u => u.Id == clientDto.Id);
                if (user == null) return false;

                // Проверяем, не занят ли логин другим пользователем
                if (_context.User.Any(u => u.login == clientDto.Login && u.Id != clientDto.Id))
                    return false;

                user.FIO = clientDto.FIO;
                user.login = clientDto.Login;
                user.number = clientDto.PhoneNumber;

                // Обновляем пароль только если он указан
                if (!string.IsNullOrEmpty(clientDto.Password))
                {
                    user.password = clientDto.Password;
                }

                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при обновлении клиента: {ex.Message}");
                return false;
            }
        }

        // Старый метод поиска (можно оставить для совместимости или удалить)
        public List<UserDTO> SearchClients(string searchText)
        {
            try
            {
                var clients = GetAllClients();
                return clients.Where(c =>
                    c.FIO.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    c.Login.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (c.PhoneNumber != null && c.PhoneNumber.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                ).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при поиске клиентов: {ex.Message}");
                return new List<UserDTO>();
            }
        }

        private string GetDiscountDisplay(Discount discount)
        {
            if (discount == null) return "0% - Без скидки";

            var discountDescriptions = new Dictionary<int, string>
            {
                { 0, "0% - Без скидки" },
                { 5, "5% - Серебряный" },
                { 10, "10% - Золотой" },
                { 15, "15% - Платиновый" }
            };

            return discountDescriptions.TryGetValue((int)discount.size, out var description)
                ? description
                : $"{discount.size}%";
        }
        public string GetClientPassword(int clientId)
        {
            // Реализуйте получение пароля из базы данных
            // Например:
            using (var context = new HotelContext())
            {
                var client = context.User.FirstOrDefault(u => u.Id == clientId);
                return client?.password;
            }
        }



        // В ClientService.cs добавьте метод:
        public UserDTO GetClientByLogin(string login)
        {
            try
            {
                var client = _context.User
                    .Include(u => u.Role)
                    .Include(u => u.Discount)
                    .FirstOrDefault(u => u.login == login &&
                                        (u.Role.name == "Клиент" || u.Role.name == "Client"));

                if (client == null) return null;

                return new UserDTO
                {
                    Id = client.Id,
                    FIO = client.FIO,
                    Login = client.login,
                    PhoneNumber = client.number,
                    RoleName = client.Role?.name ?? "Клиент",
                    MoneySpent = client.moneySpent.HasValue ? (decimal)client.moneySpent.Value : 0,
                    Discount = GetDiscountDisplay(client.Discount),
                    Password = client.password
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при поиске клиента по логину: {ex.Message}");
                return null;
            }
        }
        // В ClientService.cs добавьте метод для поиска клиента по ФИО
        public UserDTO GetClientByFIO(string fio)
        {
            try
            {
                var client = _context.User
                    .Include(u => u.Role)
                    .Include(u => u.Discount)
                    .FirstOrDefault(u => u.FIO.Equals(fio, StringComparison.OrdinalIgnoreCase) &&
                                        (u.Role.name == "Клиент" || u.Role.name == "Client"));

                if (client == null) return null;

                return new UserDTO
                {
                    Id = client.Id,
                    FIO = client.FIO,
                    Login = client.login,
                    PhoneNumber = client.number,
                    RoleName = client.Role?.name ?? "Клиент",
                    MoneySpent = client.moneySpent.HasValue ? (decimal)client.moneySpent.Value : 0,
                    Discount = GetDiscountDisplay(client.Discount),
                    Password = client.password
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при поиске клиента по ФИО: {ex.Message}");
                return null;
            }
        }

    }
}