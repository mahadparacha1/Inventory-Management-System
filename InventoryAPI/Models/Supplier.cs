namespace InventoryAPI.Models
{
    public class Supplier
    {
        public int Id { get; set; }              // Primary Key
        public string Name { get; set; } = "";   // Supplier name
        public string? Contact { get; set; }     // Optional contact info
        public string? Address { get; set; }     // Optional address

        // Navigation property (optional, if you want reverse mapping)
        public ICollection<Product>? Products { get; set; }
    }
}
