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
    public class SupplyRepository : BaseRepository<Supply>, ISupplyRepository
    {
        public SupplyRepository(Data.AppDbContext context) : base(context)
        {
        }

        public Supply GetBySupplyNumber(string supplyNumber)
        {
            return _dbSet
                .Include(s => s.Supplier)
                .Include(s => s.User)
                .Include(s => s.SupplyItems.Select(i => i.Product))
                .FirstOrDefault(x => x.SupplyNumber == supplyNumber && !x.IsDeleted);
        }

        public IEnumerable<Supply> GetBySupplier(int supplierId)
        {
            return _dbSet
                .Include(s => s.Supplier)
                .Include(s => s.User)
                .Where(x => x.SupplierId == supplierId && !x.IsDeleted)
                .OrderByDescending(x => x.SupplyDate)
                .ToList();
        }

        public IEnumerable<Supply> GetByDateRange(DateTime start, DateTime end)
        {
            return _dbSet
                .Include(s => s.Supplier)
                .Include(s => s.User)
                .Where(x => x.SupplyDate >= start && x.SupplyDate <= end && !x.IsDeleted)
                .OrderByDescending(x => x.SupplyDate)
                .ToList();
        }

        public IEnumerable<Supply> GetByStatus(SupplyStatus status)
        {
            return _dbSet
                .Include(s => s.Supplier)
                .Include(s => s.User)
                .Where(x => x.Status == status && !x.IsDeleted)
                .OrderByDescending(x => x.SupplyDate)
                .ToList();
        }

        public IEnumerable<Supply> GetPendingSupplies()
        {
            return _dbSet
                .Include(s => s.Supplier)
                .Include(s => s.User)
                .Where(x => (x.Status == SupplyStatus.Ожидается || x.Status == SupplyStatus.ВПути)
                    && !x.IsDeleted)
                .OrderBy(x => x.ExpectedDate)
                .ToList();
        }

        public IEnumerable<Supply> GetRecentSupplies(int days = 30)
        {
            var startDate = DateTime.Now.AddDays(-days);
            return _dbSet
                .Include(s => s.Supplier)
                .Include(s => s.User)
                .Where(x => x.SupplyDate >= startDate && !x.IsDeleted)
                .OrderByDescending(x => x.SupplyDate)
                .ToList();
        }
    }
}
