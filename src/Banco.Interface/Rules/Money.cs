namespace Banco.Interface.Rules;

// Regras de dinheiro usadas pelas entidades
public static class Money
{
    // Valores em reais têm no máximo 2 casas decimais (centavos).
    // 10.45 passa; 10.456 e 0.004 são recusados, em vez de serem arredondados sem aviso
    public static void CheckCents(decimal value, string paramName)
    {
        if (value != Math.Round(value, 2))
            throw new ArgumentException("O valor deve ter no máximo 2 casas decimais.", paramName);
    }
}
