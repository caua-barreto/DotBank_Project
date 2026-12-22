using Banco.Dtos.Requests;
using Banco.Dtos.Responses;

namespace Banco.Application.Interfaces.Loans;

public interface ICreateLoan
{
    // só abre o limite, não movimenta dinheiro
    Task<LoanResponse> ExecuteAsync(CreateLoanRequest request, CancellationToken ct = default);
}
