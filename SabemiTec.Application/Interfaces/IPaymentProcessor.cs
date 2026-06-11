namespace SabemiTec.Application.Interfaces;

public interface IPaymentProcessor
{
    Task ProcessAsync(Guid paymentId, CancellationToken cancellationToken = default);
}
