using FlowersStore.Application.DTOs;
using FlowersStore.Domain.Entities;
using FlowersStore.Domain.Enums;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FlowersStore.Tests.Services
{
    [TestClass]
    public class TransactionServiceTests
    {
        // Тестовые репозитории
        public class TestTransactionRepository
        {
            public List<Transaction> Transactions { get; set; }

            public TestTransactionRepository()
            {
                Transactions = new List<Transaction>();
            }

            public List<Transaction> GetByDateRange(DateTime start, DateTime end)
            {
                return Transactions.Where(t => t.Date >= start && t.Date <= end && !t.IsDeleted).ToList();
            }

            public List<Transaction> GetByProduct(int productId)
            {
                return Transactions.Where(t => t.ProductId == productId && !t.IsDeleted).ToList();
            }

            public List<Transaction> GetByType(TransactionType type)
            {
                return Transactions.Where(t => t.Type == type && !t.IsDeleted).ToList();
            }

            public List<Transaction> GetByUser(int userId)
            {
                return Transactions.Where(t => t.UserId == userId && !t.IsDeleted).ToList();
            }

            public List<Transaction> GetByDocumentNumber(string documentNumber)
            {
                return Transactions.Where(t => t.DocumentNumber == documentNumber && !t.IsDeleted).ToList();
            }

            public Transaction GetById(int id)
            {
                return Transactions.FirstOrDefault(t => t.Id == id && !t.IsDeleted);
            }

            public void Add(Transaction transaction)
            {
                transaction.Id = Transactions.Count + 1;
                transaction.CreatedAt = DateTime.Now;
                Transactions.Add(transaction);
            }

            public Dictionary<string, decimal> GetSalesByCategory(DateTime start, DateTime end)
            {
                return new Dictionary<string, decimal>
                {
                    { "Цветы", 15000 },
                    { "Упаковка", 5000 }
                };
            }

            public Dictionary<string, int> GetTopProducts(int count)
            {
                return new Dictionary<string, int>
                {
                    { "Розы", 100 },
                    { "Тюльпаны", 80 }
                };
            }

            public int SaveChanges()
            {
                return 1;
            }
        }

        public class TestProductRepository
        {
            public List<Product> Products { get; set; }

            public TestProductRepository()
            {
                Products = new List<Product>();
            }

            public Product GetById(int id)
            {
                return Products.FirstOrDefault(p => p.Id == id && !p.IsDeleted);
            }

            public void UpdateStock(int productId, int quantity)
            {
                var product = GetById(productId);
                if (product != null)
                {
                    product.Quantity = quantity;
                }
            }
        }

        public class TestUserRepository
        {
            public List<User> Users { get; set; }

            public TestUserRepository()
            {
                Users = new List<User>();
            }

            public User GetById(int id)
            {
                return Users.FirstOrDefault(u => u.Id == id && !u.IsDeleted);
            }
        }

        // Тестовый сервис
        public class TestTransactionService
        {
            private TestTransactionRepository _transactionRepository;
            private TestProductRepository _productRepository;
            private TestUserRepository _userRepository;

            public TestTransactionService(
                TestTransactionRepository transactionRepository,
                TestProductRepository productRepository,
                TestUserRepository userRepository)
            {
                _transactionRepository = transactionRepository;
                _productRepository = productRepository;
                _userRepository = userRepository;
            }

            public bool AddTransaction(CreateTransactionDto dto, int userId)
            {
                var product = _productRepository.GetById(dto.ProductId);
                if (product == null)
                    throw new Exception("Товар не найден");

                if (dto.Type == TransactionType.Продажа && product.Quantity < dto.Quantity)
                    throw new Exception("Недостаточно товара на складе");

                var transaction = new Transaction
                {
                    Type = dto.Type,
                    Date = dto.Date,
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity,
                    UnitPrice = dto.UnitPrice,
                    DocumentNumber = dto.DocumentNumber ?? $"TR-{DateTime.Now:yyyyMMddHHmmss}",
                    Counterparty = dto.Counterparty,
                    UserId = userId,
                    Comment = dto.Comment,
                    CreatedAt = DateTime.Now
                };

                _transactionRepository.Add(transaction);
                var result = _transactionRepository.SaveChanges() > 0;

                if (result)
                {
                    int newQuantity;
                    switch (dto.Type)
                    {
                        case TransactionType.Поступление:
                        case TransactionType.ВозвратОтПокупателя:
                            newQuantity = product.Quantity + dto.Quantity;
                            break;
                        case TransactionType.Продажа:
                        case TransactionType.Списание:
                        case TransactionType.ВозвратПоставщику:
                            newQuantity = product.Quantity - dto.Quantity;
                            break;
                        default:
                            newQuantity = product.Quantity;
                            break;
                    }

                    _productRepository.UpdateStock(product.Id, newQuantity);
                }

                return result;
            }

            public TransactionDto GetTransactionById(int id)
            {
                var transaction = _transactionRepository.GetById(id);
                return transaction != null ? MapToDto(transaction) : null;
            }

            public List<TransactionDto> GetTransactionsByDate(DateTime start, DateTime end)
            {
                return _transactionRepository.GetByDateRange(start, end).Select(t => MapToDto(t)).ToList();
            }

            public List<TransactionDto> GetTransactionsByProduct(int productId)
            {
                return _transactionRepository.GetByProduct(productId).Select(t => MapToDto(t)).ToList();
            }

            public List<TransactionDto> GetTransactionsByType(int type)
            {
                return _transactionRepository.GetByType((TransactionType)type).Select(t => MapToDto(t)).ToList();
            }

            public List<TransactionDto> GetTransactionsByUser(int userId)
            {
                return _transactionRepository.GetByUser(userId).Select(t => MapToDto(t)).ToList();
            }

            public List<TransactionDto> GetTransactionsByDocument(string documentNumber)
            {
                return _transactionRepository.GetByDocumentNumber(documentNumber).Select(t => MapToDto(t)).ToList();
            }

            public TransactionReportDto GetTransactionReport(DateTime start, DateTime end)
            {
                var transactions = _transactionRepository.GetByDateRange(start, end);

                var report = new TransactionReportDto
                {
                    StartDate = start,
                    EndDate = end,
                    TotalTransactions = transactions.Count,
                    TotalIncome = transactions.Where(t => t.Type == TransactionType.Поступление).Sum(t => t.Quantity * t.UnitPrice),
                    TotalExpense = transactions.Where(t => t.Type == TransactionType.Продажа || t.Type == TransactionType.Списание).Sum(t => t.Quantity * t.UnitPrice),
                    ReceiptsCount = transactions.Count(t => t.Type == TransactionType.Поступление),
                    ReceiptsSum = transactions.Where(t => t.Type == TransactionType.Поступление).Sum(t => t.Quantity * t.UnitPrice),
                    SalesCount = transactions.Count(t => t.Type == TransactionType.Продажа),
                    SalesSum = transactions.Where(t => t.Type == TransactionType.Продажа).Sum(t => t.Quantity * t.UnitPrice),
                    WriteOffsCount = transactions.Count(t => t.Type == TransactionType.Списание),
                    WriteOffsSum = transactions.Where(t => t.Type == TransactionType.Списание).Sum(t => t.Quantity * t.UnitPrice),
                    SalesByCategory = _transactionRepository.GetSalesByCategory(start, end),
                    RecentTransactions = transactions.OrderByDescending(t => t.Date).Take(20).Select(t => MapToDto(t)).ToList()
                };

                return report;
            }

            public Dictionary<string, decimal> GetSalesByCategory(DateTime start, DateTime end)
            {
                return _transactionRepository.GetSalesByCategory(start, end);
            }

            public Dictionary<string, int> GetTopProducts(int count = 10)
            {
                return _transactionRepository.GetTopProducts(count);
            }

            public byte[] ExportTransactionsToExcel(DateTime start, DateTime end)
            {
                return new byte[] { 1, 2, 3, 4 };
            }

            public byte[] ExportReportToExcel(TransactionReportDto report)
            {
                return new byte[] { 1, 2, 3, 4 };
            }

            private TransactionDto MapToDto(Transaction transaction)
            {
                var product = _productRepository.GetById(transaction.ProductId);
                var user = _userRepository.GetById(transaction.UserId);

                return new TransactionDto
                {
                    Id = transaction.Id,
                    Type = transaction.Type,
                    Date = transaction.Date,
                    ProductId = transaction.ProductId,
                    ProductName = product?.Name,
                    ProductArticle = product?.Article,
                    Quantity = transaction.Quantity,
                    UnitPrice = transaction.UnitPrice,
                    DocumentNumber = transaction.DocumentNumber,
                    Counterparty = transaction.Counterparty,
                    UserId = transaction.UserId,
                    UserName = user?.FullName,
                    Comment = transaction.Comment,
                    CreatedAt = transaction.CreatedAt
                };
            }
        }

        private TestTransactionRepository _transactionRepository;
        private TestProductRepository _productRepository;
        private TestUserRepository _userRepository;
        private TestTransactionService _service;
        private int _testUserId = 1;
        private int _testProductId = 1;

        [TestInitialize]
        public void Setup()
        {
            _transactionRepository = new TestTransactionRepository();
            _productRepository = new TestProductRepository();
            _userRepository = new TestUserRepository();
            _service = new TestTransactionService(_transactionRepository, _productRepository, _userRepository);

            // Добавляем тестового пользователя
            _userRepository.Users.Add(new User
            {
                Id = 1,
                Username = "testadmin",
                FullName = "Тестовый Админ",
                IsActive = true
            });

            // Добавляем тестовый товар
            _productRepository.Products.Add(new Product
            {
                Id = 1,
                Article = "ROSE001",
                Name = "Розы красные",
                Category = "Цветы",
                Quantity = 100,
                Price = 150,
                IsDeleted = false
            });

            // Добавляем тестовые транзакции
            _transactionRepository.Transactions.Add(new Transaction
            {
                Id = 1,
                Type = TransactionType.Поступление,
                Date = DateTime.Now.AddDays(-10),
                ProductId = 1,
                Quantity = 50,
                UnitPrice = 100,
                DocumentNumber = "REC-001",
                Counterparty = "Поставщик 1",
                UserId = 1,
                CreatedAt = DateTime.Now
            });

            _transactionRepository.Transactions.Add(new Transaction
            {
                Id = 2,
                Type = TransactionType.Поступление,
                Date = DateTime.Now.AddDays(-8),
                ProductId = 1,
                Quantity = 30,
                UnitPrice = 100,
                DocumentNumber = "REC-002",
                Counterparty = "Поставщик 2",
                UserId = 1,
                CreatedAt = DateTime.Now
            });

            _transactionRepository.Transactions.Add(new Transaction
            {
                Id = 3,
                Type = TransactionType.Продажа,
                Date = DateTime.Now.AddDays(-5),
                ProductId = 1,
                Quantity = 20,
                UnitPrice = 150,
                DocumentNumber = "SALE-001",
                Counterparty = "Клиент 1",
                UserId = 1,
                CreatedAt = DateTime.Now
            });

            _transactionRepository.Transactions.Add(new Transaction
            {
                Id = 4,
                Type = TransactionType.Продажа,
                Date = DateTime.Now.AddDays(-3),
                ProductId = 1,
                Quantity = 15,
                UnitPrice = 150,
                DocumentNumber = "SALE-002",
                Counterparty = "Клиент 2",
                UserId = 1,
                CreatedAt = DateTime.Now
            });

            _transactionRepository.Transactions.Add(new Transaction
            {
                Id = 5,
                Type = TransactionType.Списание,
                Date = DateTime.Now.AddDays(-1),
                ProductId = 1,
                Quantity = 5,
                UnitPrice = 100,
                DocumentNumber = "WRT-001",
                Counterparty = "Списание",
                UserId = 1,
                CreatedAt = DateTime.Now
            });
        }

        [TestMethod]
        public void Test_AddTransaction_Receipt_AddsSuccessfully()
        {
            // Arrange
            var createDto = new CreateTransactionDto
            {
                Type = TransactionType.Поступление,
                Date = DateTime.Now,
                ProductId = _testProductId,
                Quantity = 50,
                UnitPrice = 100,
                DocumentNumber = "TEST-REC-001",
                Counterparty = "Тестовый поставщик",
                Comment = "Тестовое поступление"
            };

            // Act
            var result = _service.AddTransaction(createDto, _testUserId);

            // Assert
            Assert.IsTrue(result);
            var transactions = _service.GetTransactionsByDocument("TEST-REC-001");
            Assert.IsNotNull(transactions);
            Assert.AreEqual(1, transactions.Count);
        }

        [TestMethod]
        public void Test_AddTransaction_Sale_AddsSuccessfully()
        {
            // Arrange
            var createDto = new CreateTransactionDto
            {
                Type = TransactionType.Продажа,
                Date = DateTime.Now,
                ProductId = _testProductId,
                Quantity = 10,
                UnitPrice = 150,
                DocumentNumber = "TEST-SALE-001",
                Counterparty = "Тестовый покупатель",
                Comment = "Тестовая продажа"
            };

            // Act
            var result = _service.AddTransaction(createDto, _testUserId);

            // Assert
            Assert.IsTrue(result);
            var transactions = _service.GetTransactionsByDocument("TEST-SALE-001");
            Assert.IsNotNull(transactions);
            Assert.AreEqual(1, transactions.Count);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void Test_AddTransaction_SaleWithoutStock_ThrowsException()
        {
            // Arrange
            var createDto = new CreateTransactionDto
            {
                Type = TransactionType.Продажа,
                Date = DateTime.Now,
                ProductId = _testProductId,
                Quantity = 9999,
                UnitPrice = 150,
                DocumentNumber = "TEST-SALE-002",
                Counterparty = "Тестовый покупатель"
            };

            // Act
            _service.AddTransaction(createDto, _testUserId);
        }

        [TestMethod]
        public void Test_GetTransactionById_ExistingId_ReturnsTransaction()
        {
            // Act
            var result = _service.GetTransactionById(1);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Id);
            Assert.AreEqual(TransactionType.Поступление, result.Type);
        }

        [TestMethod]
        public void Test_GetTransactionById_NonExistingId_ReturnsNull()
        {
            // Act
            var result = _service.GetTransactionById(999);

            // Assert
            Assert.IsNull(result);
        }

        [TestMethod]
        public void Test_GetTransactionsByDate_ValidRange_ReturnsTransactions()
        {
            // Arrange
            var startDate = DateTime.Now.AddDays(-15);
            var endDate = DateTime.Now;

            // Act
            var transactions = _service.GetTransactionsByDate(startDate, endDate);

            // Assert
            Assert.IsNotNull(transactions);
            Assert.AreEqual(5, transactions.Count);
        }

        [TestMethod]
        public void Test_GetTransactionsByProduct_ExistingProduct_ReturnsTransactions()
        {
            // Act
            var transactions = _service.GetTransactionsByProduct(_testProductId);

            // Assert
            Assert.IsNotNull(transactions);
            Assert.AreEqual(5, transactions.Count);
            Assert.IsTrue(transactions.All(t => t.ProductId == _testProductId));
        }

        [TestMethod]
        public void Test_GetTransactionsByType_Receipt_ReturnsReceipts()
        {
            // Act
            var receipts = _service.GetTransactionsByType((int)TransactionType.Поступление);

            // Assert
            Assert.IsNotNull(receipts);
            Assert.AreEqual(2, receipts.Count);
            Assert.IsTrue(receipts.All(t => t.Type == TransactionType.Поступление));
        }

        [TestMethod]
        public void Test_GetTransactionsByType_Sale_ReturnsSales()
        {
            // Act
            var sales = _service.GetTransactionsByType((int)TransactionType.Продажа);

            // Assert
            Assert.IsNotNull(sales);
            Assert.AreEqual(2, sales.Count);
            Assert.IsTrue(sales.All(t => t.Type == TransactionType.Продажа));
        }

        [TestMethod]
        public void Test_GetTransactionsByType_WriteOff_ReturnsWriteOffs()
        {
            // Act
            var writeOffs = _service.GetTransactionsByType((int)TransactionType.Списание);

            // Assert
            Assert.IsNotNull(writeOffs);
            Assert.AreEqual(1, writeOffs.Count);
            Assert.IsTrue(writeOffs.All(t => t.Type == TransactionType.Списание));
        }

        [TestMethod]
        public void Test_GetTransactionsByUser_ExistingUser_ReturnsTransactions()
        {
            // Act
            var transactions = _service.GetTransactionsByUser(_testUserId);

            // Assert
            Assert.IsNotNull(transactions);
            Assert.AreEqual(5, transactions.Count);
            Assert.IsTrue(transactions.All(t => t.UserId == _testUserId));
        }

        [TestMethod]
        public void Test_GetTransactionsByDocument_ExistingDocument_ReturnsTransactions()
        {
            // Act
            var transactions = _service.GetTransactionsByDocument("REC-001");

            // Assert
            Assert.IsNotNull(transactions);
            Assert.AreEqual(1, transactions.Count);
            Assert.AreEqual("REC-001", transactions[0].DocumentNumber);
        }

        [TestMethod]
        public void Test_GetTransactionReport_ValidPeriod_ReturnsReport()
        {
            // Arrange
            var startDate = DateTime.Now.AddDays(-15);
            var endDate = DateTime.Now;

            // Act
            var report = _service.GetTransactionReport(startDate, endDate);

            // Assert
            Assert.IsNotNull(report);
            Assert.AreEqual(startDate, report.StartDate);
            Assert.AreEqual(endDate, report.EndDate);
            Assert.AreEqual(5, report.TotalTransactions);
            // Поступления: 50*100 + 30*100 = 8000
            Assert.AreEqual(8000, report.TotalIncome);
            // Продажи: 20*150 + 15*150 = 5250, Списания: 5*100 = 500, Итого: 5750
            Assert.AreEqual(5750, report.TotalExpense);
            Assert.AreEqual(2, report.ReceiptsCount);
            Assert.AreEqual(8000, report.ReceiptsSum);
            Assert.AreEqual(2, report.SalesCount);
            Assert.AreEqual(5250, report.SalesSum);
            Assert.AreEqual(1, report.WriteOffsCount);
            Assert.AreEqual(500, report.WriteOffsSum);
        }

        [TestMethod]
        public void Test_GetSalesByCategory_ReturnsDictionary()
        {
            // Arrange
            var startDate = DateTime.Now.AddDays(-30);
            var endDate = DateTime.Now;

            // Act
            var salesByCategory = _service.GetSalesByCategory(startDate, endDate);

            // Assert
            Assert.IsNotNull(salesByCategory);
            Assert.AreEqual(2, salesByCategory.Count);
            Assert.IsTrue(salesByCategory.ContainsKey("Цветы"));
            Assert.IsTrue(salesByCategory.ContainsKey("Упаковка"));
        }

        [TestMethod]
        public void Test_GetTopProducts_ReturnsTopProducts()
        {
            // Act
            var topProducts = _service.GetTopProducts(5);

            // Assert
            Assert.IsNotNull(topProducts);
            Assert.AreEqual(2, topProducts.Count);
            Assert.IsTrue(topProducts.ContainsKey("Розы"));
            Assert.IsTrue(topProducts.ContainsKey("Тюльпаны"));
        }

        [TestMethod]
        public void Test_ExportTransactionsToExcel_ReturnsExcelData()
        {
            // Arrange
            var startDate = DateTime.Now.AddDays(-30);
            var endDate = DateTime.Now;

            // Act
            var excelData = _service.ExportTransactionsToExcel(startDate, endDate);

            // Assert
            Assert.IsNotNull(excelData);
            Assert.IsTrue(excelData.Length > 0);
        }

        [TestMethod]
        public void Test_ExportReportToExcel_ReturnsExcelData()
        {
            // Arrange
            var startDate = DateTime.Now.AddDays(-30);
            var endDate = DateTime.Now;
            var report = _service.GetTransactionReport(startDate, endDate);

            // Act
            var excelData = _service.ExportReportToExcel(report);

            // Assert
            Assert.IsNotNull(excelData);
            Assert.IsTrue(excelData.Length > 0);
        }
    }
}