using Banco.Dtos.Responses;
using Banco.Interface.Entities;

namespace Banco.Application.Mappings;

public static class TransactionMappings
{
    public static TransactionResponse ToResponse(this Transaction t) =>
        new(t.Id,
            t.AccountId,
            t.Amount,
            t.Description,
            t.Category?.ToString(),
            t.Type.ToString(),
            t.Date,
            t.Month,
            t.SignedAmount);
}
