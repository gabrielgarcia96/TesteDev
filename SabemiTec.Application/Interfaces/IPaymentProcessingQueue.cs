namespace SabemiTec.Application.Interfaces;

public interface IPaymentProcessingQueue
{
    ValueTask QueueAsync(Guid paymentId, CancellationToken cancellationToken = default);
    ValueTask<Guid> DequeueAsync(CancellationToken cancellationToken);
}
