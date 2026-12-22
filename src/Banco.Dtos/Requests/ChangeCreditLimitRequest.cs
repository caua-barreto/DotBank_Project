namespace Banco.Dtos.Requests;

/// <summary>Novo limite de crédito de uma conta.</summary>
/// <param name="CreditLimit">Novo limite em reais. Não pode ser negativo nem menor do que a parte do limite que a conta já está usando.</param>
public record ChangeCreditLimitRequest(decimal CreditLimit);
