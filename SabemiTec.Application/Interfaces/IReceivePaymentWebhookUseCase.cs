using SabemiTec.Application.DTO;
using SabemiTec.Application.Results;

namespace SabemiTec.Application.Interfaces;

public interface IReceivePaymentWebhookUseCase
{
    Task<ReceivePaymentResult> ExecuteAsync(
        PaymentWebhookRequest request,
        string rawPayload,
        CancellationToken cancellationToken = default);
}
