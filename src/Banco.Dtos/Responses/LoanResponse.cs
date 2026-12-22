namespace Banco.Dtos.Responses;

/// <summary>O empréstimo de um cliente: limite, dívida e situação.</summary>
/// <param name="Id">Identificador gerado pelo sistema.</param>
/// <param name="CustomerId">ID do cliente dono do empréstimo.</param>
/// <param name="CreditLimit">Valor máximo que pode ser emprestado, em reais.</param>
/// <param name="Debt">Dívida já registrada, em reais (os juros pendentes ainda não estão somados).</param>
/// <param name="CurrentDebt">Dívida de hoje, em reais, já com os juros dos meses pendentes. É o valor a pagar.</param>
/// <param name="Status">Inactive (sem dívida), Active (com dívida) ou Blocked (bloqueado: não pode pegar mais, mas pode pagar).</param>
/// <param name="Rate">Juros compostos ao mês, em fração: 0.02 = 2%. Zero enquanto não há dívida.</param>
/// <param name="StartDate">Quando a dívida começou (UTC); vazia sem dívida.</param>
/// <param name="LastInterestDate">Até quando os juros já foram cobrados (UTC); vazia sem dívida.</param>
public record LoanResponse(
    int Id,
    int CustomerId,
    decimal CreditLimit,
    decimal Debt,
    decimal CurrentDebt,
    string Status,
    decimal Rate,
    DateTime? StartDate,
    DateTime? LastInterestDate);
