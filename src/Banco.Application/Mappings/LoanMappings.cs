using Banco.Dtos.Responses;
using Banco.Interface.Entities;

namespace Banco.Application.Mappings;

public static class LoanMappings
{
    public static LoanResponse ToResponse(this Loan l) =>
        new(l.Id,
            l.CustomerId,
            l.CreditLimit,
            l.Debt,
            l.CurrentDebt(),
            l.Status.ToString(),
            l.Rate,
            l.StartDate,
            l.LastInterestDate);
}
