using Centelha.Api.Models;

namespace Centelha.Api.Dtos;

// DTO de saida para evitar expor detalhes internos da entidade diretamente pela API.
public sealed class UsuarioResponse
{
    public Guid Id { get; init; }

    public string Login { get; init; } = string.Empty;

    public string Nome { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public string TelefoneCelular { get; init; } = string.Empty;

    public TipoUsuario TipoUsuario { get; init; }

    public SituacaoUsuario Situacao { get; init; }

    public DateTime CriadoEmUtc { get; init; }

    public DateTime? AtualizadoEmUtc { get; init; }
}
