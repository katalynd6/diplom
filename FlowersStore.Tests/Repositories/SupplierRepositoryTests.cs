using FlowersStore.Domain.Entities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FlowersStore.Tests.Repositories
{
    [TestClass]
    public class SupplierRepositoryTests
    {
        // Простой тестовый репозиторий
        public class SimpleSupplierRepository
        {
            public List<Supplier> Suppliers { get; set; }

            public SimpleSupplierRepository()
            {
                Suppliers = new List<Supplier>();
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
                    existing.IsActive = supplier.IsActive;
                    existing.Rating = supplier.Rating;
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

            public List<Supplier> GetTopSuppliers(int count = 10)
            {
                return Suppliers.Where(s => !s.IsDeleted)
                    .OrderByDescending(s => s.Rating)
                    .Take(count)
                    .ToList();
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

            public List<Supplier> GetAll()
            {
                return Suppliers.Where(s => !s.IsDeleted).ToList();
            }

            public int SaveChanges()
            {
                return 1;
            }
        }

        private SimpleSupplierRepository _repository;

        [TestInitialize]
        public void Setup()
        {
            _repository = new SimpleSupplierRepository();

            // Поставщик 1
            _repository.Add(new Supplier
            {
                Id = 1,
                Name = "ООО Цветочный Рай",
                ContactPerson = "Иванов Иван",
                Phone = "+7 (495) 123-45-67",
                Email = "info@flowerparadise.ru",
                Inn = "7701234567",
                Kpp = "770101001",
                IsActive = true,
                Rating = 5,
                CreatedAt = DateTime.Now
            });

            // Поставщик 2
            _repository.Add(new Supplier
            {
                Id = 2,
                Name = "ИП Васильева А.А.",
                ContactPerson = "Васильева Анна",
                Phone = "+7 (916) 789-45-12",
                Email = "vasilyeva@flowers.ru",
                Inn = "1234567890",
                Kpp = "123456789",
                IsActive = true,
                Rating = 4,
                CreatedAt = DateTime.Now
            });

            // Поставщик 3
            _repository.Add(new Supplier
            {
                Id = 3,
                Name = "ООО Цветочный Мир",
                ContactPerson = "Петров Петр",
                Phone = "+7 (495) 987-65-43",
                Email = "sales@flowermir.ru",
                Inn = "7709876543",
                Kpp = "770102002",
                IsActive = false,
                Rating = 3,
                CreatedAt = DateTime.Now
            });

            // Поставщик 4 (удаленный)
            _repository.Add(new Supplier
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
        }

        [TestMethod]
        public void Test_GetById_ExistingId_ReturnsSupplier()
        {
            // Act
            var supplier = _repository.GetById(1);

            // Assert
            Assert.IsNotNull(supplier);
            Assert.AreEqual(1, supplier.Id);
            Assert.AreEqual("ООО Цветочный Рай", supplier.Name);
        }

        [TestMethod]
        public void Test_GetById_NonExistingId_ReturnsNull()
        {
            // Act
            var supplier = _repository.GetById(999);

            // Assert
            Assert.IsNull(supplier);
        }

        [TestMethod]
        public void Test_GetByName_ExistingName_ReturnsSupplier()
        {
            // Act
            var supplier = _repository.GetByName("ООО Цветочный Рай");

            // Assert
            Assert.IsNotNull(supplier);
            Assert.AreEqual("ООО Цветочный Рай", supplier.Name);
        }

        [TestMethod]
        public void Test_GetByName_NonExistingName_ReturnsNull()
        {
            // Act
            var supplier = _repository.GetByName("Несуществующий поставщик");

            // Assert
            Assert.IsNull(supplier);
        }

        [TestMethod]
        public void Test_GetByInn_ExistingInn_ReturnsSupplier()
        {
            // Act
            var supplier = _repository.GetByInn("7701234567");

            // Assert
            Assert.IsNotNull(supplier);
            Assert.AreEqual("7701234567", supplier.Inn);
            Assert.AreEqual("ООО Цветочный Рай", supplier.Name);
        }

        [TestMethod]
        public void Test_GetByInn_NonExistingInn_ReturnsNull()
        {
            // Act
            var supplier = _repository.GetByInn("9999999999");

            // Assert
            Assert.IsNull(supplier);
        }

        [TestMethod]
        public void Test_GetActiveSuppliers_ReturnsOnlyActive()
        {
            // Act
            var activeSuppliers = _repository.GetActiveSuppliers();

            // Assert
            Assert.IsNotNull(activeSuppliers);
            Assert.AreEqual(2, activeSuppliers.Count);
            Assert.IsTrue(activeSuppliers.All(s => s.IsActive));
            Assert.IsFalse(activeSuppliers.Any(s => s.Name == "ООО Цветочный Мир"));
        }

        [TestMethod]
        public void Test_GetTopSuppliers_ReturnsTopRated()
        {
            // Act
            var topSuppliers = _repository.GetTopSuppliers(2);

            // Assert
            Assert.IsNotNull(topSuppliers);
            Assert.AreEqual(2, topSuppliers.Count());
            Assert.AreEqual(5, topSuppliers.First().Rating);
            Assert.AreEqual(4, topSuppliers.Last().Rating);
            Assert.IsTrue(topSuppliers.First().Rating >= topSuppliers.Last().Rating);
        }

        [TestMethod]
        public void Test_GetTopSuppliers_WithMoreCount_ReturnsAll()
        {
            // Act
            var topSuppliers = _repository.GetTopSuppliers(10);

            // Assert
            Assert.IsNotNull(topSuppliers);
            Assert.AreEqual(3, topSuppliers.Count()); // 3 активных не удаленных
        }

        [TestMethod]
        public void Test_Search_WithSearchTerm_ReturnsMatchingSuppliers()
        {
            // Act
            var results = _repository.Search("цветочный");

            // Assert
            Assert.IsNotNull(results);
            Assert.AreEqual(2, results.Count);
            Assert.IsTrue(results.Any(s => s.Name.Contains("Цветочный")));
        }

        [TestMethod]
        public void Test_Search_WithContactSearch_ReturnsMatchingSuppliers()
        {
            // Act
            var results = _repository.Search("Иванов");

            // Assert
            Assert.IsNotNull(results);
            Assert.AreEqual(1, results.Count);
            Assert.AreEqual("ООО Цветочный Рай", results[0].Name);
        }

        [TestMethod]
        public void Test_Search_WithEmailSearch_ReturnsMatchingSuppliers()
        {
            // Act
            var results = _repository.Search("flowerparadise");

            // Assert
            Assert.IsNotNull(results);
            Assert.AreEqual(1, results.Count);
            Assert.AreEqual("ООО Цветочный Рай", results[0].Name);
        }

        [TestMethod]
        public void Test_Search_WithEmptyTerm_ReturnsAll()
        {
            // Act
            var results = _repository.Search("");

            // Assert
            Assert.IsNotNull(results);
            Assert.AreEqual(3, results.Count); // 3 активных не удаленных
        }

        [TestMethod]
        public void Test_Search_WithNullTerm_ReturnsAll()
        {
            // Act
            var results = _repository.Search(null);

            // Assert
            Assert.IsNotNull(results);
            Assert.AreEqual(3, results.Count);
        }

        [TestMethod]
        public void Test_Search_WithNonExistingTerm_ReturnsEmpty()
        {
            // Act
            var results = _repository.Search("несуществующий");

            // Assert
            Assert.IsNotNull(results);
            Assert.AreEqual(0, results.Count);
        }

        [TestMethod]
        public void Test_AddSupplier_ValidSupplier_AddsSuccessfully()
        {
            // Arrange
            var count = _repository.GetAll().Count;
            var newSupplier = new Supplier
            {
                Name = "Новый тестовый поставщик",
                ContactPerson = "Тестовый Контакт",
                Phone = "+7 (999) 111-22-33",
                Email = "new@supplier.com",
                Inn = "7777777777",
                IsActive = true,
                Rating = 5
            };

            // Act
            _repository.Add(newSupplier);
            var result = _repository.SaveChanges();

            // Assert
            Assert.AreEqual(1, result);
            Assert.AreEqual(count + 1, _repository.GetAll().Count);
            var savedSupplier = _repository.GetByName("Новый тестовый поставщик");
            Assert.IsNotNull(savedSupplier);
            Assert.AreEqual("new@supplier.com", savedSupplier.Email);
        }

        [TestMethod]
        public void Test_UpdateSupplier_ValidSupplier_UpdatesSuccessfully()
        {
            // Arrange
            var supplier = _repository.GetByName("ООО Цветочный Рай");
            Assert.IsNotNull(supplier);

            var newName = "ООО Цветочный Рай (Обновлено)";
            var newContact = "Новый контакт";

            // Act
            supplier.Name = newName;
            supplier.ContactPerson = newContact;
            _repository.Update(supplier);
            var result = _repository.SaveChanges();

            // Assert
            Assert.AreEqual(1, result);
            var updatedSupplier = _repository.GetByName(newName);
            Assert.IsNotNull(updatedSupplier);
            Assert.AreEqual(newContact, updatedSupplier.ContactPerson);
        }

        [TestMethod]
        public void Test_DeleteSupplier_ExistingSupplier_SoftDeletesSuccessfully()
        {
            // Arrange
            var supplier = _repository.GetByName("ИП Васильева А.А.");
            Assert.IsNotNull(supplier);

            // Act
            _repository.Delete(supplier.Id);
            var result = _repository.SaveChanges();

            // Assert
            Assert.AreEqual(1, result);
            var deletedSupplier = _repository.GetByName("ИП Васильева А.А.");
            Assert.IsNull(deletedSupplier);
        }

        [TestMethod]
        public void Test_DeleteSupplier_NonExisting_DoesNothing()
        {
            // Act
            _repository.Delete(999);
            var result = _repository.SaveChanges();

            // Assert
            Assert.AreEqual(1, result);
            Assert.AreEqual(3, _repository.GetAll().Count);
        }

        [TestMethod]
        public void Test_GetAll_ReturnsAllSuppliers()
        {
            // Act
            var suppliers = _repository.GetAll();

            // Assert
            Assert.IsNotNull(suppliers);
            Assert.AreEqual(3, suppliers.Count()); // 3 активных не удаленных
        }

        [TestMethod]
        public void Test_GetAll_ExcludesDeleted()
        {
            // Act
            var suppliers = _repository.GetAll();

            // Assert
            Assert.IsNotNull(suppliers);
            Assert.IsFalse(suppliers.Any(s => s.Name == "Удаленный поставщик"));
        }
    }
}