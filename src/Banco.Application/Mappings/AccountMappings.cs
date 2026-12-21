using Banco.Dtos.Responses;
using Banco.Interface.Entities;

namespace Banco.Application.Mappings;

public static class AccountMappings
{
    public static AccountResponse ToResponse(this Account a) =>
        new(a.Id,
            a.CustomerId,
            a.Number,
            a.Type.ToString(),
            a.Status.ToString(),
            a.Balance,
            a.CreditLimit,
            a.CreatedDate);
}
