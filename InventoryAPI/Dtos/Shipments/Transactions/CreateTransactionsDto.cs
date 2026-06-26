// Dtos/Transactions/CreateTransactionDto.cs
namespace InventoryAPI.Dtos.Transactions
{
    public class CreateTransactionDto
    {
        public int CreditorId { get; set; }
        public int BankAccountId { get; set; }
        public decimal Amount { get; set; }
        public string? Notes { get; set; }
    }
}
