using Banco.Interface.Enums;
using Banco.Interface.Rules;

namespace Banco.Interface.Entities;

public class Account
{
    // Declarando os atributos da classe

    //=============================================================//

    // Um cliente pode ter mais de uma conta, o ID será agregador
    public int Id {get; private set;} // gerada pelo sistema

    public int CustomerId {get; private set;} // liga com o ID do customer

    public string Number {get; private set;} = string.Empty;

    public AccountType Type {get; private set;}

    public AccountStatus Status {get; private set;}

    public decimal Balance {get; private set;}

    public decimal CreditLimit {get; private set;}

    public DateTime CreatedDate {get; private set;}

//=============================================================//

// EF Core nesse momento
private Account() {} // o EF-CORE usa esse construtor para montar o objeto ao ler do Postgres


// Declarando o construtor ( o ID será gerado no DataBase )
public Account(int customerId, string number, AccountType type, decimal creditLimit)
{
    if (string.IsNullOrWhiteSpace(number))
        throw new ArgumentException("O número da conta é obrigatório.", nameof(number));


    if (creditLimit < 0)
        throw new ArgumentException("O limite de crédito não pode ser negativo.", nameof(creditLimit));

    Money.CheckCents(creditLimit, nameof(creditLimit)); // dinheiro: no máximo 2 casas decimais

    CustomerId = customerId;
    Number = number.Trim(); // strings removidas os espaços
    Type = type;
    Status = AccountStatus.Online;   // toda conta nova começa ativa
    Balance = 0;                     // toda conta nova começa zerada
    CreditLimit = creditLimit;       // limite de crédito será imputado
    CreatedDate = DateTime.UtcNow;
}

// Métodos que alteram o saldo, com as regras de uma conta só


// Adicionar valor na conta
public void AmountAdd(decimal amount)
{
    if (amount <= 0)
        throw new ArgumentException("O valor deve ser maior que zero.", nameof(amount));

    Money.CheckCents(amount, nameof(amount)); // dinheiro: no máximo 2 casas decimais

    if (Status != AccountStatus.Online)
        throw new InvalidOperationException($"A conta {Id} não está ativa (status atual: {Status}).");

    Balance += amount;
}

// Remover valor da conta
public void AmountRemove(decimal amount)
{
    if (amount <= 0)
        throw new ArgumentException("O valor deve ser maior que zero.", nameof(amount));

    Money.CheckCents(amount, nameof(amount)); // dinheiro: no máximo 2 casas decimais

    if (Status != AccountStatus.Online)
        throw new InvalidOperationException($"A conta {Id} não está ativa (status atual: {Status}).");

    if (amount > Balance + CreditLimit)   // o limite de crédito conta como saldo disponível
        throw new InvalidOperationException($"A conta {Id} não tem saldo disponível para a retirada.");

    Balance -= amount;
}

// Alterar o limite de crédito da conta
public void CreditLimitChange(decimal newLimit)
{
    if (newLimit < 0)
        throw new ArgumentException("O limite de crédito não pode ser negativo.", nameof(newLimit));

    Money.CheckCents(newLimit, nameof(newLimit)); // dinheiro: no máximo 2 casas decimais

    if (Status != AccountStatus.Online)
        throw new InvalidOperationException($"A conta {Id} não está ativa (status atual: {Status}).");

    // se a conta está no negativo, o novo limite precisa cobrir o que já foi usado
    if (Balance < 0 && newLimit < -Balance)
        throw new InvalidOperationException(
            $"A conta {Id} já usa {-Balance} do limite; o novo limite não pode ser menor que isso.");

    CreditLimit = newLimit;
}


}
