using FlowersStore.Domain.Entities;
using FlowersStore.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Infrastructure.Repositories
{
    public class TransactionRepository : BaseRepository<Transaction>, ITransactionRepository
    {
        public TransactionRepository(Data.AppDbContext context) : base(context)
        {
        }

        public IEnumerable<Transaction> GetByDateRange(DateTime start, DateTime end)
        {
            return _dbSet
                .Include(t => t.Product)
                .Include(t => t.User)
                .Where(x => x.Date >= start && x.Date <= end && !x.IsDeleted)
                .OrderByDescending(x => x.Date)
                .ToList();
        }

        public IEnumerable<Transaction> GetByProduct(int productId)
        {
            return _dbSet
                .Include(t => t.Product)
                .Include(t => t.User)
                .Where(x => x.ProductId == productId && !x.IsDeleted)
                .OrderByDescending(x => x.Date)
                .ToList();
        }

        public IEnumerable<Transaction> GetByType(TransactionType type)
        {
            return _dbSet
                .Include(t => t.Product)
                .Include(t => t.User)
                .Where(x => x.Type == type && !x.IsDeleted)
                .OrderByDescending(x => x.Date)
                .ToList();
        }

        public IEnumerable<Transaction> GetByUser(int userId)
        {
            return _dbSet
                .Include(t => t.Product)
                .Include(t => t.User)
                .Where(x => x.UserId == userId && !x.IsDeleted)
                .OrderByDescending(x => x.Date)
                .ToList();
        }

        public IEnumerable<Transaction> GetByDocumentNumber(string documentNumber)
        {
            return _dbSet
                .Include(t => t.Product)
                .Include(t => t.User)
                .Where(x => x.DocumentNumber == documentNumber && !x.IsDeleted)
                .OrderByDescending(x => x.Date)
                .ToList();
        }

        public decimal GetTotalSales(DateTime start, DateTime end)
        {
            return _dbSet
                .Where(x => x.Type == TransactionType.Продажа
                    && x.Date >= start
                    && x.Date <= end
                    && !x.IsDeleted)
                .Sum(x => (decimal?)x.Quantity * x.UnitPrice) ?? 0;
        }

        public decimal GetTotalPurchases(DateTime start, DateTime end)
        {
            return _dbSet
                .Where(x => x.Type == TransactionType.Поступление
                    && x.Date >= start
                    && x.Date <= end
                    && !x.IsDeleted)
                .Sum(x => (decimal?)x.Quantity * x.UnitPrice) ?? 0;
        }

        public Dictionary<string, decimal> GetSalesByCategory(DateTime start, DateTime end)
        {
            return _dbSet
                .Include(t => t.Product)  // обязательно Include для доступа к Product.Category
                .Where(x => x.Type == TransactionType.Продажа
                    && x.Date >= start
                    && x.Date <= end
                    && !x.IsDeleted
                    && x.Product != null)  // проверка на null
                .GroupBy(x => x.Product.Category)
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(x => x.Quantity * x.UnitPrice)
                );
        }

        public Dictionary<string, int> GetTopProducts(int count = 10)
        {
            return _dbSet
                .Include(t => t.Product)  // обязательно Include для доступа к Product.Name
                .Where(x => x.Type == TransactionType.Продажа
                    && !x.IsDeleted
                    && x.Product != null)  // проверка на null
                .GroupBy(x => x.Product.Name)
                .OrderByDescending(g => g.Sum(x => x.Quantity))
                .Take(count)
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(x => x.Quantity)
                );
        }
    }
}