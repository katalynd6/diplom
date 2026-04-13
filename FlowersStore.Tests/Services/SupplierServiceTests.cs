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
    public class SupplierServiceTests
    {
        // Тестовые репозитории
        public class TestSupplierRepository
        {
            public List<Supplier> Suppliers { get; set; }

            public TestSupplierRepository()
            {
                Suppliers = new List<Supplier>();
            }

            public List<Supplier> GetAll()
            {
                return Suppliers.Where(s => !s.IsDeleted).ToList();
            }

            public Supplier GetById(int id)
            {
                return Suppliers.FirstOrDefault(s => s.Id == id && !s.IsDeleted);
            }

            public Supplier GetByName(string name)
            {
                return Suppliers.FirstOrDefault(s => s.Name == name && !s.IsDeleted);
            }

            public Supplier GetByInn(string inn)
            {
                return Suppliers.FirstOrDefault(s => s.Inn == inn && !s.IsDeleted);
            }

            public List<Supplier> GetActiveSuppliers()
            {
                return Suppliers.Where(s => s.IsActive && !s.IsDeleted).ToList();
            }

            public List<Supplier> Search(string searchTerm)
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                    return Suppliers.Where(s => !s.IsDeleted).ToList();

                searchTerm = searchTerm.ToLower();
                return Suppliers.Where(s => !s.IsDeleted && (
                    s.Name.ToLower().Contains(searchTerm) ||
                    s.ContactPerson.ToLower().Contains(searchTerm) ||
                    s.Email.ToLower().Contains(searchTerm) ||
                    (s.Inn != null && s.Inn.Contains(searchTerm))
                )).ToList();
            }

            public void Add(Supplier supplier)
            {
                supplier.Id = Suppliers.Count + 1;
                supplier.CreatedAt = DateTime.Now;
                Suppliers.Add(supplier);
            }

            public void Update(Supplier supplier)
            {
                var existing = Suppliers.FirstOrDefault(s => s.Id == supplier.Id);
                if (existing != null)
                {
                    existing.Name = supplier.Name;
                    existing.ContactPerson = supplier.ContactPerson;
                    existing.Phone = supplier.Phone;
                    existing.Email = supplier.Email;
                    existing.Address = supplier.Address;
                    existing.Inn = supplier.Inn;
                    existing.Kpp = supplier.Kpp;
                    existing.BankDetails = supplier.BankDetails;
                    existing.PaymentDelayDays = supplier.PaymentDelayDays;
                    existing.DeliveryTerms = supplier.DeliveryTerms;
                    existing.MinOrderAmount = supplier.MinOrderAmount;
                    existing.Discount = supplier.Discount;
                    existing.Rating = supplier.Rating;
                    existing.Notes = supplier.Notes;
                    existing.IsActive = supplier.IsActive;
                    existing.UpdatedAt = DateTime.Now;
                }
            }

            public void Delete(int id)
            {
                var supplier = GetById(id);
                if (supplier != null)
                {
                    supplier.IsDeleted = true;
                }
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

            public List<Product> Find(Func<Product, bool> predicate)
            {
                return Products.Where(p => !p.IsDeleted && predicate(p)).ToList();
            }

            public List<Product> GetAll()
            {
                return Products.Where(p => !p.IsDeleted).ToList();
            }
        }

        public class TestSupplyRepository
        {
            public List<Supply> Supplies { get; set; }

            public TestSupplyRepository()
            {
                Supplies = new List<Supply>();
            }

            public List<Supply> GetAll()
            {
                return Supplies.Where(s => !s.IsDeleted).ToList();
            }

            public List<Supply> GetBySupplier(int supplierId)
            {
                return Supplies.Where(s => s.SupplierId == supplierId && !s.IsDeleted).ToList();
            }
        }

        // Тестовый сервис
        public class TestSupplierService
        {
            private TestSupplierRepository _supplierRepository;
            private TestProductRepository _productRepository;
            private TestSupplyRepository _supplyRepository;

            public TestSupplierService(
                TestSupplierRepository supplierRepository,
                TestProductRepository productRepository,
                TestSupplyRepository supplyRepository)
            {
                _supplierRepository = supplierRepository;
                _productRepository = productRepository;
                _supplyRepository = supplyRepository;
            }

            public List<SupplierDto> GetAllSuppliers()
            {
                return _supplierRepository.GetAll().Select(s => MapToDto(s)).OrderBy(s => s.Name).ToList();
            }

            public SupplierDto GetSupplierById(int id)
            {
                var supplier = _supplierRepository.GetById(id);
                return supplier != null ? MapToDto(supplier) : null;
            }

            public SupplierDto GetSupplierByName(string name)
            {
                var supplier = _supplierRepository.GetByName(name);
                return supplier != null ? MapToDto(supplier) : null;
            }

            public SupplierDto GetSupplierByInn(string inn)
            {
                var supplier = _supplierRepository.GetByInn(inn);
                return supplier != null ? MapToDto(supplier) : null;
            }

            public bool AddSupplier(CreateSupplierDto dto)
            {
                if (!string.IsNullOrEmpty(dto.Inn) && _supplierRepository.GetByInn(dto.Inn) != null)
                    throw new Exception("Поставщик с таким ИНН уже существует");

                var supplier = new Supplier
                {
                    Name = dto.Name,
                    ContactPerson = dto.ContactPerson,
                    Phone = dto.Phone,
                    Email = dto.Email,
                    Address = dto.Address,
                    Inn = dto.Inn,
                    Kpp = dto.Kpp,
                    BankDetails = dto.BankDetails,
                    PaymentDelayDays = dto.PaymentDelayDays,
                    DeliveryTerms = dto.DeliveryTerms,
                    MinOrderAmount = dto.MinOrderAmount,
                    Discount = dto.Discount,
                    Rating = dto.Rating,
                    Notes = dto.Notes,
                    IsActive = dto.IsActive,
                    CreatedAt = DateTime.Now
                };

                _supplierRepository.Add(supplier);
                return _supplierRepository.SaveChanges() > 0;
            }

            public bool UpdateSupplier(UpdateSupplierDto dto)
            {
                var supplier = _supplierRepository.GetById(dto.Id);
                if (supplier == null)
                    throw new Exception("Поставщик не найден");

                if (!string.IsNullOrEmpty(dto.Inn) &&
                    supplier.Inn != dto.Inn &&
                    _supplierRepository.GetByInn(dto.Inn) != null)
                    throw new Exception("Поставщик с таким ИНН уже существует");

                supplier.Name = dto.Name;
                supplier.ContactPerson = dto.ContactPerson;
                supplier.Phone = dto.Phone;
                supplier.Email = dto.Email;
                supplier.Address = dto.Address;
                supplier.Inn = dto.Inn;
                supplier.Kpp = dto.Kpp;
                supplier.BankDetails = dto.BankDetails;
                supplier.PaymentDelayDays = dto.PaymentDelayDays;
                supplier.DeliveryTerms = dto.DeliveryTerms;
                supplier.MinOrderAmount = dto.MinOrderAmount;
                supplier.Discount = dto.Discount;
                supplier.Rating = dto.Rating;
                supplier.Notes = dto.Notes;
                supplier.IsActive = dto.IsActive;
                supplier.UpdatedAt = DateTime.Now;

                _supplierRepository.Update(supplier);
                return _supplierRepository.SaveChanges() > 0;
            }

            public bool DeleteSupplier(int id)
            {
                var supplier = _supplierRepository.GetById(id);
                if (supplier == null)
                    throw new Exception("Поставщик не найден");

                var products = _productRepository.Find(p => p.SupplierId == id);
                if (products.Any())
                    throw new Exception("Нельзя удалить поставщика, у которого есть товары");

                _supplierRepository.Delete(id);
                return _supplierRepository.SaveChanges() > 0;
            }

            public List<SupplierDto> SearchSuppliers(string searchTerm)
            {
                var suppliers = _supplierRepository.Search(searchTerm);
                return suppliers.Select(s => MapToDto(s)).ToList();
            }

            public List<SupplierDto> GetActiveSuppliers()
            {
                var suppliers = _supplierRepository.GetActiveSuppliers();
                return suppliers.Select(s => MapToDto(s)).ToList();
            }

            public List<SupplierBriefDto> GetSuppliersBrief()
            {
                return _supplierRepository.GetAll().Select(s => new SupplierBriefDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    ContactPerson = s.ContactPerson,
                    Phone = s.Phone,
                    Rating = s.Rating,
                    IsActive = s.IsActive
                }).OrderBy(s => s.Name).ToList();
            }

            public Dictionary<int, int> GetProductsCountBySupplier()
            {
                return _productRepository.GetAll()
                    .Where(p => p.SupplierId > 0)
                    .GroupBy(p => p.SupplierId)
                    .ToDictionary(g => g.Key, g => g.Count());
            }

            public Dictionary<int, decimal> GetTotalSuppliedBySupplier()
            {
                return _supplyRepository.GetAll()
                    .Where(s => s.Status == SupplyStatus.Получена)
                    .GroupBy(s => s.SupplierId)
                    .ToDictionary(g => g.Key, g => g.Sum(s => s.TotalAmount));
            }

            public bool InnExists(string inn, int? excludeId = null)
            {
                if (string.IsNullOrEmpty(inn))
                    return false;

                var supplier = _supplierRepository.GetByInn(inn);
                if (supplier == null)
                    return false;

                if (excludeId.HasValue && supplier.Id == excludeId.Value)
                    return false;

                return true;
            }

            private SupplierDto MapToDto(Supplier supplier)
            {
                var productsCount = _productRepository.Find(p => p.SupplierId == supplier.Id).Count();
                var supplies = _supplyRepository.GetBySupplier(supplier.Id);
                var suppliesCount = supplies.Count;
                var totalSupplied = supplies.Where(s => s.Status == SupplyStatus.Получена).Sum(s => s.TotalAmount);

                return new SupplierDto
                {
                    Id = supplier.Id,
                    Name = supplier.Name,
                    ContactPerson = supplier.ContactPerson,
                    Phone = supplier.Phone,
                    Email = supplier.Email,
                    Address = supplier.Address,
                    Inn = supplier.Inn,
                    Kpp = supplier.Kpp,
                    BankDetails = supplier.BankDetails,
                    PaymentDelayDays = supplier.PaymentDelayDays,
                    DeliveryTerms = supplier.DeliveryTerms,
                    MinOrderAmount = supplier.MinOrderAmount,
                    Discount = supplier.Discount,
                    Rating = supplier.Rating,
                    Notes = supplier.Notes,
                    IsActive = supplier.IsActive,
                    CreatedAt = supplier.CreatedAt,
                    ProductsCount = productsCount,
                    SuppliesCount = suppliesCount,
                    TotalSupplied = totalSupplied
                };
            }
        }

        private TestSupplierRepository _supplierRepository;
        private TestProductRepository _productRepository;
        private TestSupplyRepository _supplyRepository;
        private TestSupplierService _service;

        [TestInitialize]
        public void Setup()
        {
            _supplierRepository = new TestSupplierRepository();
            _productRepository = new TestProductRepository();
            _supplyRepository = new TestSupplyRepository();
            _service = new TestSupplierService(_supplierRepository, _productRepository, _supplyRepository);

            // Поставщик 1
            _supplierRepository.Suppliers.Add(new Supplier
            {
                Id = 1,
                Name = "ООО Цветочный Рай",
                ContactPerson = "Иванов Иван",
                Phone = "+7 (495) 123-45-67",
                Email = "info@flowerparadise.ru",
                Address = "г. Москва, ул. Цветочная, 1",
                Inn = "7701234567",
                Kpp = "770101001",
                IsActive = true,
                Rating = 5,
                CreatedAt = DateTime.Now
            });

            // Поставщик 2
            _supplierRepository.Suppliers.Add(new Supplier
            {
                Id = 2,
                Name = "ИП Васильева А.А.",
                ContactPerson = "Васильева Анна",
                Phone = "+7 (916) 789-45-12",
                Email = "vasilyeva@flowers.ru",
                Address = "г. Москва, ул. Садовая, 10",
                Inn = "1234567890",
                Kpp = "123456789",
                IsActive = true,
                Rating = 4,
                CreatedAt = DateTime.Now
            });

            // Поставщик 3
            _supplierRepository.Suppliers.Add(new Supplier
            {
                Id = 3,
                Name = "ООО Цветочный Мир",
                ContactPerson = "Петров Петр",
                Phone = "+7 (495) 987-65-43",
                Email = "sales@flowermir.ru",
                Address = "г. Москва, ул. Луговая, 5",
                Inn = "7709876543",
                Kpp = "770102002",
                IsActive = false,
                Rating = 3,
                CreatedAt = DateTime.Now
            });

            // Поставщик 4 (удаленный)
            _supplierRepository.Suppliers.Add(new Supplier
            {
                Id = 4,
                Name = "Удаленный поставщик",
                ContactPerson = "Тест Тест",
                Phone = "+7 (999) 111-22-33",
                Email = "deleted@test.ru",
                Inn = "1111111111",
                IsActive = true,
                Rating = 2,
                IsDeleted = true,
                CreatedAt = DateTime.Now
            });

            // Добавляем товары для поставщика 1
            _productRepository.Products.Add(new Product
            {
                Id = 1,
                Name = "Розы",
                SupplierId = 1,
                IsDeleted = false
            });
            _productRepository.Products.Add(new Product
            {
                Id = 2,
                Name = "Тюльпаны",
                SupplierId = 1,
                IsDeleted = false
            });

            // Добавляем поставки для поставщика 1
            _supplyRepository.Supplies.Add(new Supply
            {
                Id = 1,
                SupplierId = 1,
                Status = SupplyStatus.Получена,
                TotalAmount = 50000,
                IsDeleted = false
            });
            _supplyRepository.Supplies.Add(new Supply
            {
                Id = 2,
                SupplierId = 1,
                Status = SupplyStatus.Получена,
                TotalAmount = 30000,
                IsDeleted = false
            });
        }

        [TestMethod]
        public void Test_GetAllSuppliers_ReturnsSuppliers()
        {
            // Act
            var suppliers = _service.GetAllSuppliers();

            // Assert
            Assert.IsNotNull(suppliers);
            Assert.AreEqual(3, suppliers.Count());
        }

        [TestMethod]
        public void Test_GetSupplierById_ExistingId_ReturnsSupplier()
        {
            // Act
            var supplier = _service.GetSupplierById(1);

            // Assert
            Assert.IsNotNull(supplier);
            Assert.AreEqual(1, supplier.Id);
            Assert.AreEqual("ООО Цветочный Рай", supplier.Name);
        }

        [TestMethod]
        public void Test_GetSupplierById_NonExistingId_ReturnsNull()
        {
            // Act
            var supplier = _service.GetSupplierById(999);

            // Assert
            Assert.IsNull(supplier);
        }

        [TestMethod]
        public void Test_GetSupplierByName_ExistingName_ReturnsSupplier()
        {
            // Act
            var supplier = _service.GetSupplierByName("ООО Цветочный Рай");

            // Assert
            Assert.IsNotNull(supplier);
            Assert.AreEqual("ООО Цветочный Рай", supplier.Name);
        }

        [TestMethod]
        public void Test_GetSupplierByName_NonExistingName_ReturnsNull()
        {
            // Act
            var supplier = _service.GetSupplierByName("Несуществующий поставщик");

            // Assert
            Assert.IsNull(supplier);
        }

        [TestMethod]
        public void Test_GetSupplierByInn_ExistingInn_ReturnsSupplier()
        {
            // Act
            var supplier = _service.GetSupplierByInn("7701234567");

            // Assert
            Assert.IsNotNull(supplier);
            Assert.AreEqual("ООО Цветочный Рай", supplier.Name);
        }

        [TestMethod]
        public void Test_GetSupplierByInn_NonExistingInn_ReturnsNull()
        {
            // Act
            var supplier = _service.GetSupplierByInn("0000000000");

            // Assert
            Assert.IsNull(supplier);
        }

        [TestMethod]
        public void Test_AddSupplier_ValidSupplier_AddsSuccessfully()
        {
            // Arrange
            var count = _service.GetAllSuppliers().Count;
            var createDto = new CreateSupplierDto
            {
                Name = "Новый тестовый поставщик",
                ContactPerson = "Тестовый Контакт",
                Phone = "+7 (999) 111-22-33",
                Email = "new@supplier.com",
                Address = "г. Москва, ул. Тестовая",
                Inn = "7777777777",
                IsActive = true,
                Rating = 5
            };

            // Act
            var result = _service.AddSupplier(createDto);

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(count + 1, _service.GetAllSuppliers().Count());
            var supplier = _service.GetSupplierByName("Новый тестовый поставщик");
            Assert.IsNotNull(supplier);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void Test_AddSupplier_DuplicateInn_ThrowsException()
        {
            // Arrange
            var createDto = new CreateSupplierDto
            {
                Name = "Дубликат по ИНН",
                ContactPerson = "Тестовый Контакт",
                Phone = "+7 (999) 111-22-33",
                Email = "duplicate@supplier.com",
                Inn = "7701234567",
                IsActive = true,
                Rating = 5
            };

            // Act
            _service.AddSupplier(createDto);
        }

        [TestMethod]
        public void Test_UpdateSupplier_ValidSupplier_UpdatesSuccessfully()
        {
            // Arrange
            var supplier = _service.GetSupplierByName("ООО Цветочный Рай");
            var newName = "ООО Цветочный Рай (Обновлено)";

            var updateDto = new UpdateSupplierDto
            {
                Id = supplier.Id,
                Name = newName,
                ContactPerson = supplier.ContactPerson,
                Phone = supplier.Phone,
                Email = supplier.Email,
                Address = supplier.Address,
                Inn = supplier.Inn,
                Kpp = supplier.Kpp,
                IsActive = supplier.IsActive,
                Rating = supplier.Rating
            };

            // Act
            var result = _service.UpdateSupplier(updateDto);

            // Assert
            Assert.IsTrue(result);
            var updatedSupplier = _service.GetSupplierById(supplier.Id);
            Assert.AreEqual(newName, updatedSupplier.Name);
        }

        [TestMethod]
        public void Test_DeleteSupplier_ExistingSupplier_DeletesSuccessfully()
        {
            // Arrange
            var supplier = _service.GetSupplierByName("ИП Васильева А.А.");
            Assert.IsNotNull(supplier);

            // Act
            var result = _service.DeleteSupplier(supplier.Id);

            // Assert
            Assert.IsTrue(result);
            var deletedSupplier = _service.GetSupplierById(supplier.Id);
            Assert.IsNull(deletedSupplier);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void Test_DeleteSupplier_WithProducts_ThrowsException()
        {
            // Arrange
            var supplier = _service.GetSupplierByName("ООО Цветочный Рай");
            Assert.IsNotNull(supplier);

            // Act
            _service.DeleteSupplier(supplier.Id);
        }

        [TestMethod]
        public void Test_GetActiveSuppliers_ReturnsOnlyActive()
        {
            // Act
            var activeSuppliers = _service.GetActiveSuppliers();

            // Assert
            Assert.IsNotNull(activeSuppliers);
            Assert.AreEqual(2, activeSuppliers.Count);
            Assert.IsTrue(activeSuppliers.All(s => s.IsActive));
            Assert.IsFalse(activeSuppliers.Any(s => s.Name == "ООО Цветочный Мир"));
        }

        [TestMethod]
        public void Test_GetSuppliersBrief_ReturnsBriefInfo()
        {
            // Act
            var briefSuppliers = _service.GetSuppliersBrief();

            // Assert
            Assert.IsNotNull(briefSuppliers);
            Assert.AreEqual(3, briefSuppliers.Count());
            Assert.IsTrue(briefSuppliers.All(s => !string.IsNullOrEmpty(s.Name)));
            Assert.IsTrue(briefSuppliers.All(s => s.Id > 0));
        }

        [TestMethod]
        public void Test_SearchSuppliers_WithSearchTerm_ReturnsMatching()
        {
            // Act
            var results = _service.SearchSuppliers("цветочный");

            // Assert
            Assert.IsNotNull(results);
            Assert.AreEqual(2, results.Count);
            Assert.IsTrue(results.Any(s => s.Name.Contains("Цветочный")));
        }

        [TestMethod]
        public void Test_SearchSuppliers_WithEmptyTerm_ReturnsAll()
        {
            // Act
            var results = _service.SearchSuppliers("");

            // Assert
            Assert.IsNotNull(results);
            Assert.AreEqual(3, results.Count);
        }

        [TestMethod]
        public void Test_GetProductsCountBySupplier_ReturnsDictionary()
        {
            // Act
            var counts = _service.GetProductsCountBySupplier();

            // Assert
            Assert.IsNotNull(counts);
            Assert.AreEqual(1, counts.Count);
            Assert.IsTrue(counts.ContainsKey(1));
            Assert.AreEqual(2, counts[1]);
        }

        [TestMethod]
        public void Test_GetTotalSuppliedBySupplier_ReturnsDictionary()
        {
            // Act
            var totals = _service.GetTotalSuppliedBySupplier();

            // Assert
            Assert.IsNotNull(totals);
            Assert.AreEqual(1, totals.Count);
            Assert.IsTrue(totals.ContainsKey(1));
            Assert.AreEqual(80000, totals[1]);
        }

        [TestMethod]
        public void Test_InnExists_ExistingInn_ReturnsTrue()
        {
            // Act
            var exists = _service.InnExists("7701234567");

            // Assert
            Assert.IsTrue(exists);
        }

        [TestMethod]
        public void Test_InnExists_NonExistingInn_ReturnsFalse()
        {
            // Act
            var exists = _service.InnExists("0000000000");

            // Assert
            Assert.IsFalse(exists);
        }

        [TestMethod]
        public void Test_InnExists_WithExcludeId_ReturnsFalse()
        {
            // Arrange
            var supplier = _service.GetSupplierByName("ООО Цветочный Рай");

            // Act
            var exists = _service.InnExists(supplier.Inn, supplier.Id);

            // Assert
            Assert.IsFalse(exists);
        }

        [TestMethod]
        public void Test_InnExists_EmptyInn_ReturnsFalse()
        {
            // Act
            var exists = _service.InnExists("");

            // Assert
            Assert.IsFalse(exists);
        }
    }
}