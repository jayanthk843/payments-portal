namespace PaymentsPortal.API.Models;

public class Payment
{
    public Guid Id { get; set; }
    public Guid ClientRequestId { get; set; }
    public string Reference { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
