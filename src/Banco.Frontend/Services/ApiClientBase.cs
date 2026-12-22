using System.Net;
using System.Net.Http.Json;
using Banco.Dtos.Responses;

namespace Banco.Frontend.Services;

// Base de todos os ApiClients: é o ÚNICO lugar que faz a chamada HTTP de verdade.
// Os clients de cada assunto (CustomerApiClient, AccountApiClient...) só dizem
// o endereço e o tipo de resposta.
//
// Regras para as telas:
//   - GET por ID ou "by-..." devolve null quando a API responde 404
//   - qualquer outro erro vira ApiException, com a mensagem da API ({ "error": "..." })
public abstract class ApiClientBase(HttpClient http)
{
    // GET de uma lista
    protected async Task<List<T>> GetListAsync<T>(string url, CancellationToken ct = default)
    {
        var response = await SendAsync(HttpMethod.Get, url, null, ct);
        await EnsureSuccessAsync(response, ct);
        return await response.Content.ReadFromJsonAsync<List<T>>(ct) ?? [];
    }

    // GET de um item (ou de uma lista "by-..."); null se a API responder 404
    protected async Task<T?> GetOrNullAsync<T>(string url, CancellationToken ct = default) where T : class
    {
        var response = await SendAsync(HttpMethod.Get, url, null, ct);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        await EnsureSuccessAsync(response, ct);
        return await response.Content.ReadFromJsonAsync<T>(ct);
    }

    // POST (criar ou executar uma operação), com ou sem corpo
    protected Task<T> PostAsync<T>(string url, object? body, CancellationToken ct = default) =>
        SendAndReadAsync<T>(HttpMethod.Post, url, body, ct);

    // PATCH (alterar um campo)
    protected Task<T> PatchAsync<T>(string url, object body, CancellationToken ct = default) =>
        SendAndReadAsync<T>(HttpMethod.Patch, url, body, ct);


    private async Task<T> SendAndReadAsync<T>(HttpMethod method, string url, object? body, CancellationToken ct)
    {
        var response = await SendAsync(method, url, body, ct);
        await EnsureSuccessAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<T>(ct))!;
    }

    // monta e envia a requisição; se a API estiver fora do ar, vira ApiException com StatusCode 0
    private async Task<HttpResponseMessage> SendAsync(HttpMethod method, string url, object? body, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(method, url);
        if (body is not null)
            request.Content = JsonContent.Create(body); // objeto C# -> JSON

        try
        {
            return await http.SendAsync(request, ct);
        }
        catch (HttpRequestException)
        {
            throw new ApiException(0, "Não foi possível conectar à API. Ela está rodando?");
        }
    }

    // resposta de erro (400, 404, 409...) -> ApiException com a mensagem da API
    private static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken ct)
    {
        if (response.IsSuccessStatusCode)
            return;

        var status = (int)response.StatusCode;
        var message = status == 404 ? "Registro não encontrado." : $"Erro {status} ao chamar a API.";

        try
        {
            // 400 e 409 da nossa API vêm como { "error": "..." }
            var error = await response.Content.ReadFromJsonAsync<ErrorResponse>(ct);
            if (!string.IsNullOrWhiteSpace(error?.Error))
                message = error.Error;
        }
        catch (Exception)
        {
            // o corpo não era um ErrorResponse (ex.: 404 ou erro 500): fica a mensagem genérica
        }

        throw new ApiException(status, message);
    }
}
