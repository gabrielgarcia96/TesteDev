using System.Text.Json.Serialization;

namespace SabemiTec.Application.DTO;

public sealed class PaymentWebhookRequest
{
    [JsonPropertyName("id_transacao")]
    public string? IdTransacao { get; init; }

    [JsonPropertyName("id_contrato")]
    public string? IdContrato { get; init; }

    [JsonPropertyName("valor")]
    public decimal Valor { get; init; }

    [JsonPropertyName("data_pagamento")]
    public DateTime DataPagamento { get; init; }

    [JsonPropertyName("status")]
    public string? Status { get; init; }
}
