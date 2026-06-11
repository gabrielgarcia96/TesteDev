using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using SabemiTec.Application.DTO;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace SabemiTec.Api.Swagger;

public sealed class WebhookApiKeyOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (!context.MethodInfo.IsDefined(typeof(WebhookApiKeyAttribute), inherit: true))
            return;

        operation.Security =
        [
            new OpenApiSecurityRequirement
            {
                [new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "ApiKey"
                    }
                }] = Array.Empty<string>()
            }
        ];

        if (operation.RequestBody is null)
            return;

        var schema = context.SchemaGenerator.GenerateSchema(
            typeof(PaymentWebhookRequest),
            context.SchemaRepository);

        foreach (var mediaType in operation.RequestBody.Content.Values)
        {
            mediaType.Schema = schema;
            mediaType.Example = new OpenApiObject
            {
                ["id_transacao"] = new OpenApiString("TX-0001"),
                ["id_contrato"] = new OpenApiString("CONTRATO-100"),
                ["valor"] = new OpenApiDouble(249.90),
                ["data_pagamento"] = new OpenApiString("2026-06-11T12:00:00Z"),
                ["status"] = new OpenApiString("Liquidado")
            };
        }
    }
}
