using System.ComponentModel.DataAnnotations;

namespace InventoryAPI.Models
{
    public class BankAccount
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string BankName { get; set; }

        [Required, MaxLength(50)]
        public string AccountNumber { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Balance { get; set; } = 0;

        public string? Description { get; set; }
    }
}
