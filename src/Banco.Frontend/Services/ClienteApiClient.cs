using System.Net.Http.Json;
using Banco.Dtos.Requests;
using Banco.Dtos.Responses;

namespace Banco.Frontend.Services;

public class ClienteApiClient(HttpClient http)
{
    public async Task<List<ClienteResponse>> ListarAsync() =>
        await http.GetFromJsonAsync<List<ClienteResponse>>("api/clientes") ?? [];

    public async Task<ClienteResponse?> CriarAsync(CriarClienteRequest request)
    {
        var response = await http.PostAsJsonAsync("api/clientes", request);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ClienteResponse>();
    }
}
