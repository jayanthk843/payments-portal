using PaymentsPortal.API.Dtos;
using PaymentsPortal.API.Models;

namespace PaymentsPortal.API.Services;

public interface IPaymentService
{
    Task<(Payment Payment, bool Created)> CreateAsync(CreatePaymentRequest request, CancellationToken cancellationToken);
    Task<IReadOnlyList<Payment>> GetAllAsync(CancellationToken cancellationToken);
    Task<Payment?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Payment?> UpdateAsync(Guid id, UpdatePaymentRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
