namespace Banco.Interface.Entities;

public enum TicketType
{

    Cdb = 1,

    Dollar = 2,

    Btc = 3

}
public class Ticket
{
    // Declarando os atributos da classe

    //=============================================================//

    // Um cliente pode ter mais de um investimento, o CustomerId liga os dois
    public int Id {get; private set;}

    public int CustomerId {get; private set;}

    public TicketType Type {get; private set;}

    public decimal Quantity {get; private set;}   // decimal porque dá pra ter 0,005 BTC

    public decimal UnitPrice {get; private set;}  // valor de 1 unidade do ativo

    public decimal Balance => UnitPrice * Quantity; // calculado, não vira coluna no banco

    public DateTime CreatedDate {get; private set;}

//=============================================================//

// EF Core nesse momento
private Ticket() {} // o EF-CORE usa esse construtor para montar o objeto ao ler do Postgres


// Declarando o construtor ( o ID será gerado no DataBase )
public Ticket(int customerId, TicketType type, decimal quantity, decimal unitPrice)
{
    if (!Enum.IsDefined(type))
        throw new ArgumentException("Tipo de investimento inválido.", nameof(type));

    Validate(quantity, unitPrice);

    CustomerId = customerId;
    Type = type;
    Quantity = quantity;
    UnitPrice = unitPrice;
    CreatedDate = DateTime.UtcNow;
}


// Comprar mais unidades, pelo preço atual do ativo
public void TicketBuy(decimal quantity, decimal unitPrice)
{
    Validate(quantity, unitPrice);

    Quantity += quantity;
    UnitPrice = unitPrice;
}


// Vender unidades, pelo preço atual do ativo
public void TicketSell(decimal quantity, decimal unitPrice)
{
    Validate(quantity, unitPrice);

    if (quantity > Quantity)
        throw new InvalidOperationException($"Investimento {Id}: quantidade insuficiente para vender.");

    Quantity -= quantity;
    UnitPrice = unitPrice;
}

// método privado de validação
private static void Validate(decimal quantity, decimal unitPrice)
{
    if (quantity <= 0)
        throw new ArgumentException("A quantidade deve ser maior que zero.", nameof(quantity));

    if (unitPrice <= 0)
        throw new ArgumentException("O valor do ativo deve ser maior que zero.", nameof(unitPrice));
}

}
