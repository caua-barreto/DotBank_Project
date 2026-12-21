using Banco.Dtos.Responses;
using Banco.Interface.Entities;

namespace Banco.Application.Mappings;

public static class TicketMappings
{
    public static TicketResponse ToResponse(this Ticket t) =>
        new(t.Id,
            t.CustomerId,
            t.Type.ToString(),
            t.Quantity,
            t.UnitPrice,
            t.Balance,
            t.CreatedDate);
}
