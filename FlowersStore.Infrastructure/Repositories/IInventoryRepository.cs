using FlowersStore.Domain.Entities;
using FlowersStore.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Infrastructure.Repositories
{
    public interface IInventoryRepository : IBaseRepository<Inventory>
    {
        Inventory GetByInventoryNumber(string inventoryNumber);
        IEnumerable<Inventory> GetByStatus(InventoryStatus status);
        IEnumerable<Inventory> GetByDateRange(DateTime start, DateTime end);
        IEnumerable<Inventory> GetPendingInventories();
        IEnumerable<Inventory> GetByUser(int userId);
        IEnumerable<InventoryItem> GetInventoryItems(int inventoryId);
        void AddInventoryItem(InventoryItem item);
        void UpdateInventoryItem(InventoryItem item);
    }
}
