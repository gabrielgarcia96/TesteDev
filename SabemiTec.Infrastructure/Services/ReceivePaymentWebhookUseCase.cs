using Microsoft.EntityFrameworkCore;
using Npgsql;
using SabemiTec.Application.DTO;
using SabemiTec.Application.Interfaces;
using SabemiTec.Application.Results;
using SabemiTec.Domain.Entities;
using SabemiTec.Infrastructure.Db;

namespace SabemiTec.Infrastructure.Services;

public sealed class ReceivePaymentWebhookUseCase(
    AppContextDb dbContext,
    IPaymentProcessingQueue processingQueue) : IReceivePaymentWebhookUseCase
{
    public async Task<ReceivePaymentResult> ExecuteAsync(
        PaymentWebhookRequest request,
        string rawPayload,
        CancellationToken cancellationToken = default)
    {
        var transactionId = string.IsNullOrWhiteSpace(request.IdTransacao)
            ? null
            : request.IdTransacao.Trim();

        if (transactionId is not null && await dbContext.Payments
                .AsNoTracking()
                .AnyAsync(x => x.TransactionId == transactionId, cancellationToken))
        {
            return ReceivePaymentResult.Duplicate;
        }

        var payment = Payment.Create(
            request.IdTransacao,
            request.IdContrato,
            request.Valor,
            request.DataPagamento,
            request.Status,
            rawPayload);

        dbContext.Payments.Add(payment);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsDuplicateTransaction(exception))
        {
            dbContext.Entry(payment).State = EntityState.Detached;
            return ReceivePaymentResult.Duplicate;
        }

        await processingQueue.QueueAsync(payment.Id, CancellationToken.None);
        return ReceivePaymentResult.Accepted;
    }

    private static bool IsDuplicateTransaction(DbUpdateException exception) =>
        exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: "ux_payment_events_transaction_id"
        };
}
