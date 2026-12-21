namespace Banco.Dtos.Responses;

public record CustomerResponse(
int Id,
string FirstName,
string LastName,
string Gender,        
string Email,
string Cpf,
string CellNumber,
DateOnly BirthDate,
DateTime CreatedDate
);