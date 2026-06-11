using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SabemiTec.Application.DTO;
using SabemiTec.Infrastructure.Db;

namespace SabemiTec.Api.Controllers;

[ApiController]
[Route("api/pagamentos")]
public sealed class PaymentsController(AppContextDb dbContext) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<PaymentEventResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PaymentEventResponse>>> List(
        [FromQuery] string? status,
        [FromQuery(Name = "id_contrato")] string? contractId,
        CancellationToken cancellationToken)
    {
        var query = dbContext.Payments.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.ProcessingStatus == status.Trim());

        if (!string.IsNullOrWhiteSpace(contractId))
            query = query.Where(x => x.ContractId != null && x.ContractId.Contains(contractId.Trim()));

        var payments = await query
            .OrderByDescending(x => x.CreatedAt)
            .Take(200)
            .Select(x => new PaymentEventResponse(
                x.Id,
                x.TransactionId,
                x.ContractId,
                x.Value,
                x.PaymentDate,
                x.BankStatus,
                x.ProcessingStatus,
                x.ErrorMessage,
                x.CreatedAt,
                x.ProcessedAt))
            .ToListAsync(cancellationToken);

        return Ok(payments);
    }
}
