using Microsoft.AspNetCore.Mvc;
using SabemiTec.Application.DTO;
using SabemiTec.Application.Interfaces;

namespace SabemiTec.Api.Controllers;

[ApiController]
[Route("webhooks/pagamento")]
public class PaymentWebhookController : ControllerBase
{
    private readonly IReceivePaymentWebhookUseCase _useCase;
    private readonly IConfiguration _configuration;

    public PaymentWebhookController(
        IReceivePaymentWebhookUseCase useCase,
        IConfiguration configuration)
    {
        _useCase = useCase;
        _configuration = configuration;
    }

    [HttpPost]
    public async Task<IActionResult> Receive([FromBody] PaymentWebhookRequest request)
    {
        var apiKey = Request.Headers["ApiKey"].FirstOrDefault();
        var expectedKey = _configuration["Webhook:ApiKey"];

        if (apiKey != expectedKey)
            return Unauthorized();

        using var reader = new StreamReader(Request.Body);
        var rawPayload = System.Text.Json.JsonSerializer.Serialize(request);

        await _useCase.ExecuteAsync(request, rawPayload);

        return Accepted(new
        {
            message = "Webhook recebido com sucesso"
        });
    }
}
