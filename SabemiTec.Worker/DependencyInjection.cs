using Microsoft.Extensions.DependencyInjection;
using SabemiTec.Application.Interfaces;
using SabemiTec.Worker.Services;

namespace SabemiTec.Worker;

public static class DependencyInjection
{
    public static IServiceCollection AddPaymentWorker(this IServiceCollection services)
    {
        services.AddSingleton<IPaymentProcessingQueue, PaymentProcessingQueue>();
        services.AddHostedService<PaymentBackgroundService>();
        return services;
    }
}
