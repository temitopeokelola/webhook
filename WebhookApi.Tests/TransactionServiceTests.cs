using Microsoft.EntityFrameworkCore;
using WebhookApi.Data;
using WebhookApi.Models;
using WebhookApi.Services;
using Xunit;

namespace WebhookApi.Tests;

public class TransactionServiceTests
{
    private static AppDbContext CreateDb() =>
        new(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    [Fact]
    public async Task ProcessAsync_NewTransaction_ComputesFeeAndRiskLevel()
    {
        using var db = CreateDb();
        var service = new TransactionService(db);
        var request = new TransactionRequest("txn_001", 5_000m, "USD", "completed");

        var (response, isNew) = await service.ProcessAsync(request);

        Assert.True(isNew);
        Assert.Equal(125m, response.Fee);        // 5000 * 2.5%
        Assert.Equal("Medium", response.RiskLevel);
    }

    [Theory]
    [InlineData(500,    "Low")]
    [InlineData(1_000,  "Medium")]
    [InlineData(9_999,  "Medium")]
    [InlineData(10_000, "High")]
    public async Task ProcessAsync_RiskLevel_BandsAreCorrect(decimal amount, string expectedRisk)
    {
        using var db = CreateDb();
        var service = new TransactionService(db);
        var request = new TransactionRequest($"txn_{amount}", amount, "USD", "pending");

        var (response, _) = await service.ProcessAsync(request);

        Assert.Equal(expectedRisk, response.RiskLevel);
    }

    [Fact]
    public async Task ProcessAsync_DuplicateTransactionId_ReturnsExistingWithoutInserting()
    {
        using var db = CreateDb();
        var service = new TransactionService(db);
        var request = new TransactionRequest("txn_dup", 500m, "EUR", "pending");

        var (first, isFirstNew) = await service.ProcessAsync(request);
        var (second, isSecondNew) = await service.ProcessAsync(request);

        Assert.True(isFirstNew);
        Assert.False(isSecondNew);
        Assert.Equal(first.Id, second.Id);
        Assert.Equal(1, await db.Transactions.CountAsync());
    }
}
