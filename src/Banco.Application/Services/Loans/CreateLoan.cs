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
public class CreateLoan(ILoanRepository loans, ICustomerRepository customers) : ICreateLoan
{
    // só abre o limite, não movimenta dinheiro
    public async Task<LoanResponse> ExecuteAsync(CreateLoanRequest request, CancellationToken ct = default)
    {
        if (await customers.GetByIdAsync(request.CustomerId, ct) is null)
            throw new ArgumentException($"O cliente {request.CustomerId} não existe.");

        var loan = new Loan(request.CustomerId, request.CreditLimit);

        await loans.AddAsync(loan, ct);
        return loan.ToResponse();
    }
}
