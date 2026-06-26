using InventoryAPI.Models; // Add this line if Product is in Models namespace

namespace InventoryAPI.Data
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        // Navigation property (optional, to link Products)
        public ICollection<Product>? Products { get; set; }
    }
}
