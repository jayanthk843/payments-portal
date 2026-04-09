using PaymentsPortal.API.Models;

namespace PaymentsPortal.API.Dtos;

public class PaymentResponse
{
    public Guid Id { get; init; }
    public Guid ClientRequestId { get; init; }
    public string Reference { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string Currency { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }

    public static PaymentResponse FromEntity(Payment payment) => new()
    {
        Id = payment.Id,
        ClientRequestId = payment.ClientRequestId,
        Reference = payment.Reference,
        Amount = payment.Amount,
        Currency = payment.Currency,
        CreatedAt = payment.CreatedAt
    };
}
