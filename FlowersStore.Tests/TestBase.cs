using System;
using System.Data.Entity;
using System.Linq;
using FlowersStore.Domain.Entities;
using FlowersStore.Domain.Enums;
using FlowersStore.Infrastructure.Data;
using FlowersStore.Tests.Helpers;

namespace FlowersStore.Tests
{
    public abstract class TestBase : IDisposable
    {
        protected AppDbContext _context;
        protected bool _disposed = false;

        protected TestBase()
        {
            // Используем InMemory базу данных для тестов
            Database.SetInitializer(new DropCreateDatabaseAlways<AppDbContext>());
            _context = new AppDbContext();
            _context.Database.Initialize(true);

            // Заполняем тестовыми данными
            SeedTestData();
        }

        protected virtual void SeedTestData()
        {
            // Добавляем тестовых пользователей
            if (!_context.Users.Any())
            {
                _context.Users.AddRange(new[]
                {
                    new User
                    {
                        Username = "testadmin",
                        PasswordHash = PasswordHelper.HashPassword("admin123"),
                        Email = "testadmin@test.com",
                        FullName = "Тестовый Админ",
                        Role = UserRole.Администратор,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new User
                    {
                        Username = "testuser",
                        PasswordHash = PasswordHelper.HashPassword("user123"),
                        Email = "testuser@test.com",
                        FullName = "Тестовый Пользователь",
                        Role = UserRole.Наблюдатель,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new User
                    {
                        Username = "testworker",
                        PasswordHash = PasswordHelper.HashPassword("worker123"),
                        Email = "testworker@test.com",
                        FullName = "Тестовый Кладовщик",
                        Role = UserRole.Кладовщик,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    }
                });
                _context.SaveChanges();
            }

            // Добавляем тестовых поставщиков
            if (!_context.Suppliers.Any())
            {
                _context.Suppliers.AddRange(new[]
                {
                    new Supplier
                    {
                        Name = "Тестовый поставщик 1",
                        ContactPerson = "Иван Иванов",
                        Phone = "+7 (123) 456-78-90",
                        Email = "supplier1@test.com",
                        IsActive = true,
                        Rating = 5,
                        CreatedAt = DateTime.Now
                    },
                    new Supplier
                    {
                        Name = "Тестовый поставщик 2",
                        ContactPerson = "Петр Петров",
                        Phone = "+7 (987) 654-32-10",
                        Email = "supplier2@test.com",
                        IsActive = true,
                        Rating = 4,
                        CreatedAt = DateTime.Now
                    }
                });
                _context.SaveChanges();
            }

            // Добавляем тестовые товары
            if (!_context.Products.Any())
            {
                var supplier1 = _context.Suppliers.FirstOrDefault(s => s.Name == "Тестовый поставщик 1");

                _context.Products.AddRange(new[]
                {
                    new Product
                    {
                        Name = "Тестовый товар 1",
                        Article = "TEST001",
                        Category = "Тестовая категория",
                        Price = 100,
                        PurchasePrice = 80,
                        Quantity = 50,
                        MinQuantity = 10,
                        SupplierId = supplier1.Id,
                        Location = "Тестовый стеллаж",
                        CreatedAt = DateTime.Now
                    },
                    new Product
                    {
                        Name = "Тестовый товар 2",
                        Article = "TEST002",
                        Category = "Тестовая категория",
                        Price = 200,
                        PurchasePrice = 150,
                        Quantity = 30,
                        MinQuantity = 5,
                        SupplierId = supplier1.Id,
                        Location = "Тестовый стеллаж",
                        CreatedAt = DateTime.Now
                    },
                    new Product
                    {
                        Name = "Тестовый товар с малым остатком",
                        Article = "TEST003",
                        Category = "Тестовая категория",
                        Price = 150,
                        PurchasePrice = 120,
                        Quantity = 3,
                        MinQuantity = 10,
                        CreatedAt = DateTime.Now
                    }
                });
                _context.SaveChanges();
            }

            // Добавляем тестовые транзакции
            if (!_context.Transactions.Any())
            {
                var product1 = _context.Products.FirstOrDefault(p => p.Article == "TEST001");
                var product2 = _context.Products.FirstOrDefault(p => p.Article == "TEST002");
                var admin = _context.Users.FirstOrDefault(u => u.Username == "testadmin");

                if (product1 != null && admin != null)
                {
                    _context.Transactions.AddRange(new[]
                    {
                        new Transaction
                        {
                            Type = TransactionType.Поступление,
                            Date = DateTime.Now.AddDays(-10),
                            ProductId = product1.Id,
                            Quantity = 100,
                            UnitPrice = 80,
                            UserId = admin.Id,
                            DocumentNumber = "TEST-REC-001",
                            Counterparty = "Тестовый поставщик",
                            CreatedAt = DateTime.Now.AddDays(-10)
                        },
                        new Transaction
                        {
                            Type = TransactionType.Продажа,
                            Date = DateTime.Now.AddDays(-5),
                            ProductId = product1.Id,
                            Quantity = 30,
                            UnitPrice = 100,
                            UserId = admin.Id,
                            DocumentNumber = "TEST-SALE-001",
                            Counterparty = "Тестовый покупатель",
                            CreatedAt = DateTime.Now.AddDays(-5)
                        },
                        new Transaction
                        {
                            Type = TransactionType.Продажа,
                            Date = DateTime.Now.AddDays(-3),
                            ProductId = product2.Id,
                            Quantity = 10,
                            UnitPrice = 200,
                            UserId = admin.Id,
                            DocumentNumber = "TEST-SALE-002",
                            Counterparty = "Тестовый покупатель",
                            CreatedAt = DateTime.Now.AddDays(-3)
                        }
                    });
                    _context.SaveChanges();
                }
            }
        }
        public void Dispose()
        {
            if (!_disposed)
            {
                _context?.Dispose();
                _disposed = true;
            }
        }
    }
}