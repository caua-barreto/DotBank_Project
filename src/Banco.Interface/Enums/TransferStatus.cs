namespace Banco.Interface.Enums;

public enum TransferStatus
{
    Pending = 1,   // criada, ainda não processada

    Completed = 2, // concluída

    Failed = 3,    // falhou

    Cancelled = 4  // cancelada
}
