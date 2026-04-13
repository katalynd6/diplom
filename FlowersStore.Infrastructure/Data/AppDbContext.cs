using FlowersStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Infrastructure.Data
{
    public class AppDbContext :DbContext
    {
        public AppDbContext():base("name=FlowersStoreConnection")
        {
            Configuration.LazyLoadingEnabled = false;
            Configuration.ProxyCreationEnabled = false;

            Database.SetInitializer(new DbInitializer());
        }

        public AppDbContext(string connectionString) : base(connectionString)
        {
            Configuration.LazyLoadingEnabled = false;
            Configuration.ProxyCreationEnabled = false;
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Inventory> Inventories { get; set; }
        public DbSet<InventoryItem> InventoryItems { get; set; }
        public DbSet<Report> Reports { get; set; }
        public DbSet<Supply> Supplies { get; set; }
        public DbSet<SupplyItem> SupplyItems { get; set; }
        public DbSet<Transaction> Transactions { get; set; }



        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

            // Настройка User
            modelBuilder.Entity<User>()
                .HasKey(u => u.Id);

            modelBuilder.Entity<User>()
                .Property(u => u.Username)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<User>()
                .Property(u => u.PasswordHash)
                .IsRequired()
                .HasMaxLength(200);

            modelBuilder.Entity<User>()
                .Property(u => u.Email)
                .HasMaxLength(100);

            modelBuilder.Entity<User>()
                .Property(u => u.FullName)
                .HasMaxLength(100);

            modelBuilder.Entity<User>()
                .Property(u => u.Phone)
                .HasMaxLength(20);

            // Индексы
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Настройка Product
            modelBuilder.Entity<Product>()
                .HasKey(p => p.Id);

            modelBuilder.Entity<Product>()
                .Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(200);

            modelBuilder.Entity<Product>()
                .Property(p => p.Article)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<Product>()
                .Property(p => p.Barcode)
                .HasMaxLength(50);

            modelBuilder.Entity<Product>()
                .Property(p => p.Category)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Product>()
                .Property(p => p.PurchasePrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Product>()
                .Property(p => p.Unit)
                .HasMaxLength(20);

            modelBuilder.Entity<Product>()
                .Property(p => p.Country)
                .HasMaxLength(100);

            modelBuilder.Entity<Product>()
                .Property(p => p.Location)
                .HasMaxLength(50);

            // Индексы Product
            modelBuilder.Entity<Product>()
                .HasIndex(p => p.Article)
                .IsUnique();

            modelBuilder.Entity<Product>()
                .HasIndex(p => p.Barcode);

            modelBuilder.Entity<Product>()
                .HasIndex(p => p.Category);

            // Связь Product с Supplier
            modelBuilder.Entity<Product>()
                .HasOptional(p => p.Supplier)
                .WithMany(s => s.Products)
                .HasForeignKey(p => p.SupplierId);

            // Настройка Supplier
            modelBuilder.Entity<Supplier>()
                .HasKey(s => s.Id);

            modelBuilder.Entity<Supplier>()
                .Property(s => s.Name)
                .IsRequired()
                .HasMaxLength(200);

            modelBuilder.Entity<Supplier>()
                .Property(s => s.ContactPerson)
                .HasMaxLength(100);

            modelBuilder.Entity<Supplier>()
                .Property(s => s.Phone)
                .HasMaxLength(20);

            modelBuilder.Entity<Supplier>()
                .Property(s => s.Email)
                .HasMaxLength(100);

            modelBuilder.Entity<Supplier>()
                .Property(s => s.Inn)
                .HasMaxLength(20);

            modelBuilder.Entity<Supplier>()
                .Property(s => s.Kpp)
                .HasMaxLength(20);

            // Настройка Supply
            modelBuilder.Entity<Supply>()
                .HasKey(s => s.Id);

            modelBuilder.Entity<Supply>()
                .Property(s => s.SupplyNumber)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<Supply>()
                .HasIndex(s => s.SupplyNumber)
                .IsUnique();

            modelBuilder.Entity<Supply>()
                .Property(s => s.InvoiceNumber)
                .HasMaxLength(50);

            modelBuilder.Entity<Supply>()
                .Property(s => s.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Supply>()
                .Property(s => s.DeliveryCost)
                .HasPrecision(18, 2);

            // Связи Supply
            modelBuilder.Entity<Supply>()
                .HasRequired(s => s.Supplier)
                .WithMany(s => s.Supplies)
                .HasForeignKey(s => s.SupplierId);

            modelBuilder.Entity<Supply>()
                .HasRequired(s => s.User)
                .WithMany(u => u.CreatedSupplies)
                .HasForeignKey(s => s.UserId);

            // Настройка SupplyItem
            modelBuilder.Entity<SupplyItem>()
                .HasKey(si => si.Id);

            modelBuilder.Entity<SupplyItem>()
                .Property(si => si.PurchasePrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SupplyItem>()
                .Property(si => si.SellingPrice)
                .HasPrecision(18, 2);

            // Связи SupplyItem
            modelBuilder.Entity<SupplyItem>()
                .HasRequired(si => si.Supply)
                .WithMany(s => s.SupplyItems)
                .HasForeignKey(si => si.SupplyId);

            modelBuilder.Entity<SupplyItem>()
                .HasRequired(si => si.Product)
                .WithMany(p => p.SupplyItems)
                .HasForeignKey(si => si.ProductId);

            // Настройка Transaction
            modelBuilder.Entity<Transaction>()
                .HasKey(t => t.Id);

            modelBuilder.Entity<Transaction>()
                .Property(t => t.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Transaction>()
                .Property(t => t.DocumentNumber)
                .HasMaxLength(50);

            modelBuilder.Entity<Transaction>()
                .Property(t => t.Counterparty)
                .HasMaxLength(200);
            modelBuilder.Entity<Transaction>()
                .HasRequired(t => t.Product)
                .WithMany(p => p.Transactions) 
                .HasForeignKey(t => t.ProductId);

            modelBuilder.Entity<Transaction>()
                .HasRequired(t => t.User)
                .WithMany(u => u.Transactions) 
                .HasForeignKey(t => t.UserId);

            // Связи Transaction

            modelBuilder.Entity<Transaction>()
                .HasRequired(t => t.User)
                .WithMany(u => u.Transactions)
                .HasForeignKey(t => t.UserId);

            modelBuilder.Entity<Transaction>()
                .HasOptional(t => t.Supply)
                .WithMany()
                .HasForeignKey(t => t.SupplyId);

            modelBuilder.Entity<Transaction>()
                .HasOptional(t => t.Inventory)
                .WithMany()
                .HasForeignKey(t => t.InventoryId);

            // Индексы Transaction
            modelBuilder.Entity<Transaction>()
                .HasIndex(t => t.Date);

            modelBuilder.Entity<Transaction>()
                .HasIndex(t => t.Type);

            // Настройка Inventory
            modelBuilder.Entity<Inventory>()
                .HasKey(i => i.Id);

            modelBuilder.Entity<Inventory>()
                .Property(i => i.InventoryNumber)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<Inventory>()
                .HasIndex(i => i.InventoryNumber)
                .IsUnique();

            modelBuilder.Entity<Inventory>()
                .Property(i => i.TotalDiscrepancySum)
                .HasPrecision(18, 2);

            // Связи Inventory
            modelBuilder.Entity<Inventory>()
                .HasRequired(i => i.CreatedByUser)
                .WithMany(u => u.CreatedInventories)
                .HasForeignKey(i => i.CreatedByUserId);

            modelBuilder.Entity<Inventory>()
                .HasOptional(i => i.ApprovedByUser)
                .WithMany(u => u.ApprovedInventories)
                .HasForeignKey(i => i.ApprovedByUserId);

            // Настройка InventoryItem
            modelBuilder.Entity<InventoryItem>()
                .HasKey(ii => ii.Id);

            // Связи InventoryItem
            modelBuilder.Entity<InventoryItem>()
                .HasRequired(ii => ii.Inventory)
                .WithMany(i => i.InventoryItems)
                .HasForeignKey(ii => ii.InventoryId);

            modelBuilder.Entity<InventoryItem>()
                .HasRequired(ii => ii.Product)
                .WithMany(p => p.InventoryItems)
                .HasForeignKey(ii => ii.ProductId);

            modelBuilder.Entity<InventoryItem>()
                .HasOptional(ii => ii.CountedByUser)
                .WithMany()
                .HasForeignKey(ii => ii.CountedByUserId);

            // Настройка Report
            modelBuilder.Entity<Report>()
                .HasKey(r => r.Id);

            modelBuilder.Entity<Report>()
                .Property(r => r.ReportName)
                .IsRequired()
                .HasMaxLength(200);

            modelBuilder.Entity<Report>()
                .Property(r => r.FilePath)
                .HasMaxLength(500);

            modelBuilder.Entity<Report>()
                .Property(r => r.FileFormat)
                .HasMaxLength(10);

            // Связь Report
            modelBuilder.Entity<Report>()
                .HasRequired(r => r.CreatedByUser)
                .WithMany(u => u.CreatedReports)
                .HasForeignKey(r => r.CreatedByUserId);

            base.OnModelCreating(modelBuilder);
        }
    }
}
