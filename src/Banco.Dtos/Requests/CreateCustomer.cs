namespace Banco.Dtos.Requests;

/// <summary>Dados para cadastrar um cliente novo.</summary>
/// <param name="FirstName">Primeiro nome, de até 50 caracteres.</param>
/// <param name="LastName">Sobrenome, de até 100 caracteres.</param>
/// <param name="Gender">Gênero: Male, Female ou Outros.</param>
/// <param name="Email">E-mail válido, de até 200 caracteres. É guardado em minúsculas e não pode repetir.</param>
/// <param name="Cpf">CPF válido, com ou sem pontos e traço (ex.: 123.456.789-09). É guardado só com números e não pode repetir.</param>
/// <param name="CellNumber">Celular com DDD, com 10 ou 11 dígitos (ex.: (11) 99999-9999). É guardado só com números.</param>
/// <param name="BirthDate">Data de nascimento (AAAA-MM-DD). O cliente precisa ter 18 anos ou mais.</param>
public record CreateCustomerRequest(
    string FirstName,
    string LastName,
    string Gender,
    string Email,
    string Cpf,
    string CellNumber,
    DateOnly BirthDate);
