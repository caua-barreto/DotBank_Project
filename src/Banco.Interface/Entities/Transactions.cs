namespace Banco.Interface.Entities;


public enum TransactionType
{
    Income = 1,  // entrada de dinheiro

    Expense = 2  // saída de dinheiro
}

public enum TransactionCategory
{
    Salary = 1,    // Salário

    Food = 2,      // Alimentação

    Transport = 3, // Transporte

    Housing = 4,   // Moradia

    Health = 5,    // Saúde

    Leisure = 6,   // Lazer

    Other = 7      // Outros
}

public class Transaction
{
    // Declarando os atributos da classe

    //=============================================================//

    public int Id {get; private set;} // gerada pelo sistema

    public int AccountId {get; private set;} // liga com o ID da conta (o cliente vem pela conta)

    public decimal Amount {get; private set;} // sempre positivo, o Type diz se entra ou sai

    public string Description {get; private set;} = string.Empty;

    public TransactionCategory? Category {get; private set;} // o "?" permite ficar vazio

    public TransactionType Type {get; private set;}

    public DateTime Date {get; private set;} // sempre em UTC

    public int Month => Date.Month; // calculado, não vira coluna no banco

    public decimal SignedAmount => Type == TransactionType.Expense ? -Amount : Amount; // calculado, não vira coluna

//=============================================================//

// EF Core nesse momento
private Transaction() {} // o EF-CORE usa esse construtor para montar o objeto ao ler do Postgres


// Declarando o construtor ( o ID será gerado no DataBase )
public Transaction(int accountId, decimal amount, string description, TransactionType type,
                   DateTime date, TransactionCategory? category = null)
{
    if (amount <= 0)
        throw new ArgumentException("O valor deve ser maior que zero.", nameof(amount));

    if (string.IsNullOrWhiteSpace(description))
        throw new ArgumentException("A descrição é obrigatória.", nameof(description));

    if (!Enum.IsDefined(type))
        throw new ArgumentException("Tipo de transação inválido.", nameof(type));

    if (category is not null && !Enum.IsDefined(category.Value))
        throw new ArgumentException("Categoria inválida.", nameof(category));

    AccountId = accountId;
    Amount = amount;
    Description = description.Trim();
    Type = type;
    Category = category;
    Date = date.Kind == DateTimeKind.Utc ? date : date.ToUniversalTime(); // o Postgres exige UTC
}

}
