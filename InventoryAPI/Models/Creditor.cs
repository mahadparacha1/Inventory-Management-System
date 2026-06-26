// Models/Creditor.cs
namespace InventoryAPI.Models
{
    public class Creditor
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Contact { get; set; } = string.Empty;
        public decimal OutstandingBalance { get; set; } = 0m;
    }
}
