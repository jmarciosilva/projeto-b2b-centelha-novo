using System.ComponentModel.DataAnnotations;
using Centelha.Api.Models;

namespace Centelha.Api.Dtos;

// DTO usado para validar os dados enviados na criacao de um usuario.
public sealed class CriarUsuarioRequest
{
    [Required(ErrorMessage = "O login e obrigatorio.")]
    [RegularExpression("^[a-zA-Z0-9._-]+$", ErrorMessage = "O login deve conter apenas letras, numeros, ponto, hifen ou underline.")]
    [StringLength(80, MinimumLength = 3, ErrorMessage = "O login deve ter entre 3 e 80 caracteres.")]
    public string Login { get; init; } = string.Empty;

    [Required(ErrorMessage = "O nome e obrigatorio.")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 150 caracteres.")]
    public string Nome { get; init; } = string.Empty;

    [Required(ErrorMessage = "O email e obrigatorio.")]
    [EmailAddress(ErrorMessage = "O email informado nao e valido.")]
    [StringLength(200, ErrorMessage = "O email deve ter no maximo 200 caracteres.")]
    public string Email { get; init; } = string.Empty;

    [Required(ErrorMessage = "O telefone celular e obrigatorio.")]
    [Phone(ErrorMessage = "O telefone celular informado nao e valido.")]
    [StringLength(20, ErrorMessage = "O telefone celular deve ter no maximo 20 caracteres.")]
    public string TelefoneCelular { get; init; } = string.Empty;

    [Required(ErrorMessage = "O tipo de usuario e obrigatorio.")]
    public TipoUsuario TipoUsuario { get; init; }

    [Required(ErrorMessage = "A situacao do usuario e obrigatoria.")]
    public SituacaoUsuario Situacao { get; init; } = SituacaoUsuario.Ativo;
}
