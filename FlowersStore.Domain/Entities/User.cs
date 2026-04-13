using FlowersStore.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Domain.Entities
{
    public class User : BaseEntity
    {
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string Phone {  get; set; }
        public UserRole Role { get; set; }
        public bool IsActive { get; set; }
        public DateTime LastLoginAt { get; set; }
        public virtual ICollection<Transaction> Transactions { get; set; }
        public virtual ICollection<Supply> CreatedSupplies { get; set; }
        public virtual ICollection<Inventory> CreatedInventories { get; set; }
        public virtual ICollection<Inventory> ApprovedInventories { get; set; }
        public virtual ICollection<Report> CreatedReports { get; set; }
        public User()
        {
            IsActive = true;
            Transactions = new HashSet<Transaction>();
            CreatedSupplies = new HashSet<Supply>();
            CreatedInventories = new HashSet<Inventory>();
            ApprovedInventories = new HashSet<Inventory>();
            CreatedReports = new HashSet<Report>();
        }
    }
}
