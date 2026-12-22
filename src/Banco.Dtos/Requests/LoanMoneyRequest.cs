namespace Banco.Dtos.Requests;

/// <summary>Pegar ou pagar um empréstimo: qual conta movimenta o dinheiro e quanto.</summary>
/// <param name="AccountId">ID da conta que recebe (ao pegar) ou paga (ao pagar). Precisa ser do mesmo cliente do empréstimo.</param>
/// <param name="Amount">Valor em reais, maior que zero e com no máximo 2 casas decimais.</param>
public record LoanMoneyRequest(
    int AccountId,
    decimal Amount);
