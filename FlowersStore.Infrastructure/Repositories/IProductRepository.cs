using FlowersStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Infrastructure.Repositories
{
    public interface IProductRepository : IBaseRepository<Product>
    {
        Product GetByArticle(string article);
        Product GetByBarcode(string barcode);
        IEnumerable<Product> GetByCategory(string category);
        IEnumerable<Product> GetLowStock();
        IEnumerable<Product> GetExpiringSoon(int days = 7);
        IEnumerable<Product> Search(string searchTerm);
        bool ArticleExists(string article, int? excludeId = null);
        bool BarcodeExists(string barcode, int? excludeId = null);
        void UpdateStock(int productId, int quantity);
    }
}
