using InventoryAPI.Models;
using InventoryAPI.Data;

using Microsoft.EntityFrameworkCore;

namespace InventoryAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Creditor> Creditors { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Container> Containers { get; set; }
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<Shipment> Shipments { get; set; }

        public DbSet<ShipmentItem> ShipmentItems { get; set; }
        public DbSet<ShipmentCost> ShipmentCosts { get; set; }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<BankAccount> BankAccounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<BankTransfer> BankTransfers { get; set; }
        public DbSet<Cash> Cash { get; set; } // Ensure this exists if not already







        // ✅ Seed method
        // ✅ Seed method

        public static void Seed(ApplicationDbContext context)
        {
            // ---- Categories ----
            if (!context.Categories.Any())
            {
                context.Categories.AddRange(
                    new Category { Name = "Electronics" },
                    new Category { Name = "Furniture" },
                    new Category { Name = "Stationery" }
                );
            }

            // ---- Products ----
            if (!context.Products.Any())
            {
                var electronics = context.Categories.First(c => c.Name == "Electronics");
                var furniture = context.Categories.First(c => c.Name == "Furniture");
                var stationery = context.Categories.First(c => c.Name == "Stationery");

                var supplier1 = context.Suppliers.First(s => s.Name == "Tech Supplier Inc.");
                var supplier2 = context.Suppliers.First(s => s.Name == "Global Traders");
                var supplier3 = context.Suppliers.First(s => s.Name == "Office Essentials");

                context.Products.AddRange(
                    new Product { Name = "Laptop", Stock = 10, Price = 1200, CategoryId = electronics.Id, SupplierId = supplier1.Id },
                    new Product { Name = "Smartphone", Stock = 25, Price = 800, CategoryId = electronics.Id, SupplierId = supplier1.Id },
                    new Product { Name = "Office Chair", Stock = 15, Price = 150, CategoryId = furniture.Id, SupplierId = supplier2.Id },
                    new Product { Name = "Notebook Pack", Stock = 100, Price = 50, CategoryId = stationery.Id, SupplierId = supplier3.Id }
                );
            }

            // -- Creditors ----

            // ---- Expenses ----
            if (!context.Expenses.Any())
            {
                context.Expenses.AddRange(
                    new Expense { Description = "Office Rent", Amount = 1000, Date = DateTime.Now.AddDays(-10) },
                    new Expense { Description = "Electricity Bill", Amount = 200, Date = DateTime.Now.AddDays(-5) }
                );
            }

            context.SaveChanges();
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Creditor relationship
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Creditor)
                .WithMany()
                .HasForeignKey(t => t.CreditorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Bank relationship
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.BankAccount)
                .WithMany()
                .HasForeignKey(t => t.BankAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Cash>().HasData(
    new Cash { Id = 1, Balance = 0m, Description = "Store Cash Balance" }
);
        }

    }
}
