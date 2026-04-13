using FlowersStore.Application.DTOs;
using FlowersStore.Application.Interfaces;
using FlowersStore.Domain.Entities;
using FlowersStore.Domain.Enums;
using FlowersStore.Infrastructure.Data;
using FlowersStore.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;
using System.Data.Entity;

namespace FlowersStore.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly ISupplierRepository _supplierRepository;

        public ProductService()
        {
            var context = new AppDbContext();
            _productRepository = new ProductRepository(context);
            _transactionRepository = new TransactionRepository(context);
            _supplierRepository = new SupplierRepository(context);
        }

        public IEnumerable<ProductDto> GetAllProducts()
        {
            try
            {
                var products = _productRepository.GetAll();
                return products.Select(p => MapToDto(p)).OrderBy(p => p.Name);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения товаров: {ex.Message}");
            }
        }

        public ProductDto GetProductById(int id)
        {
            try
            {
                var product = _productRepository.GetById(id);
                return product != null ? MapToDto(product) : null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения товара: {ex.Message}");
            }
        }

        public ProductDto GetProductByArticle(string article)
        {
            try
            {
                var product = _productRepository.GetByArticle(article);
                return product != null ? MapToDto(product) : null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка поиска товара по артикулу: {ex.Message}");
            }
        }

        public ProductDto GetProductByBarcode(string barcode)
        {
            try
            {
                var product = _productRepository.GetByBarcode(barcode);
                return product != null ? MapToDto(product) : null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка поиска товара по штрих-коду: {ex.Message}");
            }
        }

        public bool AddProduct(CreateProductDto dto, int userId)
        {
            try
            {
                // Проверка уникальности артикула
                if (_productRepository.ArticleExists(dto.Article))
                    throw new Exception("Товар с таким артикулом уже существует");

                // Проверка штрих-кода
                if (!string.IsNullOrEmpty(dto.Barcode) && _productRepository.BarcodeExists(dto.Barcode))
                    throw new Exception("Товар с таким штрих-кодом уже существует");

                // Валидация
                if (dto.Price < dto.PurchasePrice)
                    throw new Exception("Цена продажи не может быть меньше закупочной цены");

                // Создаем товар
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
                    NeedsRefrigeration = dto.NeedsRefrigeration,
                    IsFragile = dto.IsFragile,
                    Weight = dto.Weight,
                    Country = dto.Country,
                    CreatedAt = DateTime.Now
                };

                _productRepository.Add(product);
                var result = _productRepository.SaveChanges() > 0;

                // Если товар добавлен и есть количество - создаем транзакцию поступления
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
                        DocumentNumber = $"INIT-{DateTime.Now:yyyyMMddHHmmss}",
                        Comment = "Начальный остаток"
                    };

                    _transactionRepository.Add(transaction);
                    _transactionRepository.SaveChanges();
                }

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при добавлении товара: {ex.Message}");
            }
        }

        public bool UpdateProduct(UpdateProductDto dto, int userId)
        {
            try
            {
                var product = _productRepository.GetById(dto.Id);
                if (product == null)
                    throw new Exception("Товар не найден");

                // Проверка артикула
                if (product.Article != dto.Article && _productRepository.ArticleExists(dto.Article, dto.Id))
                    throw new Exception("Товар с таким артикулом уже существует");

                // Проверка штрих-кода
                if (!string.IsNullOrEmpty(dto.Barcode) &&
                    product.Barcode != dto.Barcode &&
                    _productRepository.BarcodeExists(dto.Barcode, dto.Id))
                    throw new Exception("Товар с таким штрих-кодом уже существует");

                // Проверка цен
                if (dto.Price < dto.PurchasePrice)
                    throw new Exception("Цена продажи не может быть меньше закупочной цены");

                var oldQuantity = product.Quantity;

                // Обновляем поля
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
                product.NeedsRefrigeration = dto.NeedsRefrigeration;
                product.IsFragile = dto.IsFragile;
                product.Weight = dto.Weight;
                product.Country = dto.Country;
                product.UpdatedAt = DateTime.Now;

                _productRepository.Update(product);
                var result = _productRepository.SaveChanges() > 0;

                // Если количество изменилось - создаем транзакцию корректировки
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
                        DocumentNumber = $"ADJ-{DateTime.Now:yyyyMMddHHmmss}",
                        Comment = "Корректировка остатков"
                    };

                    _transactionRepository.Add(transaction);
                    _transactionRepository.SaveChanges();
                }

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при обновлении товара: {ex.Message}");
            }
        }

        public bool DeleteProduct(int id)
        {
            try
            {
                var product = _productRepository.GetById(id);
                if (product == null)
                    throw new Exception("Товар не найден");

                // Проверяем, есть ли транзакции
                var transactions = _transactionRepository.GetByProduct(id);
                if (transactions.Any())
                {
                    // Если есть транзакции - мягкое удаление
                    _productRepository.Delete(id);
                }
                else
                {
                    // Если нет транзакций - физическое удаление
                    using (var context = new AppDbContext())
                    {
                        context.Entry(product).State = System.Data.Entity.EntityState.Deleted;
                        context.SaveChanges();
                        return true;
                    }
                }

                return _productRepository.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при удалении товара: {ex.Message}");
            }
        }

        public IEnumerable<ProductDto> SearchProducts(ProductSearchDto searchDto)
        {
            try
            {
                var query = _productRepository.GetAll().AsQueryable();

                if (!string.IsNullOrWhiteSpace(searchDto.SearchTerm))
                {
                    var term = searchDto.SearchTerm.ToLower();
                    query = query.Where(p =>
                        p.Name.ToLower().Contains(term) ||
                        p.Article.ToLower().Contains(term) ||
                        (p.Barcode != null && p.Barcode.Contains(term)));
                }

                if (!string.IsNullOrWhiteSpace(searchDto.Category))
                {
                    query = query.Where(p => p.Category == searchDto.Category);
                }

                if (searchDto.SupplierId.HasValue)
                {
                    query = query.Where(p => p.SupplierId == searchDto.SupplierId);
                }

                if (searchDto.LowStockOnly == true)
                {
                    query = query.Where(p => p.Quantity <= p.MinQuantity);
                }

                if (searchDto.ExpiringOnly == true)
                {
                    var expiringDate = DateTime.Now.AddDays(searchDto.ExpiringDays ?? 7);
                    query = query.Where(p =>
                        p.ExpiryDate.HasValue &&
                        p.ExpiryDate <= expiringDate);
                }

                return query.ToList().Select(p => MapToDto(p)).OrderBy(p => p.Name);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка поиска товаров: {ex.Message}");
            }
        }

        public IEnumerable<ProductDto> GetProductsByCategory(string category)
        {
            try
            {
                var products = _productRepository.GetByCategory(category);
                return products.Select(p => MapToDto(p));
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения товаров по категории: {ex.Message}");
            }
        }

        public IEnumerable<ProductDto> GetLowStockProducts()
        {
            try
            {
                var products = _productRepository.GetLowStock();
                return products.Select(p => MapToDto(p));
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения товаров с малым остатком: {ex.Message}");
            }
        }

        public IEnumerable<ProductDto> GetExpiringProducts(int days = 7)
        {
            try
            {
                var products = _productRepository.GetExpiringSoon(days);
                return products.Select(p => MapToDto(p));
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения истекающих товаров: {ex.Message}");
            }
        }

        public IEnumerable<ProductDto> GetProductsBySupplier(int supplierId)
        {
            try
            {
                var products = _productRepository.Find(p => p.SupplierId == supplierId);
                return products.Select(p => MapToDto(p));
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения товаров поставщика: {ex.Message}");
            }
        }

        public ProductStatsDto GetProductStats()
        {
            try
            {
                var products = _productRepository.GetAll().ToList();
                var now = DateTime.Now;

                var stats = new ProductStatsDto
                {
                    TotalProducts = products.Count,
                    TotalCategories = products.Select(p => p.Category).Distinct().Count(),
                    LowStockCount = products.Count(p => p.Quantity <= p.MinQuantity),
                    ExpiringCount = products.Count(p =>
                        p.ExpiryDate.HasValue &&
                        p.ExpiryDate <= now.AddDays(7)),
                    OutOfStockCount = products.Count(p => p.Quantity == 0),
                    TotalStockValue = products.Sum(p => p.Quantity * p.Price),
                    TotalPurchaseValue = products.Sum(p => p.Quantity * p.PurchasePrice),
                    ProductsByCategory = products
                        .GroupBy(p => p.Category)
                        .ToDictionary(g => g.Key, g => g.Count()),
                    LowStockProducts = products
                        .Where(p => p.Quantity <= p.MinQuantity)
                        .Select(p => MapToDto(p))
                        .Take(10)
                        .ToList(),
                    ExpiringProducts = products
                        .Where(p => p.ExpiryDate.HasValue && p.ExpiryDate <= now.AddDays(7))
                        .Select(p => MapToDto(p))
                        .Take(10)
                        .ToList()
                };

                stats.PotentialProfit = stats.TotalStockValue - stats.TotalPurchaseValue;

                return stats;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения статистики: {ex.Message}");
            }
        }

        public bool ArticleExists(string article, int? excludeId = null)
        {
            return _productRepository.ArticleExists(article, excludeId);
        }

        public bool BarcodeExists(string barcode, int? excludeId = null)
        {
            return _productRepository.BarcodeExists(barcode, excludeId);
        }

        public byte[] ExportToExcel()
        {
            try
            {
                var products = GetAllProducts();

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Товары");

                    // Заголовки
                    worksheet.Cells[1, 1].Value = "Артикул";
                    worksheet.Cells[1, 2].Value = "Название";
                    worksheet.Cells[1, 3].Value = "Категория";
                    worksheet.Cells[1, 4].Value = "Количество";
                    worksheet.Cells[1, 5].Value = "Цена";
                    worksheet.Cells[1, 6].Value = "Закупка";
                    worksheet.Cells[1, 7].Value = "Наценка";
                    worksheet.Cells[1, 8].Value = "Поставщик";
                    worksheet.Cells[1, 9].Value = "Место";

                    // Стиль заголовков
                    using (var range = worksheet.Cells[1, 1, 1, 9])
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    }

                    // Данные
                    int row = 2;
                    foreach (var p in products)
                    {
                        worksheet.Cells[row, 1].Value = p.Article;
                        worksheet.Cells[row, 2].Value = p.Name;
                        worksheet.Cells[row, 3].Value = p.Category;
                        worksheet.Cells[row, 4].Value = p.Quantity;
                        worksheet.Cells[row, 5].Value = p.Price;
                        worksheet.Cells[row, 6].Value = p.PurchasePrice;
                        worksheet.Cells[row, 7].Value = p.Margin;
                        worksheet.Cells[row, 8].Value = p.SupplierName;
                        worksheet.Cells[row, 9].Value = p.Location;

                        // Подсветка малого остатка
                        if (p.IsLowStock)
                        {
                            worksheet.Cells[row, 4].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightCoral);
                        }

                        row++;
                    }

                    worksheet.Cells.AutoFitColumns();
                    return package.GetAsByteArray();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка экспорта в Excel: {ex.Message}");
            }
        }

        public List<CreateProductDto> ImportFromExcel(byte[] fileData)
        {
            throw new NotImplementedException("Импорт из Excel будет реализован позже");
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
                SupplierName = product.Supplier?.Name,
                SupplierId = product.SupplierId,
                Location = product.Location,
                ExpiryDate = product.ExpiryDate,
                NeedsRefrigeration = product.NeedsRefrigeration,
                IsFragile = product.IsFragile,
                Weight = product.Weight,
                Country = product.Country,
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt
            };
        }
    }
}
