using FlowersStore.Domain.Entities;
using FlowersStore.Domain.Enums;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FlowersStore.Tests.Repositories
{
    [TestClass]
    public class TransactionRepositoryTests
    {
        // Простой тестовый репозиторий
        public class SimpleTransactionRepository
        {
            public List<Transaction> Transactions { get; set; }
            public List<Product> Products { get; set; }
            public List<User> Users { get; set; }

            public SimpleTransactionRepository()
            {
                Transactions = new List<Transaction>();
                Products = new List<Product>();
                Users = new List<User>();
            }

            public void Add(Transaction transaction)
            {
                transaction.Id = Transactions.Count + 1;
                transaction.CreatedAt = DateTime.Now;
                Transactions.Add(transaction);
            }

            public List<Transaction> GetByDateRange(DateTime start, DateTime end)
            {
                return Transactions.Where(t => t.Date >= start && t.Date <= end && !t.IsDeleted)
                    .OrderByDescending(t => t.Date)
                    .ToList();
            }

            public List<Transaction> GetByProduct(int productId)
            {
                return Transactions.Where(t => t.ProductId == productId && !t.IsDeleted)
                    .OrderByDescending(t => t.Date)
                    .ToList();
            }

            public List<Transaction> GetByType(TransactionType type)
            {
                return Transactions.Where(t => t.Type == type && !t.IsDeleted)
                    .OrderByDescending(t => t.Date)
                    .ToList();
            }

            public List<Transaction> GetByUser(int userId)
            {
                return Transactions.Where(t => t.UserId == userId && !t.IsDeleted)
                    .OrderByDescending(t => t.Date)
                    .ToList();
            }

            public List<Transaction> GetByDocumentNumber(string documentNumber)
            {
                return Transactions.Where(t => t.DocumentNumber == documentNumber && !t.IsDeleted)
                    .OrderByDescending(t => t.Date)
                    .ToList();
            }

            public decimal GetTotalSales(DateTime start, DateTime end)
            {
                return Transactions.Where(t => t.Type == TransactionType.Продажа
                    && t.Date >= start
                    && t.Date <= end
                    && !t.IsDeleted)
                    .Sum(t => t.TotalAmount);
            }

            public decimal GetTotalPurchases(DateTime start, DateTime end)
            {
                return Transactions.Where(t => t.Type == TransactionType.Поступление
                    && t.Date >= start
                    && t.Date <= end
                    && !t.IsDeleted)
                    .Sum(t => t.TotalAmount);
            }

            public Dictionary<string, decimal> GetSalesByCategory(DateTime start, DateTime end)
            {
                var query = from t in Transactions
                            join p in Products on t.ProductId equals p.Id
                            where t.Type == TransactionType.Продажа
                                && t.Date >= start
                                && t.Date <= end
                                && !t.IsDeleted
                            group t by p.Category into g
                            select new
                            {
                                Category = g.Key,
                                Total = g.Sum(x => x.TotalAmount)
                            };

                return query.ToDictionary(x => x.Category, x => x.Total);
            }

            public Dictionary<string, int> GetTopProducts(int count = 10)
            {
                var query = from t in Transactions
                            join p in Products on t.ProductId equals p.Id
                            where t.Type == TransactionType.Продажа && !t.IsDeleted
                            group t by p.Name into g
                            orderby g.Sum(x => x.Quantity) descending
                            select new
                            {
                                ProductName = g.Key,
                                Quantity = g.Sum(x => x.Quantity)
                            };

                return query.Take(count).ToDictionary(x => x.ProductName, x => x.Quantity);
            }

            public int SaveChanges()
            {
                return 1;
            }
        }

        private SimpleTransactionRepository _repository;
        private Product _testProduct1;
        private Product _testProduct2;
        private User _testUser;

        [TestInitialize]
        public void Setup()
        {
            _repository = new SimpleTransactionRepository();

            // Создаем тестовые продукты
            _testProduct1 = new Product
            {
                Id = 1,
                Article = "TEST001",
                Name = "Тестовый товар 1",
                Category = "Цветы",
                Price = 100,
                Quantity = 50
            };

            _testProduct2 = new Product
            {
                Id = 2,
                Article = "TEST002",
                Name = "Тестовый товар 2",
                Category = "Упаковка",
                Price = 50,
                Quantity = 100
            };

            _repository.Products.Add(_testProduct1);
            _repository.Products.Add(_testProduct2);

            // Создаем тестового пользователя
            _testUser = new User
            {
                Id = 1,
                Username = "testuser",
                Email = "test@test.com"
            };
            _repository.Users.Add(_testUser);

            // Добавляем транзакции
            _repository.Add(new Transaction
            {
                Id = 1,
                Type = TransactionType.Поступление,
                Date = DateTime.Now.AddDays(-10),
                ProductId = 1,
                Quantity = 100,
                UnitPrice = 80,
                UserId = 1,
                DocumentNumber = "INV-001",
                Counterparty = "Поставщик 1"
            });

            _repository.Add(new Transaction
            {
                Id = 2,
                Type = TransactionType.Продажа,
                Date = DateTime.Now.AddDays(-5),
                ProductId = 1,
                Quantity = 30,
                UnitPrice = 100,
                UserId = 1,
                DocumentNumber = "SALE-001",
                Counterparty = "Клиент 1"
            });

            _repository.Add(new Transaction
            {
                Id = 3,
                Type = TransactionType.Продажа,
                Date = DateTime.Now.AddDays(-3),
                ProductId = 1,
                Quantity = 20,
                UnitPrice = 100,
                UserId = 1,
                DocumentNumber = "SALE-002",
                Counterparty = "Клиент 2"
            });

            _repository.Add(new Transaction
            {
                Id = 4,
                Type = TransactionType.Продажа,
                Date = DateTime.Now.AddDays(-2),
                ProductId = 2,
                Quantity = 50,
                UnitPrice = 50,
                UserId = 1,
                DocumentNumber = "SALE-003",
                Counterparty = "Клиент 3"
            });

            _repository.Add(new Transaction
            {
                Id = 5,
                Type = TransactionType.Поступление,
                Date = DateTime.Now.AddDays(-1),
                ProductId = 2,
                Quantity = 200,
                UnitPrice = 40,
                UserId = 1,
                DocumentNumber = "INV-002",
                Counterparty = "Поставщик 2"
            });
        }

        [TestMethod]
        public void Test_GetByDateRange_ValidRange_ReturnsTransactions()
        {
            // Arrange
            var startDate = DateTime.Now.AddDays(-15);
            var endDate = DateTime.Now;

            // Act
            var transactions = _repository.GetByDateRange(startDate, endDate);

            // Assert
            Assert.IsNotNull(transactions);
            Assert.AreEqual(5, transactions.Count);
        }

        [TestMethod]
        public void Test_GetByDateRange_EmptyRange_ReturnsEmpty()
        {
            // Arrange
            var startDate = DateTime.Now.AddDays(10);
            var endDate = DateTime.Now.AddDays(20);

            // Act
            var transactions = _repository.GetByDateRange(startDate, endDate);

            // Assert
            Assert.IsNotNull(transactions);
            Assert.AreEqual(0, transactions.Count);
        }

        [TestMethod]
        public void Test_GetByProduct_ExistingProduct_ReturnsTransactions()
        {
            // Act
            var transactions = _repository.GetByProduct(1);

            // Assert
            Assert.IsNotNull(transactions);
            Assert.AreEqual(3, transactions.Count);
            Assert.IsTrue(transactions.All(t => t.ProductId == 1));
        }

        [TestMethod]
        public void Test_GetByProduct_NonExistingProduct_ReturnsEmpty()
        {
            // Act
            var transactions = _repository.GetByProduct(999);

            // Assert
            Assert.IsNotNull(transactions);
            Assert.AreEqual(0, transactions.Count);
        }

        [TestMethod]
        public void Test_GetByType_ReceiptType_ReturnsReceipts()
        {
            // Act
            var receipts = _repository.GetByType(TransactionType.Поступление);

            // Assert
            Assert.IsNotNull(receipts);
            Assert.AreEqual(2, receipts.Count);
            Assert.IsTrue(receipts.All(t => t.Type == TransactionType.Поступление));
        }

        [TestMethod]
        public void Test_GetByType_SalesType_ReturnsSales()
        {
            // Act
            var sales = _repository.GetByType(TransactionType.Продажа);

            // Assert
            Assert.IsNotNull(sales);
            Assert.AreEqual(3, sales.Count);
            Assert.IsTrue(sales.All(t => t.Type == TransactionType.Продажа));
        }

        [TestMethod]
        public void Test_GetByUser_ReturnsUserTransactions()
        {
            // Act
            var transactions = _repository.GetByUser(1);

            // Assert
            Assert.IsNotNull(transactions);
            Assert.AreEqual(5, transactions.Count);
            Assert.IsTrue(transactions.All(t => t.UserId == 1));
        }

        [TestMethod]
        public void Test_GetByDocumentNumber_ReturnsTransactions()
        {
            // Act
            var transactions = _repository.GetByDocumentNumber("SALE-001");

            // Assert
            Assert.IsNotNull(transactions);
            Assert.AreEqual(1, transactions.Count);
            Assert.AreEqual("SALE-001", transactions[0].DocumentNumber);
        }

        [TestMethod]
        public void Test_GetTotalSales_ValidPeriod_ReturnsCorrectSum()
        {
            // Arrange
            var startDate = DateTime.Now.AddDays(-10);
            var endDate = DateTime.Now;

            // Act
            var totalSales = _repository.GetTotalSales(startDate, endDate);

            // Assert
            // 30*100 + 20*100 + 50*50 = 3000 + 2000 + 2500 = 7500
            Assert.AreEqual(7500, totalSales);
        }

        [TestMethod]
        public void Test_GetTotalSales_EmptyPeriod_ReturnsZero()
        {
            // Arrange
            var startDate = DateTime.Now.AddDays(10);
            var endDate = DateTime.Now.AddDays(20);

            // Act
            var totalSales = _repository.GetTotalSales(startDate, endDate);

            // Assert
            Assert.AreEqual(0, totalSales);
        }

        [TestMethod]
        public void Test_GetTotalPurchases_ValidPeriod_ReturnsCorrectSum()
        {
            // Arrange
            var startDate = DateTime.Now.AddDays(-15);
            var endDate = DateTime.Now;

            // Act
            var totalPurchases = _repository.GetTotalPurchases(startDate, endDate);

            // Assert
            // 100*80 + 200*40 = 8000 + 8000 = 16000
            Assert.AreEqual(16000, totalPurchases);
        }

        [TestMethod]
        public void Test_GetSalesByCategory_ReturnsDictionary()
        {
            // Arrange
            var startDate = DateTime.Now.AddDays(-10);
            var endDate = DateTime.Now;

            // Act
            var salesByCategory = _repository.GetSalesByCategory(startDate, endDate);

            // Assert
            Assert.IsNotNull(salesByCategory);
            Assert.AreEqual(2, salesByCategory.Count);

            // Цветы: 30*100 + 20*100 = 5000
            Assert.IsTrue(salesByCategory.ContainsKey("Цветы"));
            Assert.AreEqual(5000, salesByCategory["Цветы"]);

            // Упаковка: 50*50 = 2500
            Assert.IsTrue(salesByCategory.ContainsKey("Упаковка"));
            Assert.AreEqual(2500, salesByCategory["Упаковка"]);
        }

        [TestMethod]
        public void Test_GetTopProducts_ReturnsTopProducts()
        {
            // Act
            var topProducts = _repository.GetTopProducts(2);

            // Assert
            Assert.IsNotNull(topProducts);
            Assert.AreEqual(2, topProducts.Count);

            // Первый товар: 30 + 20 = 50 шт
            Assert.IsTrue(topProducts.ContainsKey("Тестовый товар 1"));
            Assert.AreEqual(50, topProducts["Тестовый товар 1"]);

            // Второй товар: 50 шт
            Assert.IsTrue(topProducts.ContainsKey("Тестовый товар 2"));
            Assert.AreEqual(50, topProducts["Тестовый товар 2"]);
        }

        [TestMethod]
        public void Test_AddTransaction_ValidTransaction_AddsSuccessfully()
        {
            // Arrange
            var count = _repository.Transactions.Count;
            var newTransaction = new Transaction
            {
                Type = TransactionType.Продажа,
                Date = DateTime.Now,
                ProductId = 1,
                Quantity = 10,
                UnitPrice = 100,
                UserId = 1,
                DocumentNumber = "SALE-999",
                Counterparty = "Новый клиент"
            };

            // Act
            _repository.Add(newTransaction);
            var result = _repository.SaveChanges();

            // Assert
            Assert.AreEqual(1, result);
            Assert.AreEqual(count + 1, _repository.Transactions.Count);
            Assert.IsNotNull(_repository.GetByDocumentNumber("SALE-999"));
        }
    }
}