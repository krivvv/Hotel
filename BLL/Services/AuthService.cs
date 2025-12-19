// файл: AuthService.cs
using DAL;
using BLL.DTO;
using System;
using System.Linq;
using System.Data.Entity;
using System.Collections.Generic;

namespace BLL.Services
{
    public class AuthService : IDisposable
    {
        private readonly HotelContext _context;

        public AuthService()
        {
            _context = new HotelContext();
        }

        public void Dispose()
        {
            _context?.Dispose();
        }

        // Аутентификация пользователя
        public UserDTO Authenticate(string username, string password)
        {
            try
            {
                var user = _context.User
                    .Include("Role")
                    .Include("Discount")
                    .FirstOrDefault(u => u.login == username && u.password == password);

                if (user == null)
                    return null;

                // Обновляем статистику пользователя при входе
                UpdateUserStats(user.Id);

                string discountDisplay = GetDiscountDisplay(user);

                return new UserDTO
                {
                    Id = user.Id,
                    FIO = user.FIO,
                    Login = user.login,
                    PhoneNumber = user.number,
                    RoleName = user.Role?.name ?? "Клиент",
                    MoneySpent = (decimal?)user.moneySpent,
                    Discount = discountDisplay,
                    Password = user.password
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при аутентификации: {ex.Message}");
                return null;
            }
        }

        private void UpdateUserStats(int userId)
        {
            try
            {
                // Обновляем статусы бронирований
                using (var bookingService = new BookingService())
                {
                    bookingService.UpdateCompletedBookings();
                }

                // Обновляем скидку пользователя
                using (var userService = new UserService())
                {
                    userService.UpdateUserDiscount(userId);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при обновлении статистики: {ex.Message}");
            }
        }

        private string GetDiscountDisplay(User user)
        {
            if (user.Discount == null) return "0% - Без скидки";

            var discountDescriptions = new Dictionary<int, string>
            {
                { 0, "0% - Без скидки" },
                { 5, "5% - Серебряный" },
                { 10, "10% - Золотой" },
                { 15, "15% - Платиновый" }
            };

            return discountDescriptions.TryGetValue((int)user.Discount.size, out var description)
                ? description
                : $"{user.Discount.size}%";
        }

        // Получение роли пользователя по ID
        public string GetUserRole(int userId)
        {
            try
            {
                var user = _context.User
                    .Include("Role")
                    .FirstOrDefault(u => u.Id == userId);

                return user?.Role?.name ?? "Клиент";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при получении роли: {ex.Message}");
                return "Клиент";
            }
        }

        // Проверка существования пользователя
        public bool UserExists(string username)
        {
            try
            {
                return _context.User.Any(u => u.login == username);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при проверке пользователя: {ex.Message}");
                return false;
            }
        }
    }
}