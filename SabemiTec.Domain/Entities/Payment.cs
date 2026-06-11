namespace SabemiTec.Domain.Entities;

public class Payment
{
    private Payment() { }

    public Guid Id { get; private set; }
    public string? TransactionId { get; private set; }
    public string? ContractId { get; private set; }
    public decimal Value { get; private set; }
    public DateTime PaymentDate { get; private set; }
    public string? BankStatus { get; private set; }
    public string RawPayload { get; private set; } = string.Empty;
    public string ProcessingStatus { get; private set; } = PaymentProcessingStatus.Pending;
    public string? ErrorMessage { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? ProcessedAt { get; private set; }

    public static Payment Create(
        string? transactionId,
        string? contractId,
        decimal value,
        DateTime paymentDate,
        string? bankStatus,
        string rawPayload)
    {
        return new Payment
        {
            Id = Guid.NewGuid(),
            TransactionId = Normalize(transactionId),
            ContractId = Normalize(contractId),
            Value = value,
            PaymentDate = paymentDate.Kind switch
            {
                DateTimeKind.Utc => paymentDate,
                DateTimeKind.Local => paymentDate.ToUniversalTime(),
                _ => DateTime.SpecifyKind(paymentDate, DateTimeKind.Utc)
            },
            BankStatus = Normalize(bankStatus),
            RawPayload = rawPayload,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void MarkAsSuccess()
    {
        ProcessingStatus = PaymentProcessingStatus.Success;
        ErrorMessage = null;
        ProcessedAt = DateTime.UtcNow;
    }

    public void MarkAsError(string errorMessage)
    {
        ProcessingStatus = PaymentProcessingStatus.Error;
        ErrorMessage = errorMessage;
        ProcessedAt = DateTime.UtcNow;
    }

    private static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}

public static class PaymentProcessingStatus
{
    public const string Pending = "Pendente";
    public const string Success = "Sucesso";
    public const string Error = "Erro";
}
