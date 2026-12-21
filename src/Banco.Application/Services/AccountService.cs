using Banco.Application.Interfaces;
using Banco.Application.Mappings;
using Banco.Dtos.Requests;
using Banco.Dtos.Responses;
using Banco.Interface.Entities;
using Banco.Interface.Enums;
using Banco.Interface.Interfaces;

namespace Banco.Application.Services;

public class AccountService(IAccountRepository accounts, ICustomerRepository customers) : IAccountService
{
    // devolve todas as contas
    public async Task<IReadOnlyList<AccountResponse>> ListAsync(CancellationToken ct = default) =>
        (await accounts.ListAsync(ct)).Select(a => a.ToResponse()).ToList();

    // busca uma conta por ID (null se não existir)
    public async Task<AccountResponse?> GetByIdAsync(int id, CancellationToken ct = default) =>
        (await accounts.GetByIdAsync(id, ct))?.ToResponse();

    // abre uma conta nova para um cliente que já existe
    public async Task<AccountResponse> CreateAsync(CreateAccountRequest request, CancellationToken ct = default)
    {
        // texto -> enum. O IsDefined recusa números como "9"
        if (!Enum.TryParse<AccountType>(request.Type, ignoreCase: true, out var type) || !Enum.IsDefined(type))
            throw new ArgumentException("Tipo de conta inválido. Use Checking ou Saving.");

        if (await customers.GetByIdAsync(request.CustomerId, ct) is null)
            throw new ArgumentException($"O cliente {request.CustomerId} não existe.");

        var account = new Account(request.CustomerId, request.Number, type, request.CreditLimit);

        // account.Number já vem sem os espaços
        if (account.Number.Length > 20)
            throw new ArgumentException("O número da conta pode ter no máximo 20 caracteres.");

        if (await accounts.ExistsByNumberAsync(account.Number, ct))
            throw new InvalidOperationException($"Já existe uma conta com o número {account.Number}.");

        await accounts.AddAsync(account, ct);
        return account.ToResponse();
    }

    // muda o limite de crédito (null se a conta não existir)
    public async Task<AccountResponse?> ChangeCreditLimitAsync(int id, decimal newLimit, CancellationToken ct = default)
    {
        var account = await accounts.GetForUpdateAsync(id, ct);
        if (account is null)
            return null;

        account.CreditLimitChange(newLimit);

        await accounts.SaveChangesAsync(ct);
        return account.ToResponse();
    }
}
