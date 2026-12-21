namespace Banco.Interface.Entities;


public enum TransferStatus
{
    Pending = 1,   // criada, ainda não processada

    Completed = 2, // concluída

    Failed = 3,    // falhou

    Cancelled = 4  // cancelada
}

public class Transfer
{
    // Declarando os atributos da classe

    //=============================================================//

    public int Id {get; private set;} // gerada pelo sistema

    public int FromAccountId {get; private set;} // conta de origem

    public int ToAccountId {get; private set;} // conta de destino

    public decimal Amount {get; private set;}

    public string? Description {get; private set;} // pode ser vazia

    public TransferStatus Status {get; private set;}

    public DateTime CreatedDate {get; private set;}

    public DateTime? FinishedDate {get; private set;} // vazia enquanto está pendente

    public string? FailureReason {get; private set;} // só preenchida quando falha

//=============================================================//

// EF Core nesse momento
private Transfer() {} // o EF-CORE usa esse construtor para montar o objeto ao ler do Postgres


// Declarando o construtor ( o ID será gerado no DataBase )
public Transfer(int fromAccountId, int toAccountId, decimal amount, string? description = null)
{
    if (fromAccountId == toAccountId)
        throw new ArgumentException("A conta de origem e a de destino devem ser diferentes.", nameof(toAccountId));

    if (amount <= 0)
        throw new ArgumentException("O valor deve ser maior que zero.", nameof(amount));

    FromAccountId = fromAccountId;
    ToAccountId = toAccountId;
    Amount = amount;
    Description = description?.Trim();
    Status = TransferStatus.Pending; // toda transferência começa pendente
    CreatedDate = DateTime.UtcNow;
}

//=============================================================//
// Métodos que mudam o status (o dinheiro é movido pela Application)

public void TransferComplete()
{
    Finish(TransferStatus.Completed);
}


public void TransferFail(string reason)
{
    if (string.IsNullOrWhiteSpace(reason))
        throw new ArgumentException("Informe o motivo da falha.", nameof(reason));

    Finish(TransferStatus.Failed);
    FailureReason = reason.Trim();
}


public void TransferCancel()
{
    Finish(TransferStatus.Cancelled);
}


// Só uma transferência pendente pode ser finalizada
private void Finish(TransferStatus newStatus)
{
    if (Status != TransferStatus.Pending)
        throw new InvalidOperationException($"A transferência {Id} já foi finalizada (status atual: {Status}).");

    Status = newStatus;
    FinishedDate = DateTime.UtcNow;
}

}
