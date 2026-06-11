namespace SabemiTec.Domain.Entities;

public class ContractStatus
{
    private ContractStatus() { }

    public Guid Id { get; private set; }
    public string ContractId { get; private set; } = string.Empty;
    public string LastStatus { get; private set; } = string.Empty;
    public decimal LastValue { get; private set; }
    public DateTime LastPaymentDate { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public static ContractStatus Create(
        string contractId,
        string status,
        decimal value,
        DateTime paymentDate)
    {
        var contractStatus = new ContractStatus
        {
            Id = Guid.NewGuid(),
            ContractId = contractId.Trim()
        };
        contractStatus.Update(status, value, paymentDate);
        return contractStatus;
    }

    public void Update(string status, decimal value, DateTime paymentDate)
    {
        LastStatus = status.Trim();
        LastValue = value;
        LastPaymentDate = paymentDate;
        UpdatedAt = DateTime.UtcNow;
    }
}
