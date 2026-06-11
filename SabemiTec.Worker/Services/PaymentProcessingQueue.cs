using System.Threading.Channels;
using SabemiTec.Application.Interfaces;

namespace SabemiTec.Worker.Services;

public sealed class PaymentProcessingQueue : IPaymentProcessingQueue
{
    private readonly Channel<Guid> _queue = Channel.CreateUnbounded<Guid>(
        new UnboundedChannelOptions { SingleReader = true, SingleWriter = false });

    public ValueTask QueueAsync(Guid paymentId, CancellationToken cancellationToken = default) =>
        _queue.Writer.WriteAsync(paymentId, cancellationToken);

    public ValueTask<Guid> DequeueAsync(CancellationToken cancellationToken) =>
        _queue.Reader.ReadAsync(cancellationToken);
}
