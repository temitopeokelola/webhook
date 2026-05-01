namespace WebhookApi.Models;

public class Transaction
{
    public int Id { get; set; }
    public string TransactionId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public decimal Fee { get; set; }
    public string RiskLevel { get; set; } = string.Empty;
}
