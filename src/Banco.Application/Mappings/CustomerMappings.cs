using Banco.Dtos.Responses;
using Banco.Interface.Entities;

namespace Banco.Application.Mappings;

public static class CustomerMappings
{
    public static CustomerResponse ToResponse(this Customer c) =>
        new(c.Id, c.FirstName, c.LastName, c.Gender.ToString(), c.Email, c.Cpf,
            c.CellNumber, c.BirthDate, c.CreatedDate);
}