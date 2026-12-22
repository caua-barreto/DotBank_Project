namespace Banco.Dtos.Requests;

/// <summary>Novo celular de um cliente.</summary>
/// <param name="CellNumber">Celular com DDD, com 10 ou 11 dígitos (ex.: (11) 99999-9999).</param>
public record ChangeCellNumberRequest(string CellNumber);
