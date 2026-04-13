using FlowersStore.Domain.Entities;
using FlowersStore.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Infrastructure.Repositories
{
    public interface ISupplyRepository : IBaseRepository<Supply>
    {
        Supply GetBySupplyNumber(string supplyNumber);
        IEnumerable<Supply> GetBySupplier(int supplierId);
        IEnumerable<Supply> GetByDateRange(DateTime start, DateTime end);
        IEnumerable<Supply> GetByStatus(SupplyStatus status);
        IEnumerable<Supply> GetPendingSupplies();
        IEnumerable<Supply> GetRecentSupplies(int days = 30);
    }
}
