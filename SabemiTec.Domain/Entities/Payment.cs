namespace SabemiTec.Domain.Entities
{
    public class Payment
    {
        public Guid Id { get; private set; }
        public string? TransactionId { get; private set; }
        public string? ContractId { get; private set; }
        public decimal Value { get; private set; }
        public DateTime PaymentDate { get; private set; }
        public string? Status { get; private set; }
        public string? RawPayload { get; private set; }
        public bool Processed { get; private set; }
        public bool HasError { get; private set; }
        public string? ErrorMessage { get; private set; }
        public DateTime CreatedAt { get; private set; }
    }
}
