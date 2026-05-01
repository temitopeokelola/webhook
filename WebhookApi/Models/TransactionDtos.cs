namespace WebhookApi.Models;

public record TransactionRequest(
    string TransactionId,
    decimal Amount,
    string Currency,
    string Status
);

public record TransactionResponse(
    int Id,
    string TransactionId,
    decimal Amount,
    string Currency,
    string Status,
    DateTime CreatedAt,
    decimal Fee,
    string RiskLevel
);
