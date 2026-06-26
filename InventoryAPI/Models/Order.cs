using System.ComponentModel.DataAnnotations;

namespace InventoryAPI.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        public DateTime Date { get; set; } = DateTime.UtcNow;

        [Required]
        [MaxLength(20)]
        public string PaymentMethod { get; set; } = string.Empty; // "Cash" | "Bank" | "Credit"

        public decimal TotalAmount { get; set; }

        // Foreign Keys
        public int? BankAccountId { get; set; }
        public BankAccount? BankAccount { get; set; }

        public int? CreditorId { get; set; }
        public Creditor? Creditor { get; set; }
            public string? Notes { get; set; }


        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}
