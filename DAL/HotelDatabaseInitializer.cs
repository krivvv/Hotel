using System;
using System.Data.Entity;
using System.Linq;

namespace DAL
{
    public class HotelDatabaseInitializer : CreateDatabaseIfNotExists<HotelContext>
    {
        protected override void Seed(HotelContext context)
        {
            // Заполнение таблицы Capacity (Вместимость)
            if (!context.Capacity.Any())
            {
                context.Capacity.AddRange(new[]
                {
                    new Capacity { name = "Одноместный" },
                    new Capacity { name = "Двухместный" },
                    new Capacity { name = "Трехместный" },
                    new Capacity { name = "Четырехместный" },
                    new Capacity { name = "Семейный" }
                });
            }

            // Заполнение таблицы Comfort (Комфорт)
            if (!context.Comfort.Any())
            {
                context.Comfort.AddRange(new[]
                {
                    new Comfort { name = "Эконом" },
                    new Comfort { name = "Стандарт" },
                    new Comfort { name = "Комфорт" },
                    new Comfort { name = "Люкс" },
                    new Comfort { name = "Премиум" }
                });
            }

            // Заполнение таблицы Discount (Скидка)
            if (!context.Discount.Any())
            {
                context.Discount.AddRange(new[]
                {
                    new Discount { name = "Без скидки", size = 0 },
                    new Discount { name = "Серебряный", size = 5 },
                    new Discount { name = "Золотой", size = 10 },
                    new Discount { name = "Платиновый", size = 15 }
                });
            }

            // Заполнение таблицы Role (Роль)
            // Используем SQL для явного указания Id, так как в скриншоте Role имеет Id=1 и Id=3
            if (!context.Role.Any())
            {
                // Вставляем с явным указанием Id через SQL
                context.Database.ExecuteSqlCommand(@"
                    SET IDENTITY_INSERT [dbo].[Role] ON;
                    INSERT INTO [dbo].[Role] ([Id], [name]) VALUES (1, 'Администратор');
                    INSERT INTO [dbo].[Role] ([Id], [name]) VALUES (3, 'Клиент');
                    SET IDENTITY_INSERT [dbo].[Role] OFF;
                ");
            }

            // Заполнение таблицы Status (Статус)
            if (!context.Status.Any())
            {
                context.Status.AddRange(new[]
                {
                    new Status { name = "Подтверждено" },
                    new Status { name = "Активно" },
                    new Status { name = "Завершено" },
                    new Status { name = "Отменено" }
                });
            }

            // Заполнение таблицы AddService (Дополнительные услуги)
            if (!context.AddService.Any())
            {
                var baseDate = new DateTime(2025, 11, 26);
                context.AddService.AddRange(new[]
                {
                    new AddService { cost = 500, name = "Завтрак шведский стол", CreateDate = baseDate },
                    new AddService { cost = 300, name = "Ужин в номер", CreateDate = baseDate },
                    new AddService { cost = 200, name = "Прачечная", CreateDate = baseDate },
                    new AddService { cost = 150, name = "Уборка номера", CreateDate = baseDate },
                    new AddService { cost = 1000, name = "СПА-процедура", CreateDate = baseDate },
                    new AddService { cost = 2500, name = "Трансфер из аэропорта", CreateDate = baseDate },
                    new AddService { cost = 2900, name = "Вызов няни", CreateDate = new DateTime(2025, 12, 1) },
                    new AddService { cost = 3000, name = "Батут детский", CreateDate = new DateTime(2025, 12, 16) }
                });
            }

            context.SaveChanges();

            // Заполнение таблицы TypeRoom (Тип номера) - после Capacity и Comfort
            if (!context.TypeRoom.Any())
            {
                var baseDate = new DateTime(2025, 11, 26);
                context.TypeRoom.AddRange(new[]
                {
                    new TypeRoom { IdComfort = 1, IdSize = 1, cost = 1500, description = "Уютный экономный номер для одного гостя", CreateDate = baseDate },
                    new TypeRoom { IdComfort = 2, IdSize = 2, cost = 2500, description = "Стандартный номер для двух гостей", CreateDate = baseDate },
                    new TypeRoom { IdComfort = 2, IdSize = 1, cost = 2000, description = "Стандартный одноместный номер", CreateDate = baseDate },
                    new TypeRoom { IdComfort = 3, IdSize = 2, cost = 3500, description = "Комфортабельный номер для двух гостей", CreateDate = baseDate },
                    new TypeRoom { IdComfort = 4, IdSize = 3, cost = 5000, description = "Просторный люксовый номер для трех гостей", CreateDate = baseDate },
                    new TypeRoom { IdComfort = 5, IdSize = 4, cost = 7500, description = "Роскошный премиум номер для четырех гостей", CreateDate = baseDate },
                    new TypeRoom { IdComfort = 4, IdSize = 2, cost = 560000, description = "Роскошный люксовый номер", CreateDate = new DateTime(2025, 12, 12) },
                    new TypeRoom { IdComfort = 1, IdSize = 4, cost = 3000, description = "Шикарный экономный семейный номер", CreateDate = new DateTime(2025, 12, 16) }
                });
            }

            context.SaveChanges();

            // Заполнение таблицы Room (Номер) - после TypeRoom
            if (!context.Room.Any())
            {
                var baseDate = new DateTime(2025, 11, 26);
                context.Room.AddRange(new[]
                {
                    new Room { number = 101, floor = 1, IdTypeRoom = 1, CreateDate = baseDate },
                    new Room { number = 102, floor = 1, IdTypeRoom = 2, CreateDate = baseDate },
                    new Room { number = 103, floor = 1, IdTypeRoom = 3, CreateDate = baseDate },
                    new Room { number = 201, floor = 2, IdTypeRoom = 2, CreateDate = baseDate },
                    new Room { number = 202, floor = 2, IdTypeRoom = 4, CreateDate = baseDate },
                    new Room { number = 203, floor = 2, IdTypeRoom = 5, CreateDate = baseDate },
                    new Room { number = 301, floor = 3, IdTypeRoom = 6, CreateDate = baseDate, DeleteDate = new DateTime(2025, 12, 15) },
                    new Room { number = 302, floor = 3, IdTypeRoom = 7, CreateDate = new DateTime(2025, 12, 15) },
                    new Room { number = 401, floor = 4, IdTypeRoom = 8, CreateDate = new DateTime(2025, 12, 15) },
                    new Room { number = 402, floor = 4, IdTypeRoom = 1, CreateDate = new DateTime(2025, 12, 16) },
                    new Room { number = 405, floor = 4, IdTypeRoom = 2, CreateDate = new DateTime(2025, 12, 15), DeleteDate = new DateTime(2025, 12, 16) },
                    new Room { number = 406, floor = 4, IdTypeRoom = 3, CreateDate = new DateTime(2025, 12, 16) },
                    new Room { number = 444, floor = 4, IdTypeRoom = 4, CreateDate = new DateTime(2025, 12, 16) }
                });
            }

            context.SaveChanges();

            // Заполнение таблицы User (Пользователь) - после Role и Discount
            if (!context.User.Any())
            {
                context.User.AddRange(new[]
                {
                    new User { FIO = "Иванов Петр Сергеевич", number = "+7 (911) 123-45-67", login = "p.ivanov", password = "password123", moneySpent = 345175, IdDiscount = 4, IdRole = 3 },
                    new User { FIO = "Смирнова Анна Владимировна", number = "+7 (912) 234-56-78", login = "a.smirnova", password = "password123", moneySpent = 12500, IdDiscount = 1, IdRole = 3 },
                    new User { FIO = "Козлов Дмитрий Иванович", number = "+7 (913) 345-67-89", login = "d.kozlov", password = "password123", moneySpent = 48650, IdDiscount = 1, IdRole = 3 },
                    new User { FIO = "Петрова Мария Александровна", number = "+7 (914) 456-78-90", login = "m.petrova", password = "password123", moneySpent = 0, IdDiscount = 1, IdRole = 3 },
                    new User { FIO = "Сидоров Алексей Николаевич", number = "+7 (915) 567-89-01", login = "a.sidorov", password = "password123", moneySpent = 0, IdDiscount = 1, IdRole = 3 },
                    new User { FIO = "Васильева Елена Сергеевна", number = "+7 (916) 678-90-12", login = "e.vasilev", password = "password", moneySpent = 0, IdDiscount = 1, IdRole = 3 },
                    new User { FIO = "Николаев Андрей Петрович", number = "+7 (917) 789-01-23", login = "a.nikolaev", password = "password123", moneySpent = 0, IdDiscount = 1, IdRole = 3 },
                    new User { FIO = "Орлова Ольга Викторовна", number = "+7 (918) 890-12-34", login = "o.orlova", password = "password123", moneySpent = 0, IdDiscount = 1, IdRole = 3 },
                    new User { FIO = "Федоров Михаил Дмитриевич", number = "+7 (919) 901-23-45", login = "m.fedorov", password = "password123", moneySpent = 0, IdDiscount = 1, IdRole = 3 },
                    new User { FIO = "Захарова Ирина Алексеевна", number = "+7 (920) 012-34-56", login = "i.zakharova", password = "password123", moneySpent = 0, IdDiscount = 1, IdRole = 3 },
                    new User { FIO = "Администратор", number = "+7 (000) 000-00-00", login = "admin", password = "admin", moneySpent = 0, IdDiscount = 1, IdRole = 1 },
                    new User { FIO = "Кривова Анастасия Сергеевна", number = "+79158230123", login = "krivova", password = "krivova123", moneySpent = 7800, IdDiscount = 1, IdRole = 3 },
                    new User { FIO = "Егоров Александр Викторович", number = "89154376509", login = "egorov", password = "egorov123", moneySpent = 0, IdDiscount = 1, IdRole = 3 },
                    new User { FIO = "Зубова Ирина Петровна", number = "89108450765", login = "zubova", password = "123456", moneySpent = 0, IdDiscount = 1, IdRole = 3 },
                    new User { FIO = "Жильцов Иван Сергеевич", number = null, login = "123456", password = "123456", moneySpent = 0, IdDiscount = 1, IdRole = 3 }
                });
            }

            context.SaveChanges();

            // Заполнение таблицы Booking (Бронирование) - после User, Room, Status
            if (!context.Booking.Any())
            {
                var bookings = new[]
                {
                    new Booking { ArrivalDate = new DateTime(2024, 12, 26), DepatureDate = new DateTime(2024, 12, 30), FinalCost = 10000, IdStatus = 3, IdRoom = 4, IdUser = 1 },
                    new Booking { ArrivalDate = new DateTime(2025, 11, 27), DepatureDate = new DateTime(2025, 11, 30), FinalCost = 5400, IdStatus = 4, IdRoom = 2, IdUser = 1 },
                    new Booking { ArrivalDate = new DateTime(2025, 12, 5), DepatureDate = new DateTime(2025, 12, 31), FinalCost = 168725, IdStatus = 2, IdRoom = 8, IdUser = 1 },
                    new Booking { ArrivalDate = new DateTime(2025, 12, 15), DepatureDate = new DateTime(2025, 12, 16), FinalCost = 6587.5, IdStatus = 3, IdRoom = 5, IdUser = 1 },
                    new Booking { ArrivalDate = new DateTime(2026, 3, 7), DepatureDate = new DateTime(2026, 3, 8), FinalCost = 6545, IdStatus = 1, IdRoom = 1, IdUser = 1 },
                    new Booking { ArrivalDate = new DateTime(2025, 12, 21), DepatureDate = new DateTime(2025, 12, 28), FinalCost = 16150, IdStatus = 1, IdRoom = 3, IdUser = 1 },
                    // Добавляем дополнительные бронирования для StringService
                    new Booking { ArrivalDate = new DateTime(2025, 12, 10), DepatureDate = new DateTime(2025, 12, 12), FinalCost = 5000, IdStatus = 2, IdRoom = 6, IdUser = 2 },
                    new Booking { ArrivalDate = new DateTime(2025, 12, 20), DepatureDate = new DateTime(2025, 12, 22), FinalCost = 6000, IdStatus = 1, IdRoom = 7, IdUser = 3 }
                };
                
                context.Booking.AddRange(bookings);
                context.SaveChanges();

                // Заполнение таблицы StringService (Строка услуги) - после Booking и AddService
                if (!context.StringService.Any())
                {
                    // Получаем Id созданных бронирований из контекста (после SaveChanges)
                    var savedBookings = context.Booking.OrderByDescending(b => b.Id).Take(3).ToList();
                    
                    if (savedBookings.Count >= 1)
                    {
                        var booking1 = savedBookings[0];
                        var booking2 = savedBookings.Count > 1 ? savedBookings[1] : booking1;
                        var booking3 = savedBookings.Count > 2 ? savedBookings[2] : booking1;

                        context.StringService.AddRange(new[]
                        {
                            new StringService { count = 1, cost = 500, IdAddService = 1, IdBooking = booking1.Id },
                            new StringService { count = 1, cost = 300, IdAddService = 2, IdBooking = booking1.Id },
                            new StringService { count = 1, cost = 2500, IdAddService = 6, IdBooking = booking1.Id },
                            new StringService { count = 2, cost = 0, IdAddService = 2, IdBooking = booking2.Id },
                            new StringService { count = 2, cost = 300, IdAddService = 4, IdBooking = booking2.Id },
                            new StringService { count = 1, cost = 2500, IdAddService = 6, IdBooking = booking2.Id },
                            new StringService { count = 1, cost = 500, IdAddService = 1, IdBooking = booking3.Id },
                            new StringService { count = 1, cost = 200, IdAddService = 3, IdBooking = booking3.Id }
                        });
                    }
                }
            }
            else
            {
                // Если Booking уже есть, добавляем StringService для существующих бронирований
                if (!context.StringService.Any())
                {
                    var existingBookings = context.Booking.Take(3).ToList();
                    if (existingBookings.Any())
                    {
                        var booking1 = existingBookings[0];
                        var booking2 = existingBookings.Count > 1 ? existingBookings[1] : booking1;
                        var booking3 = existingBookings.Count > 2 ? existingBookings[2] : booking1;

                        context.StringService.AddRange(new[]
                        {
                            new StringService { count = 1, cost = 500, IdAddService = 1, IdBooking = booking1.Id },
                            new StringService { count = 1, cost = 300, IdAddService = 2, IdBooking = booking1.Id },
                            new StringService { count = 1, cost = 2500, IdAddService = 6, IdBooking = booking1.Id },
                            new StringService { count = 2, cost = 0, IdAddService = 2, IdBooking = booking2.Id },
                            new StringService { count = 2, cost = 300, IdAddService = 4, IdBooking = booking2.Id },
                            new StringService { count = 1, cost = 500, IdAddService = 1, IdBooking = booking3.Id }
                        });
                    }
                }
            }

            context.SaveChanges();
        }
    }
}

