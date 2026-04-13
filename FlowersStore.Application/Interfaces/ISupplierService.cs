using FlowersStore.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Application.Interfaces
{
    public interface ISupplierService
    {
        IEnumerable<SupplierDto> GetAllSuppliers();
        SupplierDto GetSupplierById(int id);
        SupplierDto GetSupplierByName(string name);
        SupplierDto GetSupplierByInn(string inn);

        bool AddSupplier(CreateSupplierDto supplierDto);
        bool UpdateSupplier(UpdateSupplierDto supplierDto);
        bool DeleteSupplier(int id);
        IEnumerable<SupplierDto> SearchSuppliers(string searchTerm);
        IEnumerable<SupplierDto> GetActiveSuppliers();
        IEnumerable<SupplierBriefDto> GetSuppliersBrief();
        Dictionary<int, int> GetProductsCountBySupplier();
        Dictionary<int, decimal> GetTotalSuppliedBySupplier();
        bool InnExists(string inn, int? excludeId = null);
    }
}
