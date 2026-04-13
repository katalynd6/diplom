using FlowersStore.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Domain.Entities
{
    public class Supply :BaseEntity
    {
        public string SupplyNumber { get; set; }
        public DateTime SupplyDate { get; set; }
        public DateTime? ExpectedDate { get; set; }  //ожидаемая дата поставки
        public DateTime ReceivedDate { get; set; }   //фактическая дата поставки
        public int SupplierId { get; set; }
        public virtual Supplier Supplier { get; set; }
        public int UserId { get; set; }
        public virtual User User { get; set; }
        public string InvoiceNumber { get; set; }   //номер накладной
        public decimal TotalAmount { get; set; }
        public SupplyStatus Status { get; set; }
        public string DeliveryMethod { get; set; }
        public decimal DeliveryCost { get; set; }
        public string Notes { get; set; }
        public virtual ICollection<SupplyItem> SupplyItems { get; set; }
        public Supply()
        {
            SupplyDate = DateTime.Now;
            Status = SupplyStatus.Ожидается;
            SupplyItems = new HashSet<SupplyItem>();
        }
    }
}
