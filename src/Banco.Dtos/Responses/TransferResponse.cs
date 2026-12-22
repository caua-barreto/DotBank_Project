namespace Banco.Dtos.Responses;

/// <summary>Uma transferência entre duas contas.</summary>
/// <param name="Id">Identificador gerado pelo sistema.</param>
/// <param name="FromAccountId">ID da conta de origem.</param>
/// <param name="ToAccountId">ID da conta de destino.</param>
/// <param name="Amount">Valor em reais.</param>
/// <param name="Description">Descrição informada; vazia se não houve.</param>
/// <param name="Status">Completed (concluída), Failed (falhou, veja FailureReason), Pending (em andamento) ou Cancelled (cancelada).</param>
/// <param name="CreatedDate">Quando a transferência foi pedida (UTC).</param>
/// <param name="FinishedDate">Quando terminou (UTC); vazia enquanto estiver pendente.</param>
/// <param name="FailureReason">Motivo da falha; só preenchido quando o Status é Failed.</param>
public record TransferResponse(
    int Id,
    int FromAccountId,
    int ToAccountId,
    decimal Amount,
    string? Description,
    string Status,
    DateTime CreatedDate,
    DateTime? FinishedDate,
    string? FailureReason);
