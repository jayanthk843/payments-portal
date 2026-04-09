using System.ComponentModel.DataAnnotations;

namespace PaymentsPortal.API.Dtos;

public class CreatePaymentRequest
{
    [Range(typeof(decimal), "0.01", "79228162514264337593543950335")]
    public decimal Amount { get; set; }

    [Required]
    [StringLength(3)]
    public string Currency { get; set; } = string.Empty;

    [Required]
    public Guid ClientRequestId { get; set; }
}
