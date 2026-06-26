namespace InventoryAPI.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public decimal Amount { get; set; }

        // Relationship
        public int CustomerId { get; set; }
    }
}
