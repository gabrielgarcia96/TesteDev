using Microsoft.EntityFrameworkCore;
using SabemiTec.Application.DTO;
using SabemiTec.Application.Interfaces;
using SabemiTec.Application.Results;
using SabemiTec.Domain.Entities;
using SabemiTec.Infrastructure.Db;
using SabemiTec.Infrastructure.Services;
using Xunit;

namespace SabemiTec.Tests;

public sealed class PaymentFlowTests
{
    [Fact]
    public async Task ReceiveAsync_WithRepeatedTransaction_DoesNotCreateDuplicate()
    {
        await using var dbContext = CreateDbContext();
        var queue = new FakeQueue();
        var useCase = new ReceivePaymentWebhookUseCase(dbContext, queue);
        var request = ValidRequest();

        var firstResult = await useCase.ExecuteAsync(request, "{}");
        var secondResult = await useCase.ExecuteAsync(request, "{}");

        Assert.Equal(ReceivePaymentResult.Accepted, firstResult);
        Assert.Equal(ReceivePaymentResult.Duplicate, secondResult);
        Assert.Equal(1, await dbContext.Payments.CountAsync());
        Assert.Single(queue.Items);
    }

    [Fact]
    public async Task ProcessAsync_WithValidEvent_UpdatesPaymentAndContractStatus()
    {
        await using var dbContext = CreateDbContext();
        var payment = Payment.Create(
            "TX-2", "CONTRACT-2", 150m,
            new DateTime(2026, 6, 11, 10, 0, 0, DateTimeKind.Utc),
            "Liquidado", "{}");
        dbContext.Payments.Add(payment);
        await dbContext.SaveChangesAsync();

        await new PaymentProcessor(dbContext).ProcessAsync(payment.Id);

        Assert.Equal(PaymentProcessingStatus.Success, payment.ProcessingStatus);
        var contract = await dbContext.ContractStatuses.SingleAsync();
        Assert.Equal("CONTRACT-2", contract.ContractId);
        Assert.Equal(150m, contract.LastValue);
    }

    [Fact]
    public async Task ProcessAsync_WithInvalidEvent_MarksVisibleError()
    {
        await using var dbContext = CreateDbContext();
        var payment = Payment.Create(
            "TX-3", null, -1m, default, "Recusado", "{}");
        dbContext.Payments.Add(payment);
        await dbContext.SaveChangesAsync();

        await new PaymentProcessor(dbContext).ProcessAsync(payment.Id);

        Assert.Equal(PaymentProcessingStatus.Error, payment.ProcessingStatus);
        Assert.Equal("O campo id_contrato é obrigatório.", payment.ErrorMessage);
        Assert.Empty(dbContext.ContractStatuses);
    }

    private static AppContextDb CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppContextDb>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppContextDb(options);
    }

    private static PaymentWebhookRequest ValidRequest() => new()
    {
        IdTransacao = "TX-1",
        IdContrato = "CONTRACT-1",
        Valor = 99.90m,
        DataPagamento = new DateTime(2026, 6, 11, 10, 0, 0, DateTimeKind.Utc),
        Status = "Pago"
    };

    private sealed class FakeQueue : IPaymentProcessingQueue
    {
        public List<Guid> Items { get; } = [];

        public ValueTask QueueAsync(Guid paymentId, CancellationToken cancellationToken = default)
        {
            Items.Add(paymentId);
            return ValueTask.CompletedTask;
        }

        public ValueTask<Guid> DequeueAsync(CancellationToken cancellationToken) =>
            ValueTask.FromResult(Items[0]);
    }
}
