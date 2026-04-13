using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Domain.Entities
{
    public class SupplyItem :BaseEntity
    {
        public int SupplyId { get; set; }
        public virtual Supply Supply { get; set; }
        public int ProductId { get; set; }
        public virtual Product Product { get; set; }
        public int Quantity { get; set; }
        public int ReceivedQuantity { get; set; }   //полученное количество
        public decimal PurchasePrice { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal TotalPrice => Quantity * PurchasePrice;
        public decimal ReceivedTotal => ReceivedQuantity * PurchasePrice;
        public string Notes { get; set; }
        public bool IsFullyReceived => ReceivedQuantity >= Quantity;
    }
}
