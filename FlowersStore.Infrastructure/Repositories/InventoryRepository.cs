using FlowersStore.Domain.Entities;
using FlowersStore.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;

namespace FlowersStore.Infrastructure.Repositories
{
    public class InventoryRepository : BaseRepository<Inventory>, IInventoryRepository
    {
        public InventoryRepository(Data.AppDbContext context) : base(context)
        {
        }

        public Inventory GetByInventoryNumber(string inventoryNumber)
        {
            return _dbSet
                .Include(i => i.CreatedByUser)
                .Include(i => i.ApprovedByUser)
                .Include(i => i.InventoryItems.Select(ii => ii.Product))
                .FirstOrDefault(x => x.InventoryNumber == inventoryNumber && !x.IsDeleted);
        }

        public IEnumerable<Inventory> GetByStatus(InventoryStatus status)
        {
            return _dbSet
                .Include(i => i.CreatedByUser)
                .Where(x => x.Status == status && !x.IsDeleted)
                .OrderByDescending(x => x.InventoryDate)
                .ToList();
        }

        public IEnumerable<Inventory> GetByDateRange(DateTime start, DateTime end)
        {
            return _dbSet
                .Include(i => i.CreatedByUser)
                .Where(x => x.InventoryDate >= start && x.InventoryDate <= end && !x.IsDeleted)
                .OrderByDescending(x => x.InventoryDate)
                .ToList();
        }

        public IEnumerable<Inventory> GetPendingInventories()
        {
            return _dbSet
                .Include(i => i.CreatedByUser)
                .Where(x => (x.Status == InventoryStatus.Черновик || x.Status == InventoryStatus.ВПроцессе)
                    && !x.IsDeleted)
                .OrderBy(x => x.InventoryDate)
                .ToList();
        }

        public IEnumerable<Inventory> GetByUser(int userId)
        {
            return _dbSet
                .Include(i => i.CreatedByUser)
                .Where(x => (x.CreatedByUserId == userId || x.ApprovedByUserId == userId)
                    && !x.IsDeleted)
                .OrderByDescending(x => x.InventoryDate)
                .ToList();
        }

        public IEnumerable<InventoryItem> GetInventoryItems(int inventoryId)
        {
            return _context.Set<InventoryItem>()
                .Include(ii => ii.Product)
                .Include(ii => ii.CountedByUser)
                .Where(x => x.InventoryId == inventoryId && !x.IsDeleted)
                .ToList();
        }

        public void AddInventoryItem(InventoryItem item)
        {
            _context.Set<InventoryItem>().Add(item);
        }

        public void UpdateInventoryItem(InventoryItem item)
        {
            item.UpdatedAt = DateTime.Now;
            _context.Entry(item).State = EntityState.Modified;
        }
    }
}
