namespace Banco.Dtos.Responses;

/// <summary>Um cliente do banco.</summary>
/// <param name="Id">Identificador gerado pelo sistema.</param>
/// <param name="FirstName">Primeiro nome.</param>
/// <param name="LastName">Sobrenome.</param>
/// <param name="Gender">Gênero: Male, Female ou Outros.</param>
/// <param name="Email">E-mail, em minúsculas.</param>
/// <param name="Cpf">CPF, só com números.</param>
/// <param name="CellNumber">Celular com DDD, só com números.</param>
/// <param name="BirthDate">Data de nascimento (AAAA-MM-DD).</param>
/// <param name="CreatedDate">Quando o cadastro foi feito (UTC).</param>
public record CustomerResponse(
    int Id,
    string FirstName,
    string LastName,
    string Gender,
    string Email,
    string Cpf,
    string CellNumber,
    DateOnly BirthDate,
    DateTime CreatedDate);
