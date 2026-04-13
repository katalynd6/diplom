using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Application.DTOs
{
    public class CreateProductDto
    {
        [Required(ErrorMessage = "Название товара обязательно")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "Название должно быть от 3 до 200 символов")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Артикул обязателен")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Артикул должен быть от 3 до 50 символов")]
        [RegularExpression(@"^[A-Za-z0-9\-]+$", ErrorMessage = "Артикул может содержать только буквы, цифры и дефис")]
        public string Article { get; set; }

        [StringLength(50, ErrorMessage = "Штрих-код не должен превышать 50 символов")]
        public string Barcode { get; set; }

        [Required(ErrorMessage = "Категория обязательна")]
        [StringLength(50, ErrorMessage = "Категория не должна превышать 50 символов")]
        public string Category { get; set; }

        public string Description { get; set; }

        [Required(ErrorMessage = "Цена обязательна")]
        [Range(0.01, 1000000, ErrorMessage = "Цена должна быть от 0.01 до 1 000 000")]
        public decimal Price { get; set; }

        [Range(0, 1000000, ErrorMessage = "Закупочная цена должна быть от 0 до 1 000 000")]
        public decimal PurchasePrice { get; set; }

        [Required(ErrorMessage = "Количество обязательно")]
        [Range(0, 100000, ErrorMessage = "Количество должно быть от 0 до 100 000")]
        public int Quantity { get; set; }

        [Range(0, 10000, ErrorMessage = "Минимальное количество должно быть от 0 до 10 000")]
        public int MinQuantity { get; set; } = 5;

        [StringLength(20, ErrorMessage = "Единица измерения не должна превышать 20 символов")]
        public string Unit { get; set; } = "шт";

        public int SupplierId { get; set; }

        [StringLength(50, ErrorMessage = "Место хранения не должно превышать 50 символов")]
        public string Location { get; set; }

        public DateTime? ExpiryDate { get; set; }

        public bool NeedsRefrigeration { get; set; }
        public bool IsFragile { get; set; }
        public decimal Weight { get; set; }
        public string Country { get; set; }
    }

    public class UpdateProductDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [StringLength(200, MinimumLength = 3)]
        public string Name { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string Article { get; set; }

        public string Barcode { get; set; }

        [Required]
        public string Category { get; set; }

        public string Description { get; set; }

        [Required]
        [Range(0.01, 1000000)]
        public decimal Price { get; set; }

        [Range(0, 1000000)]
        public decimal PurchasePrice { get; set; }

        [Required]
        [Range(0, 100000)]
        public int Quantity { get; set; }

        [Range(0, 10000)]
        public int MinQuantity { get; set; }

        public string Unit { get; set; }
        public int SupplierId { get; set; }
        public string Location { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public bool NeedsRefrigeration { get; set; }
        public bool IsFragile { get; set; }
        public decimal Weight { get; set; }
        public string Country { get; set; }
    }

    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Article { get; set; }
        public string Barcode { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal Margin => PurchasePrice > 0 ? Math.Round((Price - PurchasePrice) / PurchasePrice * 100, 2) : 0;
        public int Quantity { get; set; }
        public int MinQuantity { get; set; }
        public bool IsLowStock => Quantity <= MinQuantity;

        public string Unit { get; set; }
        public string SupplierName { get; set; }
        public int SupplierId { get; set; }
        public string Location { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public bool IsExpired => ExpiryDate.HasValue && ExpiryDate.Value < DateTime.Today;
        public bool IsExpiringSoon => ExpiryDate.HasValue &&
                                      ExpiryDate.Value > DateTime.Today &&
                                      ExpiryDate.Value <= DateTime.Today.AddDays(7);

        public bool NeedsRefrigeration { get; set; }
        public bool IsFragile { get; set; }
        public decimal Weight { get; set; }
        public string Country { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string PriceFormatted => $"{Price:N2} ₽";
        public string PurchasePriceFormatted => $"{PurchasePrice:N2} ₽";
        public string MarginFormatted => $"{Margin}%";

        public string Status => IsLowStock ? "⚠️ Мало" : (Quantity == 0 ? "❌ Нет" : "✅ Норма");
        public string ExpiryStatus => IsExpired ? "❗ Просрочен" : (IsExpiringSoon ? "⚠️ Скоро" : "✓ Норма");

        public string LocationFull => string.IsNullOrEmpty(Location) ? "Не указано" : Location;
        public string SupplierFull => string.IsNullOrEmpty(SupplierName) ? "Нет" : SupplierName;
    }

    public class ProductSearchDto
    {
        public string SearchTerm { get; set; }
        public string Category { get; set; }
        public int? SupplierId { get; set; }
        public bool? LowStockOnly { get; set; }
        public bool? ExpiringOnly { get; set; }
        public int? ExpiringDays { get; set; } = 7;
    }

    public class ProductStatsDto
    {
        public int TotalProducts { get; set; }
        public int TotalCategories { get; set; }
        public int LowStockCount { get; set; }
        public int ExpiringCount { get; set; }
        public int OutOfStockCount { get; set; }
        public decimal TotalStockValue { get; set; }
        public decimal TotalPurchaseValue { get; set; }
        public decimal PotentialProfit { get; set; }
        public Dictionary<string, int> ProductsByCategory { get; set; }
        public List<ProductDto> LowStockProducts { get; set; }
        public List<ProductDto> ExpiringProducts { get; set; }
    }
}
