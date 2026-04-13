using FlowersStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Infrastructure.Repositories
{
    public class SupplierRepository : BaseRepository<Supplier>, ISupplierRepository
    {
        public SupplierRepository(Data.AppDbContext context) : base(context)
        {
        }

        public Supplier GetByName(string name)
        {
            return _dbSet.FirstOrDefault(x => x.Name == name && !x.IsDeleted);
        }

        public Supplier GetByInn(string inn)
        {
            return _dbSet.FirstOrDefault(x => x.Inn == inn && !x.IsDeleted);
        }

        public IEnumerable<Supplier> GetActiveSuppliers()
        {
            return _dbSet.Where(x => x.IsActive && !x.IsDeleted).ToList();
        }

        public IEnumerable<Supplier> GetTopSuppliers(int count = 10)
        {
            return _dbSet.Where(x => !x.IsDeleted)
                .OrderByDescending(x => x.Rating)
                .Take(count)
                .ToList();
        }

        public IEnumerable<Supplier> Search(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetAll();

            searchTerm = searchTerm.ToLower();

            return _dbSet.Where(x => !x.IsDeleted && (
                x.Name.ToLower().Contains(searchTerm) ||
                x.ContactPerson.ToLower().Contains(searchTerm) ||
                x.Email.ToLower().Contains(searchTerm) ||
                x.Inn.Contains(searchTerm)
            )).ToList();
        }
    }
}
