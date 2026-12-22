namespace Banco.Dtos.Requests;

/// <summary>Novo e-mail de um cliente.</summary>
/// <param name="Email">E-mail válido, de até 200 caracteres, que ainda não seja de outro cliente.</param>
public record ChangeEmailRequest(string Email);
