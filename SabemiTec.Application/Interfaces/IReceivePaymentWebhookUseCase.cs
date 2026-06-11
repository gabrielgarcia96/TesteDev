using SabemiTec.Application.DTO;

namespace SabemiTec.Application.Interfaces;

public interface IReceivePaymentWebhookUseCase
{
    Task ExecuteAsync(PaymentWebhookRequest request, string rawPayload);
}
