using FlowersStore.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Domain.Entities
{
    public class Inventory :BaseEntity
    {
        public string InventoryNumber { get; set; }
        public DateTime InventoryDate { get; set; }
        public DateTime StartDate {  get; set; }
        public DateTime EndDate { get; set; }
        public InventoryStatus Status { get; set; }
        public int CreatedByUserId { get; set; }
        public virtual User CreatedByUser { get; set; }
        public int? ApprovedByUserId { get; set; }
        public virtual User ApprovedByUser { get; set; }
        public string Reason { get; set; }
        public string Notes { get; set; }
        public int TotalItems { get; set; }
        public int CountedItems {  get; set; }
        public int MatchedItems { get; set; }
        public int DiscrepancyItems { get; set; }   //позиций с расхождением
        public decimal TotalDiscrepancySum { get; set; }
        public virtual ICollection<InventoryItem> InventoryItems { get; set; }
        public Inventory()
        {
            InventoryDate = DateTime.Now;
            Status = InventoryStatus.Черновик;
            InventoryItems = new HashSet<InventoryItem>();
        }
    }
}
