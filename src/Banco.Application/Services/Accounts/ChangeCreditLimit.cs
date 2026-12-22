using Banco.Application.Interfaces.Accounts;
using Banco.Application.Mappings;
using Banco.Dtos.Responses;
using Banco.Interface.Interfaces;

namespace Banco.Application.Services.Accounts;

// MUDAR O LIMITE DE CRÉDITO de uma conta.
// Ferramenta: accounts, que busca e grava contas no banco.
public class ChangeCreditLimit(IAccountRepository accounts) : IChangeCreditLimit
{
    // muda o limite de crédito (null se a conta não existir)
    public async Task<AccountResponse?> ExecuteAsync(int id, decimal newLimit, CancellationToken ct = default)
    {
        // 1. BUSCAR com rastreamento: o EF passa a "vigiar" esse objeto
        var account = await accounts.GetForUpdateAsync(id, ct);
        if (account is null)
            return null;

        // 2. FAZER: a entidade aplica a regra (e lança erro se o novo limite não for permitido)
        account.CreditLimitChange(newLimit);

        // 3. SALVAR: o EF percebe o que mudou no objeto vigiado e grava só isso
        await accounts.SaveChangesAsync(ct);
        return account.ToResponse();
    }
}
