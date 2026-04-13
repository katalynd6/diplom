using FlowersStore.Domain.Entities;
using FlowersStore.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BCrypt.Net;
using FlowersStore.Infrastructure.Helpers;


namespace FlowersStore.Infrastructure.Data
{
    public class DbInitializer : CreateDatabaseIfNotExists<AppDbContext>
    {
        protected override void Seed(AppDbContext context)
        {
            if (!context.Users.Any())
            {
                var users = new[]
                {
                    new User
                    {
                        Username = "admin",
                        PasswordHash = PasswordHelper.HashPassword("admin123"),
                        Email = "admin@flowers.ru",
                        FullName = "Администратор системы",
                        Phone = "+7 (999) 111-22-33",
                        Role = UserRole.Администратор,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new User
                    {
                        Username = "worker",
                        PasswordHash = PasswordHelper.HashPassword("worker123"),
                        Email = "worker@flowers.ru",
                        FullName = "Иванов Иван (кладовщик)",
                        Phone = "+7 (123) 456-78-90",
                        Role = UserRole.Кладовщик,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new User
                    {
                        Username = "manager",
                        PasswordHash = PasswordHelper.HashPassword("manager123"),
                        Email = "manager@flowers.ru",
                        FullName = "Петров Петр (менеджер)",
                        Phone = "+7 (987) 654-32-10",
                        Role = UserRole.Менеджер,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    }
                };

                context.Users.AddRange(users);
                context.SaveChanges();
            }

            if (!context.Suppliers.Any())
            {
                var suppliers = new[]
                {
                    new Supplier
                    {
                        Name = "Голландские цветы",
                        ContactPerson = "Анна Смирнова",
                        Phone = "+7 (495) 123-45-67",
                        Email = "info@gollandflowers.ru",
                        Address = "Москва, ул. Цветочная, 10",
                        Inn = "7712345678",
                        PaymentDelayDays = 30,
                        Rating = 5,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new Supplier
                    {
                        Name = "Местный питомник",
                        ContactPerson = "Сергей Васильев",
                        Phone = "+7 (342) 234-56-78",
                        Email = "sales@localgarden.ru",
                        Address = "Пермь, ул. Садовая, 5",
                        Inn = "5912345678",
                        PaymentDelayDays = 14,
                        Rating = 4,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new Supplier
                    {
                        Name = "Керамика-стиль",
                        ContactPerson = "Елена Козлова",
                        Phone = "+7 (495) 345-67-89",
                        Email = "order@keramika.ru",
                        Address = "Московская обл., г. Химки",
                        Inn = "5012345678",
                        PaymentDelayDays = 21,
                        Rating = 4,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new Supplier
                    {
                        Name = "Агрохим",
                        ContactPerson = "Дмитрий Николаев",
                        Phone = "+7 (342) 456-78-90",
                        Email = "info@agrohim.ru",
                        Address = "Пермь, ул. Химиков, 15",
                        Inn = "5912345679",
                        PaymentDelayDays = 7,
                        Rating = 3,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    }
                };

                context.Suppliers.AddRange(suppliers);
                context.SaveChanges();
            }

            if (!context.Products.Any())
            {
                var supplier1 = context.Suppliers.FirstOrDefault(s => s.Name == "Голландские цветы");
                var supplier2 = context.Suppliers.FirstOrDefault(s => s.Name == "Местный питомник");
                var supplier3 = context.Suppliers.FirstOrDefault(s => s.Name == "Керамика-стиль");
                var supplier4 = context.Suppliers.FirstOrDefault(s => s.Name == "Агрохим");

                var products = new[]
                {
                    new Product
                    {
                        Name = "Розы красные",
                        Article = "FL001",
                        Category = "Цветы",
                        Price = 150m,
                        PurchasePrice = 100m,
                        Margin = 50,
                        Quantity = 100,
                        MinQuantity = 20,
                        SupplierId = supplier1.Id,
                        Location = "Стеллаж А1",
                        CreatedAt = DateTime.Now
                    },
                    new Product
                    {
                        Name = "Тюльпаны желтые",
                        Article = "FL002",
                        Category = "Цветы",
                        Price = 80m,
                        PurchasePrice = 50m,
                        Margin = 60,
                        Quantity = 200,
                        MinQuantity = 30,
                        SupplierId = supplier2.Id,
                        Location = "Стеллаж А2",
                        CreatedAt = DateTime.Now
                    },
                    new Product
                    {
                        Name = "Горшок керамический",
                        Article = "PT001",
                        Category = "Горшки",
                        Price = 250m,
                        PurchasePrice = 150m,
                        Margin = 66.67m,
                        Quantity = 50,
                        MinQuantity = 10,
                        SupplierId = supplier3.Id,
                        Location = "Стеллаж Б1",
                        CreatedAt = DateTime.Now
                    },
                    new Product
                    {
                        Name = "Удобрение универсальное",
                        Article = "FR001",
                        Category = "Удобрения",
                        Price = 120m,
                        PurchasePrice = 80m,
                        Margin = 50,
                        Quantity = 30,
                        MinQuantity = 5,
                        SupplierId = supplier4.Id,
                        Location = "Стеллаж В1",
                        ExpiryDate = DateTime.Now.AddYears(1),
                        CreatedAt = DateTime.Now
                    },
                    new Product
                    {
                        Name = "Розы белые",
                        Article = "FL003",
                        Category = "Цветы",
                        Price = 160m,
                        PurchasePrice = 110m,
                        Margin = 45.45m,
                        Quantity = 80,
                        MinQuantity = 15,
                        SupplierId = supplier1.Id,
                        Location = "Стеллаж А1",
                        CreatedAt = DateTime.Now
                    },
                    new Product
                    {
                        Name = "Хризантемы",
                        Article = "FL004",
                        Category = "Цветы",
                        Price = 90m,
                        PurchasePrice = 60m,
                        Margin = 50,
                        Quantity = 150,
                        MinQuantity = 25,
                        SupplierId = supplier2.Id,
                        Location = "Стеллаж А3",
                        CreatedAt = DateTime.Now
                    },
                    new Product
                    {
                        Name = "Горшок пластиковый",
                        Article = "PT002",
                        Category = "Горшки",
                        Price = 80m,
                        PurchasePrice = 40m,
                        Margin = 100,
                        Quantity = 200,
                        MinQuantity = 30,
                        SupplierId = supplier3.Id,
                        Location = "Стеллаж Б2",
                        CreatedAt = DateTime.Now
                    },
                    new Product
                    {
                        Name = "Земля для цветов",
                        Article = "FR002",
                        Category = "Удобрения",
                        Price = 60m,
                        PurchasePrice = 35m,
                        Margin = 71.43m,
                        Quantity = 40,
                        MinQuantity = 10,
                        SupplierId = supplier4.Id,
                        Location = "Стеллаж В2",
                        ExpiryDate = DateTime.Now.AddYears(2),
                        CreatedAt = DateTime.Now
                    }
                };

                context.Products.AddRange(products);
                context.SaveChanges();
            }

            // 4. Добавляем транзакции
            if (!context.Transactions.Any())
            {
                var admin = context.Users.FirstOrDefault(u => u.Username == "admin");
                var manager = context.Users.FirstOrDefault(u => u.Username == "manager");
                var product1 = context.Products.FirstOrDefault(p => p.Article == "FL001");
                var product2 = context.Products.FirstOrDefault(p => p.Article == "FL002");
                var product3 = context.Products.FirstOrDefault(p => p.Article == "PT001");

                if (admin != null && manager != null)
                {
                    var transactions = new[]
                    {
                        // Поступления
                        new Transaction
                        {
                            Type = TransactionType.Поступление,
                            Date = DateTime.Now.AddDays(-30),
                            ProductId = product1.Id,
                            Quantity = 100,
                            UnitPrice = 100m,
                            UserId = admin.Id,
                            DocumentNumber = "INV-001",
                            Counterparty = "Голландские цветы",
                            CreatedAt = DateTime.Now.AddDays(-30)
                        },
                        new Transaction
                        {
                            Type = TransactionType.Поступление,
                            Date = DateTime.Now.AddDays(-30),
                            ProductId = product2.Id,
                            Quantity = 200,
                            UnitPrice = 50m,
                            UserId = admin.Id,
                            DocumentNumber = "INV-001",
                            Counterparty = "Местный питомник",
                            CreatedAt = DateTime.Now.AddDays(-30)
                        },
                        new Transaction
                        {
                            Type = TransactionType.Поступление,
                            Date = DateTime.Now.AddDays(-20),
                            ProductId = product3.Id,
                            Quantity = 50,
                            UnitPrice = 150m,
                            UserId = admin.Id,
                            DocumentNumber = "INV-002",
                            Counterparty = "Керамика-стиль",
                            CreatedAt = DateTime.Now.AddDays(-20)
                        },
                        
                        // Продажи
                        new Transaction
                        {
                            Type = TransactionType.Продажа,
                            Date = DateTime.Now.AddDays(-25),
                            ProductId = product1.Id,
                            Quantity = 30,
                            UnitPrice = 150m,
                            UserId = manager.Id,
                            DocumentNumber = "SALE-001",
                            Counterparty = "ООО Букет",
                            CreatedAt = DateTime.Now.AddDays(-25)
                        },
                        new Transaction
                        {
                            Type = TransactionType.Продажа,
                            Date = DateTime.Now.AddDays(-20),
                            ProductId = product2.Id,
                            Quantity = 50,
                            UnitPrice = 80m,
                            UserId = manager.Id,
                            DocumentNumber = "SALE-002",
                            Counterparty = "ИП Петрова",
                            CreatedAt = DateTime.Now.AddDays(-20)
                        },
                        new Transaction
                        {
                            Type = TransactionType.Продажа,
                            Date = DateTime.Now.AddDays(-18),
                            ProductId = product1.Id,
                            Quantity = 20,
                            UnitPrice = 150m,
                            UserId = manager.Id,
                            DocumentNumber = "SALE-003",
                            Counterparty = "ООО Флора",
                            CreatedAt = DateTime.Now.AddDays(-18)
                        },
                        new Transaction
                        {
                            Type = TransactionType.Продажа,
                            Date = DateTime.Now.AddDays(-10),
                            ProductId = product3.Id,
                            Quantity = 10,
                            UnitPrice = 250m,
                            UserId = manager.Id,
                            DocumentNumber = "SALE-004",
                            Counterparty = "ИП Сидоров",
                            CreatedAt = DateTime.Now.AddDays(-10)
                        }
                    };

                    context.Transactions.AddRange(transactions);
                    context.SaveChanges();
                }
            }

            base.Seed(context);
        }
    }
}
