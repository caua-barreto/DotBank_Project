using Banco.Dtos.Responses;
using Banco.Interface.Entities;

namespace Banco.Application.Mappings;

public static class TransferMappings
{
    public static TransferResponse ToResponse(this Transfer t) =>
        new(t.Id,
            t.FromAccountId,
            t.ToAccountId,
            t.Amount,
            t.Description,
            t.Status.ToString(),
            t.CreatedDate,
            t.FinishedDate,
            t.FailureReason);
}
