using FlowersStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Infrastructure.Repositories
{
    public class ProductRepository : BaseRepository<Product>, IProductRepository
    {
        public ProductRepository(Data.AppDbContext context) : base(context)
        {
        }

        public Product GetByArticle(string article)
        {
            return _dbSet.FirstOrDefault(x => x.Article == article && !x.IsDeleted);
        }

        public Product GetByBarcode(string barcode)
        {
            if (string.IsNullOrEmpty(barcode))
                return null;

            return _dbSet.FirstOrDefault(x => x.Barcode == barcode && !x.IsDeleted);
        }

        public IEnumerable<Product> GetByCategory(string category)
        {
            return _dbSet.Where(x => x.Category == category && !x.IsDeleted).ToList();
        }

        public IEnumerable<Product> GetLowStock()
        {
            return _dbSet.Where(x => !x.IsDeleted && x.Quantity <= x.MinQuantity).ToList();
        }

        public IEnumerable<Product> GetExpiringSoon(int days = 7)
        {
            var threshold = DateTime.Now.AddDays(days);
            return _dbSet.Where(x => !x.IsDeleted
                && x.ExpiryDate.HasValue
                && x.ExpiryDate <= threshold
                && x.ExpiryDate > DateTime.Now)
                .ToList();
        }

        public IEnumerable<Product> Search(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetAll();

            searchTerm = searchTerm.ToLower();

            return _dbSet.Where(x => !x.IsDeleted && (
                x.Name.ToLower().Contains(searchTerm) ||
                x.Article.ToLower().Contains(searchTerm) ||
                (x.Barcode != null && x.Barcode.ToLower().Contains(searchTerm)) ||
                (x.Supplier != null && x.Supplier.Name.ToLower().Contains(searchTerm))
            )).ToList();
        }

        public bool ArticleExists(string article, int? excludeId = null)
        {
            if (excludeId.HasValue)
            {
                return _dbSet.Any(x => x.Article == article && x.Id != excludeId && !x.IsDeleted);
            }
            return _dbSet.Any(x => x.Article == article && !x.IsDeleted);
        }

        public bool BarcodeExists(string barcode, int? excludeId = null)
        {
            if (string.IsNullOrEmpty(barcode))
                return false;

            if (excludeId.HasValue)
            {
                return _dbSet.Any(x => x.Barcode == barcode && x.Id != excludeId && !x.IsDeleted);
            }
            return _dbSet.Any(x => x.Barcode == barcode && !x.IsDeleted);
        }

        public void UpdateStock(int productId, int quantity)
        {
            var product = GetById(productId);
            if (product != null)
            {
                product.Quantity = quantity;
                product.UpdatedAt = DateTime.Now;
                Update(product);
            }
        }
    }
}
