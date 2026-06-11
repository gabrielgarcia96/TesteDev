using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using SabemiTec.Application.DTO;
using SabemiTec.Application.Interfaces;
using SabemiTec.Application.Results;
using SabemiTec.Api.Swagger;

namespace SabemiTec.Api.Controllers;

[ApiController]
[Route("webhooks/pagamento")]
public sealed class PaymentWebhookController(
    IReceivePaymentWebhookUseCase useCase,
    IConfiguration configuration) : ControllerBase
{
    [HttpPost]
    [WebhookApiKey]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Receive(
        [FromBody] JsonElement payload,
        CancellationToken cancellationToken)
    {
        var expectedKey = configuration["Webhook:ApiKey"];
        var apiKey = Request.Headers["ApiKey"].FirstOrDefault();

        if (string.IsNullOrWhiteSpace(expectedKey) || apiKey != expectedKey)
            return Unauthorized(new { message = "ApiKey ausente ou inválida." });

        PaymentWebhookRequest? request;
        try
        {
            request = payload.Deserialize<PaymentWebhookRequest>(new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }
        catch (JsonException)
        {
            return BadRequest(new { message = "O JSON enviado possui campos com formato inválido." });
        }

        if (request is null)
            return BadRequest(new { message = "Payload inválido." });

        var result = await useCase.ExecuteAsync(
            request, payload.GetRawText(), cancellationToken);

        if (result == ReceivePaymentResult.Duplicate)
        {
            return Ok(new
            {
                message = "Evento já recebido anteriormente; nenhuma nova operação foi criada.",
                duplicado = true
            });
        }

        return Accepted(new
        {
            message = "Webhook recebido e agendado para processamento.",
            duplicado = false
        });
    }
}
