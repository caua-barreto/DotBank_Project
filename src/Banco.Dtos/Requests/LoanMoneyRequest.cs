namespace Banco.Dtos.Requests;

// pegar ou pagar empréstimo: qual conta e quanto
public record LoanMoneyRequest(
    int AccountId,
    decimal Amount);
