using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SabemiTec.Application.Interfaces;
using SabemiTec.Infrastructure.Db;
using SabemiTec.Infrastructure.Services;

namespace SabemiTec.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Postgres")
            ?? throw new InvalidOperationException("ConnectionStrings:Postgres não foi configurada.");

        services.AddDbContext<AppContextDb>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IReceivePaymentWebhookUseCase, ReceivePaymentWebhookUseCase>();
        services.AddScoped<IPaymentProcessor, PaymentProcessor>();
        return services;
    }
}
