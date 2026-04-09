using Microsoft.EntityFrameworkCore;
using PaymentsPortal.API.Data;
using PaymentsPortal.API.Dtos;
using PaymentsPortal.API.Models;

namespace PaymentsPortal.API.Services;

public class PaymentService(PaymentsDbContext dbContext) : IPaymentService
{
    private static readonly HashSet<string> AllowedCurrencies = ["USD", "EUR", "INR", "GBP"];
    private readonly PaymentsDbContext _dbContext = dbContext;

    public async Task<(Payment Payment, bool Created)> CreateAsync(CreatePaymentRequest request, CancellationToken cancellationToken)
    {
        var normalizedCurrency = NormalizeCurrency(request.Currency);
        var existingPayment = await _dbContext.Payments
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ClientRequestId == request.ClientRequestId, cancellationToken);

        if (existingPayment is not null)
        {
            return (existingPayment, false);
        }

        for (var attempt = 0; attempt < 3; attempt += 1)
        {
            await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                existingPayment = await _dbContext.Payments
                    .FirstOrDefaultAsync(x => x.ClientRequestId == request.ClientRequestId, cancellationToken);

                if (existingPayment is not null)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    return (existingPayment, false);
                }

                var createdAt = DateTime.UtcNow;
                var sequenceDate = createdAt.ToString("yyyyMMdd");
                var sequence = await _dbContext.PaymentSequences
                    .FirstOrDefaultAsync(x => x.SequenceDate == sequenceDate, cancellationToken);

                if (sequence is null)
                {
                    sequence = new PaymentSequence
                    {
                        Id = Guid.NewGuid(),
                        SequenceDate = sequenceDate,
                        LastNumber = 0
                    };
                    _dbContext.PaymentSequences.Add(sequence);
                }

                sequence.LastNumber += 1;

                var payment = new Payment
                {
                    Id = Guid.NewGuid(),
                    ClientRequestId = request.ClientRequestId,
                    Reference = $"PAY-{sequenceDate}-{sequence.LastNumber:0000}",
                    Amount = request.Amount,
                    Currency = normalizedCurrency,
                    CreatedAt = createdAt
                };

                _dbContext.Payments.Add(payment);
                await _dbContext.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
                return (payment, true);
            }
            catch (DbUpdateException) when (attempt < 2)
            {
                await transaction.RollbackAsync(cancellationToken);
                _dbContext.ChangeTracker.Clear();
                existingPayment = await _dbContext.Payments
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.ClientRequestId == request.ClientRequestId, cancellationToken);

                if (existingPayment is not null)
                {
                    return (existingPayment, false);
                }
            }
            catch (DbUpdateException)
            {
                await transaction.RollbackAsync(cancellationToken);
                existingPayment = await _dbContext.Payments
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.ClientRequestId == request.ClientRequestId, cancellationToken);

                if (existingPayment is not null)
                {
                    return (existingPayment, false);
                }

                throw;
            }
        }

        throw new InvalidOperationException("Unable to create payment after retrying.");
    }

    public async Task<IReadOnlyList<Payment>> GetAllAsync(CancellationToken cancellationToken) =>
        await _dbContext.Payments
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task<Payment?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        await _dbContext.Payments.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<Payment?> UpdateAsync(Guid id, UpdatePaymentRequest request, CancellationToken cancellationToken)
    {
        var payment = await _dbContext.Payments.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (payment is null)
        {
            return null;
        }

        payment.Amount = request.Amount;
        payment.Currency = NormalizeCurrency(request.Currency);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return payment;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var payment = await _dbContext.Payments.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (payment is null)
        {
            return false;
        }

        _dbContext.Payments.Remove(payment);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static string NormalizeCurrency(string currency)
    {
        var normalized = currency.Trim().ToUpperInvariant();
        if (!AllowedCurrencies.Contains(normalized))
        {
            throw new ArgumentException("Currency must be one of USD, EUR, INR, GBP.");
        }

        return normalized;
    }
}
