namespace InventoryAPI.Models
{
    public class ContainerItem
    {
        public int ContainerItemId { get; set; }
        public int Quantity { get; set; }

        // Relationships
        public int ContainerId { get; set; }
        public Container Container { get; set; } = null!;
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;
    }
}
