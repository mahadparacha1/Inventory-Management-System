using System;

namespace InventoryAPI.Dtos.Shipments
{
    public class ShipmentDto
{
    public int Id { get; set; }
    public string ContainerNumber { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Price { get; set; }       // ✅ Include price in responses
    public DateTime ShipmentDate { get; set; }
}

}
