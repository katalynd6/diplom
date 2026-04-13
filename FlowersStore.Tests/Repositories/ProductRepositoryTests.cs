using FlowersStore.Domain.Entities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FlowersStore.Tests.Repositories
{
    [TestClass]
    public class ProductRepositoryTests
    {
        private List<Product> _products;
        private SimpleProductRepository _repository;

        // Простой класс репозитория
        public class SimpleProductRepository
        {
            public List<Product> Products { get; set; }

            public SimpleProductRepository()
            {
                Products = new List<Product>();
            }

            public void Add(Product product)
            {
                product.Id = Products.Count + 1;
                Products.Add(product);
            }

            public Product GetByArticle(string article)
            {
                return Products.FirstOrDefault(p => p.Article == article && !p.IsDeleted);
            }

            public List<Product> GetByCategory(string category)
            {
                return Products.Where(p => p.Category == category && !p.IsDeleted).ToList();
            }

            public List<Product> GetLowStock()
            {
                return Products.Where(p => !p.IsDeleted && p.Quantity < p.MinQuantity).ToList();
            }

            public List<Product> Search(string searchTerm)
            {
                if (string.IsNullOrEmpty(searchTerm))
                    return Products.Where(p => !p.IsDeleted).ToList();

                return Products.Where(p => !p.IsDeleted &&
                    (p.Name.Contains(searchTerm) ||
                     p.Article.Contains(searchTerm))).ToList();
            }

            public bool ArticleExists(string article)
            {
                return Products.Any(p => p.Article == article && !p.IsDeleted);
            }

            public bool ArticleExists(string article, int excludeId)
            {
                return Products.Any(p => p.Article == article && p.Id != excludeId && !p.IsDeleted);
            }

            public void UpdateStock(int productId, int quantity)
            {
                var product = Products.FirstOrDefault(p => p.Id == productId);
                if (product != null)
                {
                    product.Quantity = quantity;
                }
            }

            public List<Product> GetExpiringSoon(int days)
            {
                var endDate = DateTime.Now.AddDays(days);
                return Products.Where(p => !p.IsDeleted &&
                    p.ExpiryDate.HasValue &&
                    p.ExpiryDate.Value <= endDate &&
                    p.ExpiryDate.Value > DateTime.Now).ToList();
            }

            public int SaveChanges()
            {
                return 1;
            }
        }

        [TestInitialize]
        public void Setup()
        {
            _repository = new SimpleProductRepository();

            // Товар 1
            _repository.Add(new Product
            {
                Id = 1,
                Article = "TEST001",
                Name = "Товар 1",
                Category = "Категория А",
                Quantity = 50,
                MinQuantity = 10,
                Price = 100,
                IsDeleted = false
            });

            // Товар 2
            _repository.Add(new Product
            {
                Id = 2,
                Article = "TEST002",
                Name = "Товар 2",
                Category = "Категория А",
                Quantity = 30,
                MinQuantity = 10,
                Price = 150,
                IsDeleted = false
            });

            // Товар 3 - низкий запас
            _repository.Add(new Product
            {
                Id = 3,
                Article = "TEST003",
                Name = "Товар 3",
                Category = "Категория А",
                Quantity = 5,
                MinQuantity = 10,
                Price = 200,
                IsDeleted = false
            });

            // Товар 4 - с истекающим сроком
            _repository.Add(new Product
            {
                Id = 4,
                Article = "TEST004",
                Name = "Товар 4",
                Category = "Категория Б",
                Quantity = 20,
                MinQuantity = 5,
                Price = 80,
                ExpiryDate = DateTime.Now.AddDays(3),
                IsDeleted = false
            });

            // Удаленный товар
            _repository.Add(new Product
            {
                Id = 5,
                Article = "DELETED",
                Name = "Удаленный",
                Category = "Категория А",
                Quantity = 10,
                MinQuantity = 5,
                Price = 50,
                IsDeleted = true
            });
        }

        [TestMethod]
        public void Test_GetByArticle_ReturnsProduct()
        {
            // Act
            var product = _repository.GetByArticle("TEST001");

            // Assert
            Assert.IsNotNull(product);
            Assert.AreEqual("TEST001", product.Article);
        }

        [TestMethod]
        public void Test_GetByArticle_NotFound_ReturnsNull()
        {
            // Act
            var product = _repository.GetByArticle("NOTEXIST");

            // Assert
            Assert.IsNull(product);
        }

        [TestMethod]
        public void Test_GetByCategory_ReturnsProducts()
        {
            // Act
            var products = _repository.GetByCategory("Категория А");

            // Assert
            Assert.IsNotNull(products);
            Assert.AreEqual(3, products.Count);
        }

        [TestMethod]
        public void Test_GetByCategory_Empty_ReturnsEmptyList()
        {
            // Act
            var products = _repository.GetByCategory("Нет такой");

            // Assert
            Assert.IsNotNull(products);
            Assert.AreEqual(0, products.Count);
        }

        [TestMethod]
        public void Test_GetLowStock_ReturnsProducts()
        {
            // Act
            var products = _repository.GetLowStock();

            // Assert
            Assert.IsNotNull(products);
            Assert.AreEqual(1, products.Count);
            Assert.AreEqual("TEST003", products[0].Article);
        }

        [TestMethod]
        public void Test_Search_ReturnsMatchingProducts()
        {
            // Act
            var products = _repository.Search("Товар");

            // Assert
            Assert.IsNotNull(products);
            Assert.AreEqual(4, products.Count);
        }

        [TestMethod]
        public void Test_Search_Empty_ReturnsAll()
        {
            // Act
            var products = _repository.Search("");

            // Assert
            Assert.IsNotNull(products);
            Assert.AreEqual(4, products.Count);
        }

        [TestMethod]
        public void Test_ArticleExists_ReturnsTrue()
        {
            // Act
            var exists = _repository.ArticleExists("TEST001");

            // Assert
            Assert.IsTrue(exists);
        }

        [TestMethod]
        public void Test_ArticleExists_ReturnsFalse()
        {
            // Act
            var exists = _repository.ArticleExists("NOTEXIST");

            // Assert
            Assert.IsFalse(exists);
        }

        [TestMethod]
        public void Test_ArticleExists_WithExclude_ReturnsFalse()
        {
            // Act
            var exists = _repository.ArticleExists("TEST001", 1);

            // Assert
            Assert.IsFalse(exists);
        }

        [TestMethod]
        public void Test_UpdateStock_UpdatesQuantity()
        {
            // Arrange
            var product = _repository.GetByArticle("TEST001");
            Assert.IsNotNull(product);

            // Act
            _repository.UpdateStock(product.Id, 75);
            _repository.SaveChanges();

            // Assert
            var updated = _repository.GetByArticle("TEST001");
            Assert.AreEqual(75, updated.Quantity);
        }

        [TestMethod]
        public void Test_UpdateStock_NotFound_DoesNothing()
        {
            // Act
            _repository.UpdateStock(999, 100);
            _repository.SaveChanges();

            // Assert
            var product = _repository.GetByArticle("TEST001");
            Assert.AreEqual(50, product.Quantity);
        }

        [TestMethod]
        public void Test_GetExpiringSoon_ReturnsProducts()
        {
            // Act
            var products = _repository.GetExpiringSoon(7);

            // Assert
            Assert.IsNotNull(products);
            Assert.AreEqual(1, products.Count);
            Assert.AreEqual("TEST004", products[0].Article);
        }

        [TestMethod]
        public void Test_GetExpiringSoon_NoProducts_ReturnsEmpty()
        {
            // Act
            var products = _repository.GetExpiringSoon(1);

            // Assert
            Assert.IsNotNull(products);
            Assert.AreEqual(0, products.Count);
        }

        [TestMethod]
        public void Test_AddProduct_AddsSuccessfully()
        {
            // Arrange
            var count = _repository.Products.Count;
            var newProduct = new Product
            {
                Article = "NEW001",
                Name = "Новый товар",
                Category = "Новая",
                Quantity = 100,
                MinQuantity = 10,
                Price = 500
            };

            // Act
            _repository.Add(newProduct);
            _repository.SaveChanges();

            // Assert
            Assert.AreEqual(count + 1, _repository.Products.Count);
            Assert.IsNotNull(_repository.GetByArticle("NEW001"));
        }
    }
}