namespace Banco.Dtos.Requests;

public record CreateCustomerRequest(
string FirstName,
string LastName,
string Gender,        // "Male", "Female" ou "Other"
string Email,
string Cpf,
string CellNumber,
DateOnly BirthDate
);

