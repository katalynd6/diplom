using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Domain.Entities
{
    public class Supplier :BaseEntity
    {
        public string Name { get; set; }
        public string ContactPerson {  get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string Inn {  get; set; }
        public string Kpp { get; set; }
        public string BankDetails { get; set; }
        public int PaymentDelayDays { get; set; }   
        public string DeliveryTerms { get; set; }
        public decimal MinOrderAmount { get; set; }
        public decimal Discount {  get; set; }
        public int Rating { get; set; }
        public string Notes { get; set; }
        public bool IsActive { get; set; }
        public virtual ICollection<Supply> Supplies { get; set; }
        public virtual ICollection<Product> Products { get; set; }
        public Supplier()
        {
            IsActive = true;
            Rating = 3;
            Supplies = new HashSet<Supply>();
            Products = new HashSet<Product>();
        }
    }
}
