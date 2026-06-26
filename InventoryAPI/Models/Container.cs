namespace InventoryAPI.Models
{
    public class Container
    {
        public int ContainerId { get; set; }
        public string ShipmentNumber { get; set; } = "";
        public DateTime ArrivalDate { get; set; } = DateTime.UtcNow;

        public ICollection<ContainerItem> Items { get; set; } = new List<ContainerItem>();
    }
}
