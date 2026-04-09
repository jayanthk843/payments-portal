using Microsoft.AspNetCore.Mvc;
using PaymentsPortal.API.Dtos;
using PaymentsPortal.API.Services;

namespace PaymentsPortal.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController(IPaymentService paymentService) : ControllerBase
{
    private readonly IPaymentService _paymentService = paymentService;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PaymentResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var payments = await _paymentService.GetAllAsync(cancellationToken);
        return Ok(payments.Select(PaymentResponse.FromEntity));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PaymentResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var payment = await _paymentService.GetByIdAsync(id, cancellationToken);
        return payment is null ? NotFound() : Ok(PaymentResponse.FromEntity(payment));
    }

    [HttpPost]
    public async Task<ActionResult<PaymentResponse>> Create([FromBody] CreatePaymentRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        try
        {
            var (payment, created) = await _paymentService.CreateAsync(request, cancellationToken);
            var response = PaymentResponse.FromEntity(payment);
            return created
                ? CreatedAtAction(nameof(GetById), new { id = payment.Id }, response)
                : Ok(response);
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(nameof(request.Currency), ex.Message);
            return ValidationProblem(ModelState);
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<PaymentResponse>> Update(Guid id, [FromBody] UpdatePaymentRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        try
        {
            var payment = await _paymentService.UpdateAsync(id, request, cancellationToken);
            return payment is null ? NotFound() : Ok(PaymentResponse.FromEntity(payment));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(nameof(request.Currency), ex.Message);
            return ValidationProblem(ModelState);
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _paymentService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}