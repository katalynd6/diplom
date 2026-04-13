using FlowersStore.Domain.Entities;
using FlowersStore.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Infrastructure.Repositories
{
    public interface ITransactionRepository : IBaseRepository<Transaction>
    {
        IEnumerable<Transaction> GetByDateRange(DateTime start, DateTime end);
        IEnumerable<Transaction> GetByProduct(int productId);
        IEnumerable<Transaction> GetByType(TransactionType type);
        IEnumerable<Transaction> GetByUser(int userId);
        IEnumerable<Transaction> GetByDocumentNumber(string documentNumber);
        decimal GetTotalSales(DateTime start, DateTime end);
        decimal GetTotalPurchases(DateTime start, DateTime end);
        Dictionary<string, decimal> GetSalesByCategory(DateTime start, DateTime end);
        Dictionary<string, int> GetTopProducts(int count = 10);
    }
}
