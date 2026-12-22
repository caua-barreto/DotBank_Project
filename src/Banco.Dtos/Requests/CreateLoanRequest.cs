namespace Banco.Dtos.Requests;

/// <summary>Dados para abrir o limite de empréstimo de um cliente. Não movimenta dinheiro: o valor só é emprestado depois, em /take.</summary>
/// <param name="CustomerId">ID do cliente. O cliente precisa existir.</param>
/// <param name="CreditLimit">Valor máximo que o cliente poderá pegar emprestado, em reais. Não pode ser negativo.</param>
public record CreateLoanRequest(
    int CustomerId,
    decimal CreditLimit);
