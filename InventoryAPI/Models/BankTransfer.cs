using System.ComponentModel.DataAnnotations;
using InventoryAPI.Models; // Add this line if Product is in Models namespace

public class BankTransfer
{
    public int Id { get; set; }

    public int? SourceBankId { get; set; }
    public BankAccount? SourceBank { get; set; }

    public int? DestinationBankId { get; set; }
    public BankAccount? DestinationBank { get; set; }

    public bool IsCashDeposit { get; set; } = false; // true for cash → bank, false for withdrawals or bank transfers

    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
    public decimal Amount { get; set; }

    public DateTime Date { get; set; } = DateTime.UtcNow;

    public string? Notes { get; set; }
}
