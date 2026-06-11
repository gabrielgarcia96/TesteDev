namespace SabemiTec.Application.DTO;

public sealed record PaymentEventResponse(
    Guid Id,
    string? IdTransacao,
    string? IdContrato,
    decimal Valor,
    DateTime DataPagamento,
    string? StatusBanco,
    string StatusProcessamento,
    string? MensagemErro,
    DateTime RecebidoEm,
    DateTime? ProcessadoEm);
