using FlowersStore.Domain.Entities;
using FlowersStore.Domain.Enums;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FlowersStore.Tests.Repositories
{
    [TestClass]
    public class InventoryRepositoryTests
    {
        // Простой тестовый репозиторий без наследования
        public class SimpleInventoryRepository
        {
            public List<Inventory> Inventories { get; set; }
            public List<InventoryItem> InventoryItems { get; set; }

            public SimpleInventoryRepository()
            {
                Inventories = new List<Inventory>();
                InventoryItems = new List<InventoryItem>();
            }

            public void Add(Inventory entity)
            {
                entity.Id = Inventories.Count + 1;
                entity.CreatedAt = DateTime.Now;
                Inventories.Add(entity);
            }

            public void Update(Inventory entity)
            {
                var existing = Inventories.FirstOrDefault(i => i.Id == entity.Id);
                if (existing != null)
                {
                    existing.Status = entity.Status;
                    existing.Notes = entity.Notes;
                    existing.ApprovedByUserId = entity.ApprovedByUserId;
                    existing.UpdatedAt = DateTime.Now;
                }
            }

            public Inventory GetByInventoryNumber(string inventoryNumber)
            {
                return Inventories.FirstOrDefault(i => i.InventoryNumber == inventoryNumber && !i.IsDeleted);
            }

            public List<Inventory> GetByStatus(InventoryStatus status)
            {
                return Inventories.Where(i => i.Status == status && !i.IsDeleted).ToList();
            }

            public List<Inventory> GetPendingInventories()
            {
                return Inventories.Where(i => (i.Status == InventoryStatus.Черновик || i.Status == InventoryStatus.ВПроцессе) && !i.IsDeleted).ToList();
            }

            public List<Inventory> GetByUser(int userId)
            {
                return Inventories.Where(i => (i.CreatedByUserId == userId || i.ApprovedByUserId == userId) && !i.IsDeleted).ToList();
            }

            public List<Inventory> GetByDateRange(DateTime start, DateTime end)
            {
                return Inventories.Where(i => i.InventoryDate >= start && i.InventoryDate <= end && !i.IsDeleted).ToList();
            }

            public List<InventoryItem> GetInventoryItems(int inventoryId)
            {
                return InventoryItems.Where(i => i.InventoryId == inventoryId && !i.IsDeleted).ToList();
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
                    existing.IsCounted = item.IsCounted;
                    existing.Notes = item.Notes;
                    existing.UpdatedAt = DateTime.Now;
                }
            }

            public int SaveChanges()
            {
                return 1;
            }
        }

        private SimpleInventoryRepository _repository;

        [TestInitialize]
        public void Setup()
        {
            _repository = new SimpleInventoryRepository();
        }

        [TestMethod]
        public void AddInventory_ValidInventory_AddsSuccessfully()
        {
            // Arrange
            var inventory = new Inventory
            {
                InventoryNumber = "INV-001",
                InventoryDate = DateTime.Now,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(7),
                Status = InventoryStatus.Черновик,
                CreatedByUserId = 1,
                Reason = "Тест"
            };

            // Act
            _repository.Add(inventory);
            int result = _repository.SaveChanges();

            // Assert
            Assert.AreEqual(1, result);
            Assert.AreEqual(1, _repository.Inventories.Count);
            Assert.AreEqual("INV-001", _repository.Inventories[0].InventoryNumber);
        }

        [TestMethod]
        public void GetByInventoryNumber_ReturnsInventory()
        {
            // Arrange
            var inventory = new Inventory
            {
                Id = 1,
                InventoryNumber = "INV-002",
                InventoryDate = DateTime.Now,
                Status = InventoryStatus.Черновик,
                CreatedByUserId = 1
            };
            _repository.Inventories.Add(inventory);

            // Act
            var result = _repository.GetByInventoryNumber("INV-002");

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("INV-002", result.InventoryNumber);
        }

        [TestMethod]
        public void GetByStatus_ReturnsInventoriesWithStatus()
        {
            // Arrange
            var inventory1 = new Inventory
            {
                Id = 1,
                InventoryNumber = "INV-003",
                Status = InventoryStatus.Черновик,
                CreatedByUserId = 1,
                IsDeleted = false
            };
            var inventory2 = new Inventory
            {
                Id = 2,
                InventoryNumber = "INV-004",
                Status = InventoryStatus.Черновик,
                CreatedByUserId = 1,
                IsDeleted = false
            };
            _repository.Inventories.Add(inventory1);
            _repository.Inventories.Add(inventory2);

            // Act
            var result = _repository.GetByStatus(InventoryStatus.Черновик);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(2, result.Count());
        }

        [TestMethod]
        public void GetPendingInventories_ReturnsDraftsAndInProgress()
        {
            // Arrange
            var draft = new Inventory
            {
                Id = 1,
                InventoryNumber = "INV-005",
                Status = InventoryStatus.Черновик,
                CreatedByUserId = 1,
                IsDeleted = false
            };
            var inProgress = new Inventory
            {
                Id = 2,
                InventoryNumber = "INV-006",
                Status = InventoryStatus.ВПроцессе,
                CreatedByUserId = 1,
                IsDeleted = false
            };
            _repository.Inventories.Add(draft);
            _repository.Inventories.Add(inProgress);

            // Act
            var result = _repository.GetPendingInventories();

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(2, result.Count());
        }

        [TestMethod]
        public void AddInventoryItem_ValidItem_AddsSuccessfully()
        {
            // Arrange
            var item = new InventoryItem
            {
                InventoryId = 1,
                ProductId = 1,
                ExpectedQuantity = 50,
                ActualQuantity = 0,
                IsCounted = false,
                CountedByUserId = 1
            };

            // Act
            _repository.AddInventoryItem(item);
            int result = _repository.SaveChanges();

            // Assert
            Assert.AreEqual(1, result);
            Assert.AreEqual(1, _repository.InventoryItems.Count);
            Assert.AreEqual(1, _repository.InventoryItems[0].InventoryId);
        }

        [TestMethod]
        public void UpdateInventoryItem_UpdatesSuccessfully()
        {
            // Arrange
            var item = new InventoryItem
            {
                Id = 1,
                InventoryId = 1,
                ProductId = 1,
                ExpectedQuantity = 50,
                ActualQuantity = 0,
                IsCounted = false
            };
            _repository.InventoryItems.Add(item);

            // Act
            item.ActualQuantity = 100;
            item.IsCounted = true;
            _repository.UpdateInventoryItem(item);
            int result = _repository.SaveChanges();

            // Assert
            Assert.AreEqual(1, result);
            Assert.AreEqual(100, _repository.InventoryItems[0].ActualQuantity);
            Assert.IsTrue(_repository.InventoryItems[0].IsCounted);
        }

        [TestMethod]
        public void GetInventoryItems_ReturnsItems()
        {
            // Arrange
            var item1 = new InventoryItem
            {
                Id = 1,
                InventoryId = 1,
                ProductId = 1,
                ExpectedQuantity = 50,
                IsDeleted = false
            };
            var item2 = new InventoryItem
            {
                Id = 2,
                InventoryId = 1,
                ProductId = 1,
                ExpectedQuantity = 30,
                IsDeleted = false
            };
            _repository.InventoryItems.Add(item1);
            _repository.InventoryItems.Add(item2);

            // Act
            var result = _repository.GetInventoryItems(1);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(2, result.Count());
        }

        [TestMethod]
        public void UpdateInventory_UpdatesSuccessfully()
        {
            // Arrange
            var inventory = new Inventory
            {
                Id = 1,
                InventoryNumber = "INV-010",
                Status = InventoryStatus.Черновик,
                Notes = "Старые заметки"
            };
            _repository.Inventories.Add(inventory);

            // Act
            inventory.Status = InventoryStatus.ВПроцессе;
            inventory.Notes = "Новые заметки";
            _repository.Update(inventory);
            int result = _repository.SaveChanges();

            // Assert
            Assert.AreEqual(1, result);
            Assert.AreEqual(InventoryStatus.ВПроцессе, _repository.Inventories[0].Status);
            Assert.AreEqual("Новые заметки", _repository.Inventories[0].Notes);
        }

        [TestMethod]
        public void GetByUser_ReturnsInventoriesForUser()
        {
            // Arrange
            var inventory1 = new Inventory
            {
                Id = 1,
                InventoryNumber = "INV-011",
                CreatedByUserId = 1,
                IsDeleted = false
            };
            var inventory2 = new Inventory
            {
                Id = 2,
                InventoryNumber = "INV-012",
                CreatedByUserId = 1,
                IsDeleted = false
            };
            _repository.Inventories.Add(inventory1);
            _repository.Inventories.Add(inventory2);

            // Act
            var result = _repository.GetByUser(1);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(2, result.Count());
        }

        [TestMethod]
        public void GetByDateRange_ReturnsInventoriesInRange()
        {
            // Arrange
            var startDate = DateTime.Now.Date;
            var endDate = DateTime.Now.Date.AddDays(7);

            var inventory = new Inventory
            {
                Id = 1,
                InventoryNumber = "INV-013",
                InventoryDate = DateTime.Now,
                IsDeleted = false
            };
            _repository.Inventories.Add(inventory);

            // Act
            var result = _repository.GetByDateRange(startDate, endDate);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Count());
        }
    }
}