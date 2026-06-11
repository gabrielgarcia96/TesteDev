using Microsoft.EntityFrameworkCore;
using SabemiTec.Application.Interfaces;
using SabemiTec.Domain.Entities;
using SabemiTec.Infrastructure.Db;

namespace SabemiTec.Infrastructure.Services;

public sealed class PaymentProcessor(AppContextDb dbContext) : IPaymentProcessor
{
    private static readonly HashSet<string> AcceptedStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "Pago", "Liquidado", "Sucesso"
    };

    public async Task ProcessAsync(Guid paymentId, CancellationToken cancellationToken = default)
    {
        var payment = await dbContext.Payments
            .SingleOrDefaultAsync(x => x.Id == paymentId, cancellationToken);

        if (payment is null || payment.ProcessingStatus != PaymentProcessingStatus.Pending)
            return;

        // Simula uma integração/regra de negócio custosa sem bloquear a resposta do webhook.
        await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);

        var validationError = Validate(payment);
        if (validationError is not null)
        {
            payment.MarkAsError(validationError);
            await dbContext.SaveChangesAsync(cancellationToken);
            return;
        }

        var contractStatus = await dbContext.ContractStatuses
            .SingleOrDefaultAsync(x => x.ContractId == payment.ContractId, cancellationToken);

        if (contractStatus is null)
        {
            contractStatus = ContractStatus.Create(
                payment.ContractId!, payment.BankStatus!, payment.Value, payment.PaymentDate);
            dbContext.ContractStatuses.Add(contractStatus);
        }
        else if (payment.PaymentDate >= contractStatus.LastPaymentDate)
        {
            contractStatus.Update(payment.BankStatus!, payment.Value, payment.PaymentDate);
        }

        payment.MarkAsSuccess();
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static string? Validate(Payment payment)
    {
        if (string.IsNullOrWhiteSpace(payment.TransactionId))
            return "O campo id_transacao é obrigatório.";
        if (string.IsNullOrWhiteSpace(payment.ContractId))
            return "O campo id_contrato é obrigatório.";
        if (payment.Value <= 0)
            return "O valor do pagamento deve ser maior que zero.";
        if (payment.PaymentDate == default)
            return "O campo data_pagamento é obrigatório.";
        if (string.IsNullOrWhiteSpace(payment.BankStatus))
            return "O campo status é obrigatório.";
        if (!AcceptedStatuses.Contains(payment.BankStatus))
            return $"Status '{payment.BankStatus}' não é válido. Use Pago, Liquidado ou Sucesso.";

        return null;
    }
}
