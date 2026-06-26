using System;
using System.ComponentModel.DataAnnotations;

namespace InventoryAPI.Dtos.Shipments
{
    public class CreateShipmentDto
    {
        [Required]
        [MaxLength(50)]
        public string ContainerNumber { get; set; } = string.Empty;
        
        [Required]
        public DateTime ShipmentDate { get; set; }
        
        [Required]
        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }
        
        [Required]
        [Range(1, int.MaxValue)]
        public int SupplierId { get; set; }
        
        [Required]
        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }
        
        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
        
        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }
    }
}
