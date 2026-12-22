using Banco.Application.Interfaces.Loans;
using Banco.Application.Mappings;
using Banco.Dtos.Responses;
using Banco.Interface.Interfaces;

namespace Banco.Application.Services.Loans;

// CONSULTAS DE EMPRÉSTIMO: só lê dados, não altera nada.
// Ferramenta: loans, que busca empréstimos no banco.
public class LoanQueries(ILoanRepository loans) : ILoanQueries
{
    // todos os empréstimos
    public async Task<IReadOnlyList<LoanResponse>> ListAsync(CancellationToken ct = default) =>
        (await loans.ListAsync(ct)).Select(l => l.ToResponse()).ToList();

    // um empréstimo pelo ID (null se não existir)
    public async Task<LoanResponse?> GetByIdAsync(int id, CancellationToken ct = default) =>
        (await loans.GetByIdAsync(id, ct))?.ToResponse();
}
