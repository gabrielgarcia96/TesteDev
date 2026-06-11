using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SabemiTec.Application.Interfaces;
using SabemiTec.Domain.Entities;
using SabemiTec.Infrastructure.Db;

namespace SabemiTec.Worker.Services;

public sealed class PaymentBackgroundService(
    IPaymentProcessingQueue queue,
    IServiceScopeFactory scopeFactory,
    ILogger<PaymentBackgroundService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await RecoverPendingEventsAsync(stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var paymentId = await queue.DequeueAsync(stoppingToken);
                using var scope = scopeFactory.CreateScope();
                var processor = scope.ServiceProvider.GetRequiredService<IPaymentProcessor>();
                await processor.ProcessAsync(paymentId, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Erro inesperado ao processar evento de pagamento.");
            }
        }
    }

    private async Task RecoverPendingEventsAsync(CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppContextDb>();
        var pendingIds = await dbContext.Payments
            .AsNoTracking()
            .Where(x => x.ProcessingStatus == PaymentProcessingStatus.Pending)
            .OrderBy(x => x.CreatedAt)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        foreach (var paymentId in pendingIds)
            await queue.QueueAsync(paymentId, cancellationToken);

        if (pendingIds.Count > 0)
            logger.LogInformation("Recuperados {Count} eventos pendentes.", pendingIds.Count);
    }
}
