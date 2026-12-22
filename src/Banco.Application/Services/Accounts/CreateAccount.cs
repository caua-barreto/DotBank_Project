using Banco.Application.Features.Accounts;
using Banco.Application.Interfaces.Accounts;
using Banco.Application.Mappings;
using Banco.Dtos.Requests;
using Banco.Dtos.Responses;
using Banco.Interface.Entities;
using Banco.Interface.Enums;
using Banco.Interface.Interfaces;

namespace Banco.Application.Services.Accounts;

// ABRIR CONTA para um cliente que já existe.
// Ferramentas:
//   accounts  -> busca e grava contas no banco
//   customers -> só para conferir se o cliente da conta existe
//   options   -> o limite de crédito padrão, lido do configs.json
public class CreateAccount(IAccountRepository accounts, ICustomerRepository customers, AccountOptions options) : ICreateAccount
{
    // abre uma conta nova para um cliente que já existe
    public async Task<AccountResponse> ExecuteAsync(CreateAccountRequest request, CancellationToken ct = default)
    {
        // 1. CONFERIR o pedido
        // texto -> enum. O IsDefined recusa números como "9"
        if (!Enum.TryParse<AccountType>(request.Type, ignoreCase: true, out var type) || !Enum.IsDefined(type))
            throw new ArgumentException("Tipo de conta inválido. Use Checking ou Saving.");

        // o cliente dono da conta precisa existir
        if (await customers.GetByIdAsync(request.CustomerId, ct) is null)
            throw new ArgumentException($"O cliente {request.CustomerId} não existe.");

        // o construtor da Account valida número e limite (as regras ficam na entidade)
        // o limite não vem do cliente: toda conta nasce com o padrão do banco
        var account = new Account(request.CustomerId, request.Number, type, options.DefaultCreditLimit);

        // account.Number já vem sem os espaços
        if (account.Number.Length > 20)
            throw new ArgumentException("O número da conta pode ter no máximo 20 caracteres.");

        // regra que envolve o banco inteiro (a entidade não consegue conferir sozinha): número único
        if (await accounts.ExistsByNumberAsync(account.Number, ct))
            throw new InvalidOperationException($"Já existe uma conta com o número {account.Number}.");

        // 2. SALVAR
        await accounts.AddAsync(account, ct);

        // 3. DEVOLVER no formato da API
        return account.ToResponse();
    }
}
