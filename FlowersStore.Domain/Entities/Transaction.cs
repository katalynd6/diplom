using FlowersStore.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Domain.Entities
{
    public class Transaction : BaseEntity
    {
        public TransactionType Type { get; set; }
        public DateTime Date {  get; set; }   //дата операции
        public int ProductId { get; set; }
        public virtual Product Product { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalAmount => Quantity * UnitPrice;
        public string DocumentNumber { get; set; }
        public string Counterparty {  get; set; }
        public int UserId { get; set; }
        public virtual User User { get; set; }
        public string Comment { get; set; }
        public int SupplyId { get; set; }
        public virtual Supply Supply { get; set; }
        public int InventoryId { get; set; }
        public virtual Inventory Inventory { get; set; }
    }
}
