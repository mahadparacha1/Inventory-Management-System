using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryAPI.Models
{
    public class Transaction
    {
        public int Id { get; set; }

        [Required]
        public int CreditorId { get; set; }
        [ForeignKey("CreditorId")]

        [Required]
        public int BankAccountId { get; set; }
        [ForeignKey("BankAccountId")]
        public Creditor? Creditor { get; set; }
        public BankAccount? BankAccount { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }

        public DateTime Date { get; set; } = DateTime.UtcNow;

        public string Notes { get; set; }
    }
}
