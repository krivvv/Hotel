using DAL;
using BLL.DTO;
using System;
using System.Linq;
using System.Collections.Generic;

namespace BLL.Services
{
    public class UserService : IDisposable
    {
        private readonly HotelContext _context;

        // Конструктор без параметров - создает контекст самостоятельно
        public UserService()
        {
            _context = new HotelContext();
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
        // Добавьте этот метод для получения первого клиента
        public UserDTO GetFirstClientUser()
        {
            try
            {
                var user = _context.User
                    .Include("Role")
                    .Include("Discount")
                    .FirstOrDefault(u => u.IdRole == 3); // 3 = клиент

                if (user == null) return null;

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
                Console.WriteLine($"Ошибка при загрузке первого клиента: {ex.Message}");
                return null;
            }
        }

        // Остальные ваши методы остаются без изменений...
        public UserDTO GetUserById(int userId)
        {
            try
            {
                UpdateUserDiscount(userId);

                var user = _context.User
                    .Include("Role")
                    .Include("Discount")
                    .FirstOrDefault(u => u.Id == userId);

                if (user == null) return null;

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
                Console.WriteLine($"Ошибка при загрузке пользователя: {ex.Message}");
                return null;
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

    //    public UserDTO GetUserById(int userId)
    //    {
    //        try
    //        {
    //            // Сначала обновляем скидку пользователя на основе актуальных данных
    //            UpdateUserDiscount(userId);

    //            var user = _context.User
    //                .Include("Role")
    //                .Include("Discount")
    //                .FirstOrDefault(u => u.Id == userId);

    //            if (user == null) return null;

    //            // Правильное отображение скидки
    //            string discountDisplay = GetDiscountDisplay(user);

    //            return new UserDTO
    //            {
    //                Id = user.Id,
    //                FIO = user.FIO,
    //                Login = user.login,
    //                PhoneNumber = user.number,
    //                RoleName = user.Role?.name ?? "Клиент",
    //                MoneySpent = (decimal?)user.moneySpent,
    //                Discount = discountDisplay,
    //                Password = user.password
    //            };
    //        }
    //        catch (Exception ex)
    //        {
    //            Console.WriteLine($"Ошибка при загрузке пользователя: {ex.Message}");
    //            return null;
    //        }
    //    }

    //    private string GetDiscountDisplay(User user)
    //    {
    //        if (user.Discount == null) return "0% - Без скидки";

    //        var discountDescriptions = new Dictionary<int, string>
    //{
    //    { 0, "0% - Без скидки" },
    //    { 5, "5% - Серебряный" },
    //    { 10, "10% - Золотой" },
    //    { 15, "15% - Платиновый" }
    //};

    //        return discountDescriptions.TryGetValue((int)user.Discount.size, out var description)
    //            ? description
    //            : $"{user.Discount.size}%";
    //    }

        public void UpdateUserDiscount(int userId)
        {
            try
            {
                var user = _context.User
                    .Include("Discount")
                    .FirstOrDefault(u => u.Id == userId);

                if (user == null) return;

                // Рассчитываем общую сумму завершенных бронирований
                var totalSpent = _context.Booking
                    .Include("Status")
                    .Where(b => b.IdUser == userId && b.Status.name == "Завершено")
                    .Sum(b => (double?)b.FinalCost) ?? 0;

                // Обновляем moneySpent в профиле пользователя
                user.moneySpent = totalSpent;

                // Определяем уровень скидки на основе суммы
                int newDiscountId = DetermineDiscountLevel(totalSpent);

                // Обновляем скидку только если она изменилась
                if (user.IdDiscount != newDiscountId)
                {
                    user.IdDiscount = newDiscountId;
                    _context.SaveChanges();

                    Console.WriteLine($"Обновлена скидка пользователя {user.FIO}: {newDiscountId} (потрачено: {totalSpent})");
                }
                else
                {
                    _context.SaveChanges(); // Сохраняем обновленный moneySpent
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при обновлении скидки: {ex.Message}");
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

        // Метод для принудительного обновления скидки после бронирования
        public void RefreshUserDiscount(int userId)
        {
            try
            {
                UpdateUserDiscount(userId);

                // Дополнительно сохраняем изменения
                _context.SaveChanges();
                Console.WriteLine($"Скидка пользователя {userId} обновлена принудительно");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при принудительном обновлении скидки: {ex.Message}");
            }
        }

        public (int total, int active, int completed) GetUserBookingStats(int userId)
        {
            try
            {
                var bookings = _context.Booking
                    .Include("Status")
                    .Where(b => b.IdUser == userId)
                    .ToList();

                var total = bookings.Count;
                var active = bookings.Count(b => b.Status.name == "Подтверждено" || b.Status.name == "Активно");
                var completed = bookings.Count(b => b.Status.name == "Завершено");

                return (total, active, completed);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке статистики: {ex.Message}");
                return (0, 0, 0);
            }
        }

        public decimal GetTotalSpent(int userId)
        {
            try
            {
                // Всегда используем актуальные данные из бронирований
                var total = _context.Booking
                    .Include("Status")
                    .Where(b => b.IdUser == userId && b.Status.name == "Завершено")
                    .Sum(b => (double?)b.FinalCost) ?? 0;

                return (decimal)total;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при расчете потраченной суммы: {ex.Message}");
                return 0;
            }
        }

        //public decimal GetCurrentDiscountPercentage(int userId)
        //{
        //    try
        //    {
        //        var user = _context.User
        //            .Include("Discount")
        //            .FirstOrDefault(u => u.Id == userId);

        //        return (decimal)(user?.Discount?.size ?? 0);
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Ошибка при получении скидки: {ex.Message}");
        //        return 0;
        //    }
        //}
        public decimal GetCurrentDiscountPercentage(int userId)
        {
            try
            {
                var user = _context.User
                    .Include("Discount") // Используем строковый синтаксис
                    .FirstOrDefault(u => u.Id == userId);

                return (decimal)(user?.Discount?.size ?? 0);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при получении скидки: {ex.Message}");
                return 0;
            }
        }





    }
}