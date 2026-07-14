using System.ComponentModel.DataAnnotations;

namespace Centelha.Api.Dtos;

// DTO usado para validar os dados enviados na atualizacao completa de uma marca.
public sealed class AtualizarMarcaRequest
{
    [Required(ErrorMessage = "O nome da marca e obrigatorio.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "O nome da marca deve ter entre 2 e 120 caracteres.")]
    public string Nome { get; init; } = string.Empty;

    [Required(ErrorMessage = "O codigo ERP e obrigatorio.")]
    [StringLength(40, MinimumLength = 2, ErrorMessage = "O codigo ERP deve ter entre 2 e 40 caracteres.")]
    public string CodigoErp { get; init; } = string.Empty;

    [Required(ErrorMessage = "A chave da marca e obrigatoria.")]
    [RegularExpression("^[a-zA-Z0-9_-]+$", ErrorMessage = "A chave deve conter apenas letras, numeros, hifen ou underline.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "A chave deve ter entre 2 e 80 caracteres.")]
    public string Chave { get; init; } = string.Empty;

    [Range(0, 9999, ErrorMessage = "O markup padrao da colecao deve ser maior ou igual a zero.")]
    public decimal MarkupPadraoColecao { get; init; }

    [Range(0, 9999, ErrorMessage = "O markup padrao do estoque deve ser maior ou igual a zero.")]
    public decimal MarkupPadraoEstoque { get; init; }

    [Range(0, 999999999, ErrorMessage = "O valor minimo de pedido deve ser maior ou igual a zero.")]
    public decimal ValorMinimoPedido { get; init; }

    [Range(0, 999999999, ErrorMessage = "A parcela minima deve ser maior ou igual a zero.")]
    public decimal ParcelaMinima { get; init; }

    [Range(0, 999999, ErrorMessage = "A quantidade minima deve ser maior ou igual a zero.")]
    public int QuantidadeMinima { get; init; }
}
