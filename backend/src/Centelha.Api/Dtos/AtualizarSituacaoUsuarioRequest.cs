using System.ComponentModel.DataAnnotations;
using Centelha.Api.Models;

namespace Centelha.Api.Dtos;

// DTO usado para ativar ou inativar um usuario sem alterar os demais campos.
public sealed class AtualizarSituacaoUsuarioRequest
{
    [Required(ErrorMessage = "A situacao do usuario e obrigatoria.")]
    public SituacaoUsuario Situacao { get; init; }
}
