using Banco.Interface.Enums;

namespace Banco.Application.Features.Investments;

// Preço de 1 unidade de cada ativo, lido do configs.json
public record TicketOptions
{
    public decimal Cdb { get; init; }
    public decimal Dollar { get; init; }
    public decimal Btc { get; init; }

    public decimal PriceOf(TicketType type) => type switch
    {
        TicketType.Cdb => Cdb,
        TicketType.Dollar => Dollar,
        TicketType.Btc => Btc,
        _ => throw new ArgumentException("Tipo de investimento inválido.")
    };
}
