using FlowersStore.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Domain.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; }
        public string Article {  get; set; }
        public string Barcode { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }  //цена продажи
        public decimal PurchasePrice { get; set; }  //закупочная цена
        public decimal Margin { get; set; }   //наценка в процентах
        public decimal SellingPrice => PurchasePrice * (1 + Margin / 100);  //цена продажи
        public int Quantity { get; set; }
        public int MinQuantity { get; set; }
        public int MaxQuantity { get; set; }
        public string Unit {  get; set; }   //единица измерения
        public decimal Weight { get; set; }
        public decimal Volume { get; set; }
        public string Country { get; set; }
        public int SupplierId { get; set; }
        public virtual Supplier Supplier { get; set; }
        public string Location { get; set; }
        public DateTime? ExpiryDate { get; set; }   //срок годности
        public bool NeedsRefrigeration { get; set; }   //требуется ли охлаждение
        public bool IsFragile { get; set; }    //хрупкий товар
        public DateTime? LastInventoryDate { get; set; }
        public int LastInventoryByUserId { get; set; }
        public virtual User LastInventoryByUser { get; set; }
        public int SalesCount { get; set; }   //количество продаж
        public decimal SalesSum { get; set; }  //сумма продаж
        public bool IsLowStock => Quantity <= MinQuantity;
        public bool IsExpired => ExpiryDate.HasValue && ExpiryDate.Value < DateTime.Now;
        public bool IsExpiringSoon => ExpiryDate.HasValue &&
                                      ExpiryDate.Value > DateTime.Now &&
                                      ExpiryDate.Value <= DateTime.Now.AddDays(7);
        public virtual ICollection<Transaction> Transactions { get; set; }
        public virtual ICollection<SupplyItem> SupplyItems { get; set; }
        public virtual ICollection<InventoryItem> InventoryItems { get; set; }
        public Product()
        {
            MinQuantity = 5;
            MaxQuantity = 1000;
            Unit = "шт.";
            Quantity = 0;
            Transactions = new HashSet<Transaction>();
            SupplyItems = new HashSet<SupplyItem>();
            InventoryItems = new HashSet<InventoryItem>();
        }


    }
}
