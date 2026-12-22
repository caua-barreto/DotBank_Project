namespace Banco.Frontend.Services;

// Erro devolvido pela API, já com a mensagem pronta para mostrar na tela.
// StatusCode: 400 (dado inválido), 404 (não encontrado), 409 (regra violada)
// ou 0 (não foi possível falar com a API).
public class ApiException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}
