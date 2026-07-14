namespace Centelha.Api.Dtos;

// DTO de saida para expor os dados de marca pela API.
public sealed class MarcaResponse
{
    public Guid Id { get; init; }

    public string Nome { get; init; } = string.Empty;

    public string CodigoErp { get; init; } = string.Empty;

    public string Chave { get; init; } = string.Empty;

    public decimal MarkupPadraoColecao { get; init; }

    public decimal MarkupPadraoEstoque { get; init; }

    public decimal ValorMinimoPedido { get; init; }

    public decimal ParcelaMinima { get; init; }

    public int QuantidadeMinima { get; init; }

    public DateTime CriadoEmUtc { get; init; }

    public DateTime? AtualizadoEmUtc { get; init; }
}
