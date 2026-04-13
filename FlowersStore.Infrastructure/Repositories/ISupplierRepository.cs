using FlowersStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Infrastructure.Repositories
{
    public interface ISupplierRepository : IBaseRepository<Supplier>
    {
        Supplier GetByName(string name);
        Supplier GetByInn(string inn);
        IEnumerable<Supplier> GetActiveSuppliers();
        IEnumerable<Supplier> GetTopSuppliers(int count = 10);
        IEnumerable<Supplier> Search(string searchTerm);
    }
}
