using System;
using System.ComponentModel.DataAnnotations;

namespace InventoryAPI.Dtos.Shipments
{
    public class ShipmentCostDto
    {
        [Required]
        [StringLength(150)]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Cost { get; set; }
        
        [Required]
        public DateTime Date { get; set; } = DateTime.UtcNow;
    }
}