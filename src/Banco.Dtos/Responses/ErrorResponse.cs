namespace Banco.Dtos.Responses;

/// <summary>Corpo das respostas 400 (dado inválido) e 409 (regra de negócio violada).</summary>
/// <param name="Error">Mensagem explicando o que está errado.</param>
public record ErrorResponse(string Error);
