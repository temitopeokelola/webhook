using Microsoft.EntityFrameworkCore;
using WebhookApi.Data;
using WebhookApi.Models;

namespace WebhookApi.Services;

public class TransactionService(AppDbContext db)
{
    public async Task<(TransactionResponse Response, bool IsNew)> ProcessAsync(TransactionRequest request)
    {
        var existing = await db.Transactions
            .FirstOrDefaultAsync(t => t.TransactionId == request.TransactionId);

        if (existing is not null)
            return (ToResponse(existing), false);

        var transaction = new Transaction
        {
            TransactionId = request.TransactionId,
            Amount        = request.Amount,
            Currency      = request.Currency,
            Status        = request.Status,
            CreatedAt     = DateTime.UtcNow,
            Fee           = ComputeFee(request.Amount),
            RiskLevel     = ComputeRiskLevel(request.Amount),
        };

        db.Transactions.Add(transaction);
        await db.SaveChangesAsync();

        return (ToResponse(transaction), true);
    }

    // 2.5% flat fee, rounded to 4 decimal places
    private static decimal ComputeFee(decimal amount) =>
        Math.Round(amount * 0.025m, 4);

    private static string ComputeRiskLevel(decimal amount) => amount switch
    {
        < 1_000m  => "Low",
        < 10_000m => "Medium",
        _         => "High",
    };

    private static TransactionResponse ToResponse(Transaction t) =>
        new(t.Id, t.TransactionId, t.Amount, t.Currency, t.Status, t.CreatedAt, t.Fee, t.RiskLevel);
}
