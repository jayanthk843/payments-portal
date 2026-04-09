namespace PaymentsPortal.API.Models;

public class PaymentSequence
{
    public Guid Id { get; set; }
    public string SequenceDate { get; set; } = string.Empty;
    public int LastNumber { get; set; }
}
