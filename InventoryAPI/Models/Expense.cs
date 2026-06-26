using System;
using System.ComponentModel.DataAnnotations;

namespace InventoryAPI.Models
{
    public class Expense
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Category { get; set; } = string.Empty; // e.g., Utility Bills, Food, Lending

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }

        [Required]
        public DateTime Date { get; set; } = DateTime.UtcNow;

        [StringLength(250)]
        public string? Description { get; set; }

        // Optional: Link to cash/bank source
        public string Source { get; set; } = "Cash"; // or "Bank"

                // 🔗 Optional foreign key for Bank payments
public int? BankAccountId { get; set; }
public BankAccount? BankAccount { get; set; }  // ✅ Nullable navigation property

    }
}
