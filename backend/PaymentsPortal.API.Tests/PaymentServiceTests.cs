using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using PaymentsPortal.API.Data;
using PaymentsPortal.API.Dtos;
using PaymentsPortal.API.Services;

namespace PaymentsPortal.API.Tests;

public class PaymentServiceTests
{
    [Fact]
    public async Task CreateAsync_WhenClientRequestIdIsDuplicate_ReturnsExistingPayment()
    {
        await using var db = CreateDbContext();
        var service = new PaymentService(db);
        var clientRequestId = Guid.NewGuid();

        var first = await service.CreateAsync(new CreatePaymentRequest
        {
            Amount = 100,
            Currency = "USD",
            ClientRequestId = clientRequestId
        }, CancellationToken.None);

        var second = await service.CreateAsync(new CreatePaymentRequest
        {
            Amount = 999,
            Currency = "EUR",
            ClientRequestId = clientRequestId
        }, CancellationToken.None);

        Assert.True(first.Created);
        Assert.False(second.Created);
        Assert.Equal(first.Payment.Id, second.Payment.Id);
        Assert.Equal(first.Payment.Reference, second.Payment.Reference);
        Assert.Equal(1, await db.Payments.CountAsync());
    }

    [Fact]
    public async Task CreateAsync_GeneratesSequentialDailyReferences()
    {
        await using var db = CreateDbContext();
        var service = new PaymentService(db);

        var first = await service.CreateAsync(new CreatePaymentRequest
        {
            Amount = 100,
            Currency = "USD",
            ClientRequestId = Guid.NewGuid()
        }, CancellationToken.None);

        var second = await service.CreateAsync(new CreatePaymentRequest
        {
            Amount = 250,
            Currency = "EUR",
            ClientRequestId = Guid.NewGuid()
        }, CancellationToken.None);

        var firstPrefix = first.Payment.Reference[..^4];
        var secondPrefix = second.Payment.Reference[..^4];

        Assert.Matches(@"^PAY-[0-9]{8}-[0-9]{4}$", first.Payment.Reference);
        Assert.Equal(firstPrefix, secondPrefix);
        Assert.EndsWith("0001", first.Payment.Reference);
        Assert.EndsWith("0002", second.Payment.Reference);
    }

    [Fact]
    public async Task CreateAsync_WhenCurrencyIsInvalid_ThrowsArgumentException()
    {
        await using var db = CreateDbContext();
        var service = new PaymentService(db);

        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(new CreatePaymentRequest
        {
            Amount = 100,
            Currency = "AUD",
            ClientRequestId = Guid.NewGuid()
        }, CancellationToken.None));
    }

    [Fact]
    public void CreatePaymentRequest_WhenAmountIsZero_FailsValidation()
    {
        var request = new CreatePaymentRequest
        {
            Amount = 0,
            Currency = "USD",
            ClientRequestId = Guid.NewGuid()
        };

        var results = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(request, new ValidationContext(request), results, true);

        Assert.False(isValid);
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(CreatePaymentRequest.Amount)));
    }

    private static PaymentsDbContext CreateDbContext()
    {
        var databasePath = Path.Combine(Path.GetTempPath(), $"payments-tests-{Guid.NewGuid():N}.db");
        var options = new DbContextOptionsBuilder<PaymentsDbContext>()
            .UseSqlite($"Data Source={databasePath}")
            .Options;

        var dbContext = new PaymentsDbContext(options);
        dbContext.Database.EnsureCreated();
        return dbContext;
    }
}