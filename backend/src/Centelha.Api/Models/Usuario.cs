namespace Centelha.Api.Models;

// Entidade principal de usuario usada pelo modulo administrativo inicial.
public sealed class Usuario
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public string Login { get; set; } = string.Empty;

    public string Nome { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string TelefoneCelular { get; set; } = string.Empty;

    public TipoUsuario TipoUsuario { get; set; }

    public SituacaoUsuario Situacao { get; set; } = SituacaoUsuario.Ativo;

    public DateTime CriadoEmUtc { get; init; } = DateTime.UtcNow;

    public DateTime? AtualizadoEmUtc { get; set; }
}
