using System.ComponentModel.DataAnnotations;

namespace InventoryAPI.Models
{
    public class Cash
    {
        public int Id { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Balance { get; set; } = 0m;

        public string? Description { get; set; }
    }
}
