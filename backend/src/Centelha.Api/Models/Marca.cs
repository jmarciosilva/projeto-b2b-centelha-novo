namespace Centelha.Api.Models;

// Entidade que representa uma marca operada dentro do hub comercial multimarca.
public sealed class Marca
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public string Nome { get; set; } = string.Empty;

    public string CodigoErp { get; set; } = string.Empty;

    public string Chave { get; set; } = string.Empty;

    public decimal MarkupPadraoColecao { get; set; }

    public decimal MarkupPadraoEstoque { get; set; }

    public decimal ValorMinimoPedido { get; set; }

    public decimal ParcelaMinima { get; set; }

    public int QuantidadeMinima { get; set; }

    public DateTime CriadoEmUtc { get; init; } = DateTime.UtcNow;

    public DateTime? AtualizadoEmUtc { get; set; }
}
