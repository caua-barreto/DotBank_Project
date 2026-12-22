using Banco.Application.Features.Loans;
using Banco.Application.Interfaces.Loans;
using Banco.Application.Mappings;
using Banco.Dtos.Requests;
using Banco.Dtos.Responses;
using Banco.Interface.Entities;
using Banco.Interface.Interfaces;

namespace Banco.Application.Services.Loans;

// ABRIR O LIMITE DE EMPRÉSTIMO de um cliente (não movimenta dinheiro).
// Ferramentas:
//   loans     -> grava empréstimos
//   customers -> confere se o cliente existe
//   options   -> o limite padrão do empréstimo, lido do configs.json
public class CreateLoan(ILoanRepository loans, ICustomerRepository customers, LoanOptions options) : ICreateLoan
{
    // só abre o limite, não movimenta dinheiro
    public async Task<LoanResponse> ExecuteAsync(CreateLoanRequest request, CancellationToken ct = default)
    {
        if (await customers.GetByIdAsync(request.CustomerId, ct) is null)
            throw new ArgumentException($"O cliente {request.CustomerId} não existe.");

        // o limite não vem do cliente: todo empréstimo nasce com o padrão do banco
        var loan = new Loan(request.CustomerId, options.DefaultCreditLimit);

        await loans.AddAsync(loan, ct);
        return loan.ToResponse();
    }
}
