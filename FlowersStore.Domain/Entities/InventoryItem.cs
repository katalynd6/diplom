using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Domain.Entities
{
    public class InventoryItem:BaseEntity
    {
        public int InventoryId { get; set; }
        public virtual Inventory Inventory { get; set; }
        public int ProductId { get; set; }
        public virtual Product Product { get; set; }
        public int ExpectedQuantity { get; set; }
        public int ActualQuantity { get; set; }
        public int Discrepancy => ActualQuantity - ExpectedQuantity;
        public decimal DiscrepancySum => Discrepancy * Product.Price;
        public string Reason { get; set; }
        public string Notes { get; set; }
        public bool IsCounted { get; set; }
        public DateTime CountedAt { get; set; }
        public int CountedByUserId { get; set; }
        public virtual User CountedByUser { get; set; }
    }
}
