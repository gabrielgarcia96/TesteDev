namespace SabemiTec.Domain.Entities
{
    public class ContractStatus
    {
        public Guid Id { get; private set; }
        public string? ContractId { get; private set; }
        public string? LastStatus { get; private set; }
        public decimal LastValue { get; private set; }
        public DateTime LastPaymentDate { get; private set; }
        public DateTime UpdatedAt { get; private set; }
    }
}
