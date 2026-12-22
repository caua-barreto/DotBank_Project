namespace Banco.Dtos.Requests;

/// <summary>Dados para abrir o empréstimo de um cliente. O limite não é informado: vem do padrão do banco. Não movimenta dinheiro: o valor só é emprestado depois, em /take.</summary>
/// <param name="CustomerId">ID do cliente. O cliente precisa existir.</param>
public record CreateLoanRequest(
    int CustomerId);
