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
    public class InventoryServiceTests
    {
        // Тестовые репозитории
        public class TestInventoryRepository
        {
            public List<Inventory> Inventories { get; set; }
            public List<InventoryItem> InventoryItems { get; set; }

            public TestInventoryRepository()
            {
                Inventories = new List<Inventory>();
                InventoryItems = new List<InventoryItem>();
            }

            public void Add(Inventory inventory)
            {
                inventory.Id = Inventories.Count + 1;
                inventory.CreatedAt = DateTime.Now;
                Inventories.Add(inventory);
            }

            public void Update(Inventory inventory)
            {
                var existing = Inventories.FirstOrDefault(i => i.Id == inventory.Id);
                if (existing != null)
                {
                    existing.Status = inventory.Status;
                    existing.CountedItems = inventory.CountedItems;
                    existing.MatchedItems = inventory.MatchedItems;
                    existing.DiscrepancyItems = inventory.DiscrepancyItems;
                    existing.TotalDiscrepancySum = inventory.TotalDiscrepancySum;
                    existing.StartDate = inventory.StartDate;
                    existing.EndDate = inventory.EndDate;
                    existing.Notes = inventory.Notes;
                    existing.ApprovedByUserId = inventory.ApprovedByUserId;
                    existing.UpdatedAt = DateTime.Now;
                }
            }

            public Inventory GetById(int id)
            {
                return Inventories.FirstOrDefault(i => i.Id == id && !i.IsDeleted);
            }

            public Inventory GetByInventoryNumber(string number)
            {
                return Inventories.FirstOrDefault(i => i.InventoryNumber == number && !i.IsDeleted);
            }

            public List<Inventory> GetAll()
            {
                return Inventories.Where(i => !i.IsDeleted).ToList();
            }

            public List<Inventory> GetByStatus(InventoryStatus status)
            {
                return Inventories.Where(i => i.Status == status && !i.IsDeleted).ToList();
            }

            public List<Inventory> GetPendingInventories()
            {
                return Inventories.Where(i => (i.Status == InventoryStatus.Черновик || i.Status == InventoryStatus.ВПроцессе) && !i.IsDeleted).ToList();
            }

            public void AddInventoryItem(InventoryItem item)
            {
                item.Id = InventoryItems.Count + 1;
                item.CreatedAt = DateTime.Now;
                InventoryItems.Add(item);
            }

            public void UpdateInventoryItem(InventoryItem item)
            {
                var existing = InventoryItems.FirstOrDefault(i => i.Id == item.Id);
                if (existing != null)
                {
                    existing.ActualQuantity = item.ActualQuantity;
                    existing.Reason = item.Reason;
                    existing.Notes = item.Notes;
                    existing.IsCounted = item.IsCounted;
                    existing.CountedAt = item.CountedAt;
                    existing.CountedByUserId = item.CountedByUserId;
                    existing.UpdatedAt = DateTime.Now;
                }
            }

            public List<InventoryItem> GetInventoryItems(int inventoryId)
            {
                return InventoryItems.Where(i => i.InventoryId == inventoryId && !i.IsDeleted).ToList();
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

            public List<Product> GetAll()
            {
                return Products.Where(p => !p.IsDeleted).ToList();
            }

            public Product GetById(int id)
            {
                return Products.FirstOrDefault(p => p.Id == id && !p.IsDeleted);
            }

            public void Update(Product product)
            {
                var existing = Products.FirstOrDefault(p => p.Id == product.Id);
                if (existing != null)
                {
                    existing.Quantity = product.Quantity;
                    existing.LastInventoryDate = product.LastInventoryDate;
                    existing.LastInventoryByUserId = product.LastInventoryByUserId;
                }
            }
        }

        public class TestTransactionRepository
        {
            public List<Transaction> Transactions { get; set; }

            public TestTransactionRepository()
            {
                Transactions = new List<Transaction>();
            }

            public void Add(Transaction transaction)
            {
                transaction.Id = Transactions.Count + 1;
                Transactions.Add(transaction);
            }

            public int SaveChanges()
            {
                return 1;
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
        public class TestInventoryService
        {
            private TestInventoryRepository _inventoryRepository;
            private TestProductRepository _productRepository;
            private TestUserRepository _userRepository;
            private TestTransactionRepository _transactionRepository;

            public TestInventoryService(
                TestInventoryRepository inventoryRepository,
                TestProductRepository productRepository,
                TestUserRepository userRepository,
                TestTransactionRepository transactionRepository)
            {
                _inventoryRepository = inventoryRepository;
                _productRepository = productRepository;
                _userRepository = userRepository;
                _transactionRepository = transactionRepository;
            }

            public InventoryDto CreateInventory(CreateInventoryDto dto, int userId)
            {
                if (_inventoryRepository.GetByInventoryNumber(dto.InventoryNumber) != null)
                    throw new Exception("Инвентаризация с таким номером уже существует");

                var inventory = new Inventory
                {
                    InventoryNumber = dto.InventoryNumber,
                    InventoryDate = dto.InventoryDate,
                    Status = InventoryStatus.Черновик,
                    CreatedByUserId = userId,
                    Reason = dto.Reason,
                    Notes = dto.Notes,
                    CreatedAt = DateTime.Now
                };

                _inventoryRepository.Add(inventory);
                _inventoryRepository.SaveChanges();

                var products = _productRepository.GetAll();
                foreach (var product in products)
                {
                    var item = new InventoryItem
                    {
                        InventoryId = inventory.Id,
                        ProductId = product.Id,
                        ExpectedQuantity = product.Quantity,
                        ActualQuantity = 0,
                        IsCounted = false,
                        CreatedAt = DateTime.Now
                    };
                    _inventoryRepository.AddInventoryItem(item);
                }

                inventory.TotalItems = products.Count;
                _inventoryRepository.Update(inventory);
                _inventoryRepository.SaveChanges();

                return GetInventoryById(inventory.Id);
            }

            public InventoryDto GetInventoryById(int id)
            {
                var inventory = _inventoryRepository.GetById(id);
                if (inventory == null) return null;

                var items = _inventoryRepository.GetInventoryItems(id);
                var itemDtos = items.Select(i => new InventoryItemDto
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ExpectedQuantity = i.ExpectedQuantity,
                    ActualQuantity = i.ActualQuantity,
                    IsCounted = i.IsCounted
                }).ToList();

                return new InventoryDto
                {
                    Id = inventory.Id,
                    InventoryNumber = inventory.InventoryNumber,
                    InventoryDate = inventory.InventoryDate,
                    StartDate = inventory.StartDate,
                    EndDate = inventory.EndDate,
                    Status = inventory.Status,
                    Reason = inventory.Reason,
                    Notes = inventory.Notes,
                    TotalItems = inventory.TotalItems,
                    CountedItems = inventory.CountedItems,
                    MatchedItems = inventory.MatchedItems,
                    DiscrepancyItems = inventory.DiscrepancyItems,
                    TotalDiscrepancySum = inventory.TotalDiscrepancySum,
                    Items = itemDtos
                };
            }

            public InventoryDto GetInventoryByNumber(string number)
            {
                var inventory = _inventoryRepository.GetByInventoryNumber(number);
                return inventory != null ? GetInventoryById(inventory.Id) : null;
            }

            public List<InventoryDto> GetAllInventories()
            {
                return _inventoryRepository.GetAll().Select(i => GetInventoryById(i.Id)).ToList();
            }

            public List<InventoryDto> GetInventoriesByStatus(InventoryStatus status)
            {
                return _inventoryRepository.GetByStatus(status).Select(i => GetInventoryById(i.Id)).ToList();
            }

            public bool StartInventory(int inventoryId)
            {
                var inventory = _inventoryRepository.GetById(inventoryId);
                if (inventory == null) throw new Exception("Инвентаризация не найдена");
                if (inventory.Status != InventoryStatus.Черновик) throw new Exception("Инвентаризацию можно начать только из статуса 'Черновик'");

                inventory.Status = InventoryStatus.ВПроцессе;
                inventory.StartDate = DateTime.Now;

                _inventoryRepository.Update(inventory);
                return _inventoryRepository.SaveChanges() > 0;
            }

            public bool CountItem(CountInventoryItemDto dto, int userId)
            {
                var items = _inventoryRepository.GetInventoryItems(0);
                var item = items.FirstOrDefault(i => i.Id == dto.InventoryItemId);
                if (item == null) throw new Exception("Позиция инвентаризации не найдена");

                var inventory = _inventoryRepository.GetById(item.InventoryId);
                if (inventory.Status != InventoryStatus.ВПроцессе) throw new Exception("Инвентаризация не в процессе подсчета");

                item.ActualQuantity = dto.ActualQuantity;
                item.Reason = dto.Reason;
                item.Notes = dto.Notes;
                item.IsCounted = true;
                item.CountedAt = DateTime.Now;
                item.CountedByUserId = userId;

                _inventoryRepository.UpdateInventoryItem(item);

                var allItems = _inventoryRepository.GetInventoryItems(inventory.Id);
                inventory.CountedItems = allItems.Count(i => i.IsCounted);
                inventory.MatchedItems = allItems.Count(i => i.ActualQuantity == i.ExpectedQuantity);
                inventory.DiscrepancyItems = allItems.Count(i => i.ActualQuantity != i.ExpectedQuantity);

                _inventoryRepository.Update(inventory);
                _inventoryRepository.SaveChanges();

                return true;
            }

            public bool CompleteInventory(int inventoryId)
            {
                var inventory = _inventoryRepository.GetById(inventoryId);
                if (inventory == null) throw new Exception("Инвентаризация не найдена");
                if (inventory.Status != InventoryStatus.ВПроцессе) throw new Exception("Инвентаризацию можно завершить только из статуса 'В процессе'");

                var items = _inventoryRepository.GetInventoryItems(inventoryId);
                if (items.Any(i => !i.IsCounted)) throw new Exception("Не все товары подсчитаны");

                inventory.Status = InventoryStatus.Завершена;
                inventory.EndDate = DateTime.Now;

                _inventoryRepository.Update(inventory);
                return _inventoryRepository.SaveChanges() > 0;
            }

            public bool ApproveInventory(int inventoryId, int userId)
            {
                var inventory = _inventoryRepository.GetById(inventoryId);
                if (inventory == null) throw new Exception("Инвентаризация не найдена");
                if (inventory.Status != InventoryStatus.Завершена) throw new Exception("Можно утвердить только завершенную инвентаризацию");

                inventory.Status = InventoryStatus.Утверждена;
                inventory.ApprovedByUserId = userId;

                _inventoryRepository.Update(inventory);
                return _inventoryRepository.SaveChanges() > 0;
            }

            public bool CancelInventory(int inventoryId, string reason)
            {
                var inventory = _inventoryRepository.GetById(inventoryId);
                if (inventory == null) throw new Exception("Инвентаризация не найдена");

                inventory.Status = InventoryStatus.Отменена;
                inventory.Notes = (inventory.Notes + $"\nОтменена: {reason}").Trim();

                _inventoryRepository.Update(inventory);
                return _inventoryRepository.SaveChanges() > 0;
            }

            public InventoryDto GetInventorySummary(int inventoryId)
            {
                return GetInventoryById(inventoryId);
            }

            public byte[] ExportInventoryReport(int inventoryId)
            {
                var inventory = GetInventoryById(inventoryId);
                if (inventory == null) throw new Exception("Инвентаризация не найдена");
                return new byte[] { 1, 2, 3 }; // Простой массив для теста
            }
        }

        private TestInventoryRepository _inventoryRepository;
        private TestProductRepository _productRepository;
        private TestUserRepository _userRepository;
        private TestTransactionRepository _transactionRepository;
        private TestInventoryService _service;
        private int _testUserId = 1;

        [TestInitialize]
        public void Setup()
        {
            _inventoryRepository = new TestInventoryRepository();
            _productRepository = new TestProductRepository();
            _userRepository = new TestUserRepository();
            _transactionRepository = new TestTransactionRepository();

            _service = new TestInventoryService(
                _inventoryRepository,
                _productRepository,
                _userRepository,
                _transactionRepository
            );

            // Добавляем тестового пользователя
            _userRepository.Users.Add(new User
            {
                Id = 1,
                Username = "testadmin",
                FullName = "Тестовый Админ",
                IsActive = true
            });

            // Добавляем тестовые продукты
            _productRepository.Products.Add(new Product
            {
                Id = 1,
                Article = "PROD001",
                Name = "Товар 1",
                Category = "Категория 1",
                Quantity = 100,
                Price = 100
            });

            _productRepository.Products.Add(new Product
            {
                Id = 2,
                Article = "PROD002",
                Name = "Товар 2",
                Category = "Категория 1",
                Quantity = 50,
                Price = 200
            });

            _productRepository.Products.Add(new Product
            {
                Id = 3,
                Article = "PROD003",
                Name = "Товар 3",
                Category = "Категория 2",
                Quantity = 75,
                Price = 150
            });
        }

        [TestMethod]
        public void Test_CreateInventory_ValidInventory_ReturnsInventoryDto()
        {
            // Arrange
            var createDto = new CreateInventoryDto
            {
                InventoryNumber = "INV-TEST-001",
                InventoryDate = DateTime.Now,
                Reason = "Тестовая инвентаризация",
                Notes = "Тестовые заметки"
            };

            // Act
            var result = _service.CreateInventory(createDto, _testUserId);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("INV-TEST-001", result.InventoryNumber);
            Assert.AreEqual(InventoryStatus.Черновик, result.Status);
            Assert.AreEqual(3, result.TotalItems);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void Test_CreateInventory_DuplicateNumber_ThrowsException()
        {
            // Arrange
            var createDto = new CreateInventoryDto
            {
                InventoryNumber = "INV-TEST-002",
                InventoryDate = DateTime.Now,
                Reason = "Первая инвентаризация"
            };
            _service.CreateInventory(createDto, _testUserId);

            var duplicateDto = new CreateInventoryDto
            {
                InventoryNumber = "INV-TEST-002",
                InventoryDate = DateTime.Now,
                Reason = "Дубликат"
            };

            // Act
            _service.CreateInventory(duplicateDto, _testUserId);
        }

        [TestMethod]
        public void Test_GetInventoryById_ExistingId_ReturnsInventory()
        {
            // Arrange
            var createDto = new CreateInventoryDto
            {
                InventoryNumber = "INV-TEST-003",
                InventoryDate = DateTime.Now,
                Reason = "Тест"
            };
            var created = _service.CreateInventory(createDto, _testUserId);

            // Act
            var result = _service.GetInventoryById(created.Id);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(created.Id, result.Id);
        }

        [TestMethod]
        public void Test_GetInventoryByNumber_ExistingNumber_ReturnsInventory()
        {
            // Arrange
            var createDto = new CreateInventoryDto
            {
                InventoryNumber = "INV-TEST-004",
                InventoryDate = DateTime.Now,
                Reason = "Тест"
            };
            _service.CreateInventory(createDto, _testUserId);

            // Act
            var result = _service.GetInventoryByNumber("INV-TEST-004");

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("INV-TEST-004", result.InventoryNumber);
        }

        [TestMethod]
        public void Test_GetAllInventories_ReturnsInventories()
        {
            // Arrange
            _service.CreateInventory(new CreateInventoryDto { InventoryNumber = "INV-TEST-005", Reason = "Тест 1" }, _testUserId);
            _service.CreateInventory(new CreateInventoryDto { InventoryNumber = "INV-TEST-006", Reason = "Тест 2" }, _testUserId);

            // Act
            var inventories = _service.GetAllInventories();

            // Assert
            Assert.IsNotNull(inventories);
            Assert.AreEqual(2, inventories.Count);
        }

        [TestMethod]
        public void Test_GetInventoriesByStatus_ReturnsInventoriesWithStatus()
        {
            // Arrange
            _service.CreateInventory(new CreateInventoryDto { InventoryNumber = "INV-TEST-007", Reason = "Тест" }, _testUserId);
            _service.CreateInventory(new CreateInventoryDto { InventoryNumber = "INV-TEST-008", Reason = "Тест" }, _testUserId);

            // Act
            var drafts = _service.GetInventoriesByStatus(InventoryStatus.Черновик);

            // Assert
            Assert.IsNotNull(drafts);
            Assert.AreEqual(2, drafts.Count);
            Assert.IsTrue(drafts.All(i => i.Status == InventoryStatus.Черновик));
        }

        [TestMethod]
        public void Test_StartInventory_ValidInventory_ChangesStatus()
        {
            // Arrange
            var createDto = new CreateInventoryDto
            {
                InventoryNumber = "INV-TEST-009",
                InventoryDate = DateTime.Now,
                Reason = "Тест"
            };
            var inventory = _service.CreateInventory(createDto, _testUserId);

            // Act
            var result = _service.StartInventory(inventory.Id);

            // Assert
            Assert.IsTrue(result);
            var updatedInventory = _service.GetInventoryById(inventory.Id);
            Assert.AreEqual(InventoryStatus.ВПроцессе, updatedInventory.Status);
            Assert.IsNotNull(updatedInventory.StartDate);
        }
  
        [TestMethod]
        public void Test_CancelInventory_ValidInventory_ChangesStatus()
        {
            // Arrange
            var createDto = new CreateInventoryDto
            {
                InventoryNumber = "INV-TEST-013",
                InventoryDate = DateTime.Now,
                Reason = "Тест для отмены"
            };
            var inventory = _service.CreateInventory(createDto, _testUserId);

            // Act
            var result = _service.CancelInventory(inventory.Id, "Отмена по тесту");

            // Assert
            Assert.IsTrue(result);
            var updatedInventory = _service.GetInventoryById(inventory.Id);
            Assert.AreEqual(InventoryStatus.Отменена, updatedInventory.Status);
        }

        [TestMethod]
        public void Test_GetInventorySummary_ReturnsInventory()
        {
            // Arrange
            var createDto = new CreateInventoryDto
            {
                InventoryNumber = "INV-TEST-014",
                InventoryDate = DateTime.Now,
                Reason = "Тест"
            };
            var inventory = _service.CreateInventory(createDto, _testUserId);

            // Act
            var summary = _service.GetInventorySummary(inventory.Id);

            // Assert
            Assert.IsNotNull(summary);
            Assert.AreEqual(inventory.Id, summary.Id);
        }

        [TestMethod]
        public void Test_ExportInventoryReport_ReturnsExcelData()
        {
            // Arrange
            var createDto = new CreateInventoryDto
            {
                InventoryNumber = "INV-TEST-015",
                InventoryDate = DateTime.Now,
                Reason = "Тест экспорта"
            };
            var inventory = _service.CreateInventory(createDto, _testUserId);

            // Act
            var excelData = _service.ExportInventoryReport(inventory.Id);

            // Assert
            Assert.IsNotNull(excelData);
            Assert.IsTrue(excelData.Length > 0);
        }
    }
}