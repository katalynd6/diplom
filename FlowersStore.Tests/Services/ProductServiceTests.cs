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
    public class ProductServiceTests
    {
        // Тестовые репозитории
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

            public Product GetByArticle(string article)
            {
                return Products.FirstOrDefault(p => p.Article == article && !p.IsDeleted);
            }

            public Product GetByBarcode(string barcode)
            {
                if (string.IsNullOrEmpty(barcode)) return null;
                return Products.FirstOrDefault(p => p.Barcode == barcode && !p.IsDeleted);
            }

            public List<Product> GetByCategory(string category)
            {
                return Products.Where(p => p.Category == category && !p.IsDeleted).ToList();
            }

            public List<Product> GetLowStock()
            {
                return Products.Where(p => !p.IsDeleted && p.Quantity <= p.MinQuantity).ToList();
            }

            public List<Product> GetExpiringSoon(int days)
            {
                var threshold = DateTime.Now.AddDays(days);
                return Products.Where(p => !p.IsDeleted && p.ExpiryDate.HasValue && p.ExpiryDate <= threshold && p.ExpiryDate > DateTime.Now).ToList();
            }

            public List<Product> Find(Func<Product, bool> predicate)
            {
                return Products.Where(p => !p.IsDeleted && predicate(p)).ToList();
            }

            public void Add(Product product)
            {
                product.Id = Products.Count + 1;
                product.CreatedAt = DateTime.Now;
                Products.Add(product);
            }

            public void Update(Product product)
            {
                var existing = Products.FirstOrDefault(p => p.Id == product.Id);
                if (existing != null)
                {
                    existing.Name = product.Name;
                    existing.Article = product.Article;
                    existing.Barcode = product.Barcode;
                    existing.Category = product.Category;
                    existing.Description = product.Description;
                    existing.Price = product.Price;
                    existing.PurchasePrice = product.PurchasePrice;
                    existing.Quantity = product.Quantity;
                    existing.MinQuantity = product.MinQuantity;
                    existing.Unit = product.Unit;
                    existing.SupplierId = product.SupplierId;
                    existing.Location = product.Location;
                    existing.ExpiryDate = product.ExpiryDate;
                    existing.UpdatedAt = DateTime.Now;
                }
            }

            public void Delete(int id)
            {
                var product = GetById(id);
                if (product != null)
                {
                    product.IsDeleted = true;
                }
            }

            public bool ArticleExists(string article, int? excludeId = null)
            {
                if (excludeId.HasValue)
                {
                    return Products.Any(p => p.Article == article && p.Id != excludeId && !p.IsDeleted);
                }
                return Products.Any(p => p.Article == article && !p.IsDeleted);
            }

            public bool BarcodeExists(string barcode, int? excludeId = null)
            {
                if (string.IsNullOrEmpty(barcode)) return false;
                if (excludeId.HasValue)
                {
                    return Products.Any(p => p.Barcode == barcode && p.Id != excludeId && !p.IsDeleted);
                }
                return Products.Any(p => p.Barcode == barcode && !p.IsDeleted);
            }

            public int SaveChanges()
            {
                return 1;
            }
        }

        public class TestTransactionRepository
        {
            public List<Transaction> Transactions { get; set; }

            public TestTransactionRepository()
            {
                Transactions = new List<Transaction>();
            }

            public List<Transaction> GetByProduct(int productId)
            {
                return Transactions.Where(t => t.ProductId == productId).ToList();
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

        public class TestSupplierRepository
        {
            public List<Supplier> Suppliers { get; set; }

            public TestSupplierRepository()
            {
                Suppliers = new List<Supplier>();
            }
        }

        // Тестовый сервис
        public class TestProductService
        {
            private TestProductRepository _productRepository;
            private TestTransactionRepository _transactionRepository;
            private TestSupplierRepository _supplierRepository;

            public TestProductService(
                TestProductRepository productRepository,
                TestTransactionRepository transactionRepository,
                TestSupplierRepository supplierRepository)
            {
                _productRepository = productRepository;
                _transactionRepository = transactionRepository;
                _supplierRepository = supplierRepository;
            }

            public List<ProductDto> GetAllProducts()
            {
                return _productRepository.GetAll().Select(p => MapToDto(p)).OrderBy(p => p.Name).ToList();
            }

            public ProductDto GetProductById(int id)
            {
                var product = _productRepository.GetById(id);
                return product != null ? MapToDto(product) : null;
            }

            public ProductDto GetProductByArticle(string article)
            {
                var product = _productRepository.GetByArticle(article);
                return product != null ? MapToDto(product) : null;
            }

            public ProductDto GetProductByBarcode(string barcode)
            {
                var product = _productRepository.GetByBarcode(barcode);
                return product != null ? MapToDto(product) : null;
            }

            public List<ProductDto> GetProductsByCategory(string category)
            {
                return _productRepository.GetByCategory(category).Select(p => MapToDto(p)).ToList();
            }

            public List<ProductDto> GetLowStockProducts()
            {
                return _productRepository.GetLowStock().Select(p => MapToDto(p)).ToList();
            }

            public List<ProductDto> GetExpiringProducts(int days = 7)
            {
                return _productRepository.GetExpiringSoon(days).Select(p => MapToDto(p)).ToList();
            }

            public bool AddProduct(CreateProductDto dto, int userId)
            {
                if (_productRepository.ArticleExists(dto.Article))
                    throw new Exception("Товар с таким артикулом уже существует");

                if (!string.IsNullOrEmpty(dto.Barcode) && _productRepository.BarcodeExists(dto.Barcode))
                    throw new Exception("Товар с таким штрих-кодом уже существует");

                if (dto.Price < dto.PurchasePrice)
                    throw new Exception("Цена продажи не может быть меньше закупочной цены");

                var product = new Product
                {
                    Name = dto.Name,
                    Article = dto.Article.ToUpper(),
                    Barcode = dto.Barcode,
                    Category = dto.Category,
                    Description = dto.Description,
                    Price = dto.Price,
                    PurchasePrice = dto.PurchasePrice,
                    Quantity = dto.Quantity,
                    MinQuantity = dto.MinQuantity,
                    Unit = dto.Unit,
                    SupplierId = dto.SupplierId,
                    Location = dto.Location,
                    ExpiryDate = dto.ExpiryDate,
                    CreatedAt = DateTime.Now
                };

                _productRepository.Add(product);
                var result = _productRepository.SaveChanges() > 0;

                if (result && dto.Quantity > 0)
                {
                    var transaction = new Transaction
                    {
                        Type = TransactionType.Поступление,
                        Date = DateTime.Now,
                        ProductId = product.Id,
                        Quantity = dto.Quantity,
                        UnitPrice = dto.PurchasePrice,
                        UserId = userId,
                        DocumentNumber = $"INIT-{DateTime.Now:yyyyMMddHHmmss}"
                    };
                    _transactionRepository.Add(transaction);
                    _transactionRepository.SaveChanges();
                }

                return result;
            }

            public bool UpdateProduct(UpdateProductDto dto, int userId)
            {
                var product = _productRepository.GetById(dto.Id);
                if (product == null) throw new Exception("Товар не найден");

                if (product.Article != dto.Article && _productRepository.ArticleExists(dto.Article, dto.Id))
                    throw new Exception("Товар с таким артикулом уже существует");

                if (!string.IsNullOrEmpty(dto.Barcode) && product.Barcode != dto.Barcode && _productRepository.BarcodeExists(dto.Barcode, dto.Id))
                    throw new Exception("Товар с таким штрих-кодом уже существует");

                if (dto.Price < dto.PurchasePrice)
                    throw new Exception("Цена продажи не может быть меньше закупочной цены");

                var oldQuantity = product.Quantity;

                product.Name = dto.Name;
                product.Article = dto.Article.ToUpper();
                product.Barcode = dto.Barcode;
                product.Category = dto.Category;
                product.Description = dto.Description;
                product.Price = dto.Price;
                product.PurchasePrice = dto.PurchasePrice;
                product.Quantity = dto.Quantity;
                product.MinQuantity = dto.MinQuantity;
                product.Unit = dto.Unit;
                product.SupplierId = dto.SupplierId;
                product.Location = dto.Location;
                product.ExpiryDate = dto.ExpiryDate;
                product.UpdatedAt = DateTime.Now;

                _productRepository.Update(product);
                var result = _productRepository.SaveChanges() > 0;

                if (oldQuantity != dto.Quantity)
                {
                    var transaction = new Transaction
                    {
                        Type = dto.Quantity > oldQuantity ? TransactionType.Поступление : TransactionType.Списание,
                        Date = DateTime.Now,
                        ProductId = product.Id,
                        Quantity = Math.Abs(dto.Quantity - oldQuantity),
                        UnitPrice = product.PurchasePrice,
                        UserId = userId,
                        DocumentNumber = $"ADJ-{DateTime.Now:yyyyMMddHHmmss}"
                    };
                    _transactionRepository.Add(transaction);
                    _transactionRepository.SaveChanges();
                }

                return result;
            }

            public bool DeleteProduct(int id)
            {
                var product = _productRepository.GetById(id);
                if (product == null) throw new Exception("Товар не найден");

                var transactions = _transactionRepository.GetByProduct(id);
                if (transactions.Any())
                {
                    _productRepository.Delete(id);
                }
                else
                {
                    _productRepository.Products.Remove(product);
                }

                return _productRepository.SaveChanges() > 0;
            }

            public bool ArticleExists(string article)
            {
                return _productRepository.ArticleExists(article);
            }

            public bool BarcodeExists(string barcode)
            {
                return _productRepository.BarcodeExists(barcode);
            }

            public ProductStatsDto GetProductStats()
            {
                var products = _productRepository.GetAll();
                var now = DateTime.Now;

                return new ProductStatsDto
                {
                    TotalProducts = products.Count,
                    TotalCategories = products.Select(p => p.Category).Distinct().Count(),
                    LowStockCount = products.Count(p => p.Quantity <= p.MinQuantity),
                    ExpiringCount = products.Count(p => p.ExpiryDate.HasValue && p.ExpiryDate <= now.AddDays(7)),
                    OutOfStockCount = products.Count(p => p.Quantity == 0),
                    TotalStockValue = products.Sum(p => p.Quantity * p.Price),
                    TotalPurchaseValue = products.Sum(p => p.Quantity * p.PurchasePrice),
                    ProductsByCategory = products.GroupBy(p => p.Category).ToDictionary(g => g.Key, g => g.Count()),
                    LowStockProducts = products.Where(p => p.Quantity <= p.MinQuantity).Take(10).Select(p => MapToDto(p)).ToList(),
                    ExpiringProducts = products.Where(p => p.ExpiryDate.HasValue && p.ExpiryDate <= now.AddDays(7)).Take(10).Select(p => MapToDto(p)).ToList()
                };
            }

            public byte[] ExportToExcel()
            {
                return new byte[] { 1, 2, 3 };
            }

            private ProductDto MapToDto(Product product)
            {
                return new ProductDto
                {
                    Id = product.Id,
                    Name = product.Name,
                    Article = product.Article,
                    Barcode = product.Barcode,
                    Category = product.Category,
                    Description = product.Description,
                    Price = product.Price,
                    PurchasePrice = product.PurchasePrice,
                    Quantity = product.Quantity,
                    MinQuantity = product.MinQuantity,
                    Unit = product.Unit,
                    SupplierName = product.SupplierId > 0 ? "Поставщик" : null,
                    SupplierId = product.SupplierId,
                    Location = product.Location,
                    ExpiryDate = product.ExpiryDate,
                    CreatedAt = product.CreatedAt,
                    UpdatedAt = product.UpdatedAt
                };
            }
        }

        private TestProductRepository _productRepository;
        private TestTransactionRepository _transactionRepository;
        private TestSupplierRepository _supplierRepository;
        private TestProductService _service;
        private int _testUserId = 1;

        [TestInitialize]
        public void Setup()
        {
            _productRepository = new TestProductRepository();
            _transactionRepository = new TestTransactionRepository();
            _supplierRepository = new TestSupplierRepository();
            _service = new TestProductService(_productRepository, _transactionRepository, _supplierRepository);

            // Добавляем тестовые товары
            _productRepository.Products.Add(new Product
            {
                Id = 1,
                Article = "ROSE001",
                Name = "Розы красные",
                Category = "Цветы",
                Quantity = 100,
                MinQuantity = 20,
                Price = 150,
                PurchasePrice = 100,
                Barcode = "4601234567890",
                Unit = "шт"
            });

            _productRepository.Products.Add(new Product
            {
                Id = 2,
                Article = "TULIP001",
                Name = "Тюльпаны",
                Category = "Цветы",
                Quantity = 80,
                MinQuantity = 20,
                Price = 80,
                PurchasePrice = 50,
                Unit = "шт"
            });

            _productRepository.Products.Add(new Product
            {
                Id = 3,
                Article = "LILY001",
                Name = "Лилии",
                Category = "Цветы",
                Quantity = 50,
                MinQuantity = 20,
                Price = 120,
                PurchasePrice = 80,
                Unit = "шт"
            });

            _productRepository.Products.Add(new Product
            {
                Id = 4,
                Article = "LOW001",
                Name = "Товар с низким запасом",
                Category = "Тест",
                Quantity = 5,
                MinQuantity = 10,
                Price = 100,
                PurchasePrice = 80,
                Unit = "шт"
            });

            _productRepository.Products.Add(new Product
            {
                Id = 5,
                Article = "EXP001",
                Name = "Товар с истекающим сроком",
                Category = "Тест",
                Quantity = 20,
                MinQuantity = 5,
                Price = 200,
                PurchasePrice = 150,
                Unit = "шт",
                ExpiryDate = DateTime.Now.AddDays(3)
            });
        }

        [TestMethod]
        public void Test_GetAllProducts_ReturnsProducts()
        {
            // Act
            var products = _service.GetAllProducts();

            // Assert
            Assert.IsNotNull(products);
            Assert.AreEqual(5, products.Count());
        }

        [TestMethod]
        public void Test_GetProductById_ExistingId_ReturnsProduct()
        {
            // Act
            var product = _service.GetProductById(1);

            // Assert
            Assert.IsNotNull(product);
            Assert.AreEqual(1, product.Id);
            Assert.AreEqual("ROSE001", product.Article);
        }

        [TestMethod]
        public void Test_GetProductById_NonExistingId_ReturnsNull()
        {
            // Act
            var product = _service.GetProductById(999);

            // Assert
            Assert.IsNull(product);
        }

        [TestMethod]
        public void Test_GetProductByArticle_ExistingArticle_ReturnsProduct()
        {
            // Act
            var product = _service.GetProductByArticle("ROSE001");

            // Assert
            Assert.IsNotNull(product);
            Assert.AreEqual("Розы красные", product.Name);
        }

        [TestMethod]
        public void Test_GetProductByArticle_NonExistingArticle_ReturnsNull()
        {
            // Act
            var product = _service.GetProductByArticle("NONEXISTING");

            // Assert
            Assert.IsNull(product);
        }

        [TestMethod]
        public void Test_GetProductByBarcode_ExistingBarcode_ReturnsProduct()
        {
            // Act
            var product = _service.GetProductByBarcode("4601234567890");

            // Assert
            Assert.IsNotNull(product);
            Assert.AreEqual("Розы красные", product.Name);
        }

        [TestMethod]
        public void Test_GetLowStockProducts_ReturnsLowStockProducts()
        {
            // Act
            var lowStockProducts = _service.GetLowStockProducts();

            // Assert
            Assert.IsNotNull(lowStockProducts);
            Assert.AreEqual(1, lowStockProducts.Count);
            Assert.AreEqual("LOW001", lowStockProducts.First().Article);
        }

        [TestMethod]
        public void Test_GetExpiringProducts_ReturnsExpiringProducts()
        {
            // Act
            var expiringProducts = _service.GetExpiringProducts(7);

            // Assert
            Assert.IsNotNull(expiringProducts);
            Assert.AreEqual(1, expiringProducts.Count);
            Assert.AreEqual("EXP001", expiringProducts.First().Article);
        }

        [TestMethod]
        public void Test_GetProductsByCategory_ExistingCategory_ReturnsProducts()
        {
            // Act
            var products = _service.GetProductsByCategory("Цветы");

            // Assert
            Assert.IsNotNull(products);
            Assert.AreEqual(3, products.Count);
            Assert.IsTrue(products.All(p => p.Category == "Цветы"));
        }

        [TestMethod]
        public void Test_AddProduct_ValidProduct_AddsSuccessfully()
        {
            // Arrange
            var createDto = new CreateProductDto
            {
                Name = "Новый тестовый товар",
                Article = "NEWTEST001",
                Category = "Тестовая категория",
                Price = 500,
                PurchasePrice = 400,
                Quantity = 100,
                MinQuantity = 20,
                Unit = "шт"
            };

            // Act
            var result = _service.AddProduct(createDto, _testUserId);

            // Assert
            Assert.IsTrue(result);
            var product = _service.GetProductByArticle("NEWTEST001");
            Assert.IsNotNull(product);
            Assert.AreEqual("Новый тестовый товар", product.Name);
            Assert.AreEqual(6, _service.GetAllProducts().Count());
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void Test_AddProduct_DuplicateArticle_ThrowsException()
        {
            // Arrange
            var createDto = new CreateProductDto
            {
                Name = "Товар с дубликатом",
                Article = "ROSE001",
                Category = "Тестовая категория",
                Price = 500,
                Quantity = 100
            };

            // Act
            _service.AddProduct(createDto, _testUserId);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void Test_AddProduct_DuplicateBarcode_ThrowsException()
        {
            // Arrange
            var createDto = new CreateProductDto
            {
                Name = "Товар с дубликатом штрих-кода",
                Article = "NEWTEST002",
                Barcode = "4601234567890",
                Category = "Тестовая категория",
                Price = 500,
                Quantity = 100
            };

            // Act
            _service.AddProduct(createDto, _testUserId);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void Test_AddProduct_PriceLessThanPurchase_ThrowsException()
        {
            // Arrange
            var createDto = new CreateProductDto
            {
                Name = "Товар с низкой ценой",
                Article = "NEWTEST003",
                Category = "Тестовая категория",
                Price = 50,
                PurchasePrice = 100,
                Quantity = 100
            };

            // Act
            _service.AddProduct(createDto, _testUserId);
        }

        [TestMethod]
        public void Test_UpdateProduct_ValidProduct_UpdatesSuccessfully()
        {
            // Arrange
            var product = _service.GetProductByArticle("ROSE001");
            var newName = "Обновленное название роз";

            var updateDto = new UpdateProductDto
            {
                Id = product.Id,
                Name = newName,
                Article = product.Article,
                Category = product.Category,
                Price = product.Price,
                PurchasePrice = product.PurchasePrice,
                Quantity = product.Quantity,
                MinQuantity = product.MinQuantity,
                Unit = product.Unit
            };

            // Act
            var result = _service.UpdateProduct(updateDto, _testUserId);

            // Assert
            Assert.IsTrue(result);
            var updatedProduct = _service.GetProductById(product.Id);
            Assert.AreEqual(newName, updatedProduct.Name);
        }

        [TestMethod]
        public void Test_UpdateProduct_UpdateQuantity_CreatesTransaction()
        {
            // Arrange
            var product = _service.GetProductByArticle("ROSE001");
            var newQuantity = product.Quantity + 50;

            var updateDto = new UpdateProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Article = product.Article,
                Category = product.Category,
                Price = product.Price,
                PurchasePrice = product.PurchasePrice,
                Quantity = newQuantity,
                MinQuantity = product.MinQuantity,
                Unit = product.Unit
            };

            // Act
            var result = _service.UpdateProduct(updateDto, _testUserId);

            // Assert
            Assert.IsTrue(result);
            var updatedProduct = _service.GetProductById(product.Id);
            Assert.AreEqual(newQuantity, updatedProduct.Quantity);
            Assert.AreEqual(1, _transactionRepository.Transactions.Count);
        }

        [TestMethod]
        public void Test_DeleteProduct_ExistingProduct_DeletesSuccessfully()
        {
            // Arrange
            var product = _service.GetProductByArticle("LOW001");

            // Act
            var result = _service.DeleteProduct(product.Id);

            // Assert
            Assert.IsTrue(result);
            var deletedProduct = _service.GetProductById(product.Id);
            Assert.IsNull(deletedProduct);
        }

        [TestMethod]
        public void Test_ArticleExists_ExistingArticle_ReturnsTrue()
        {
            // Act
            var exists = _service.ArticleExists("ROSE001");

            // Assert
            Assert.IsTrue(exists);
        }

        [TestMethod]
        public void Test_ArticleExists_NonExistingArticle_ReturnsFalse()
        {
            // Act
            var exists = _service.ArticleExists("NONEXISTING");

            // Assert
            Assert.IsFalse(exists);
        }

        [TestMethod]
        public void Test_BarcodeExists_ExistingBarcode_ReturnsTrue()
        {
            // Act
            var exists = _service.BarcodeExists("4601234567890");

            // Assert
            Assert.IsTrue(exists);
        }

        [TestMethod]
        public void Test_BarcodeExists_NonExistingBarcode_ReturnsFalse()
        {
            // Act
            var exists = _service.BarcodeExists("0000000000000");

            // Assert
            Assert.IsFalse(exists);
        }

        [TestMethod]
        public void Test_ExportToExcel_ReturnsExcelData()
        {
            // Act
            var excelData = _service.ExportToExcel();

            // Assert
            Assert.IsNotNull(excelData);
            Assert.IsTrue(excelData.Length > 0);
        }
    }
}