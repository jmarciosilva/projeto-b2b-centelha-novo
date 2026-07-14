using Centelha.Api.Dtos;

namespace Centelha.Api.Services;

// Define o contrato do modulo de usuarios e facilita a troca da persistencia no futuro.
public interface IUsuarioService
{
    Task<IReadOnlyCollection<UsuarioResponse>> ListarAsync(CancellationToken cancellationToken);

    Task<UsuarioResponse?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken);

    Task<ResultadoUsuario> CriarAsync(CriarUsuarioRequest request, CancellationToken cancellationToken);

    Task<ResultadoUsuario> AtualizarAsync(Guid id, AtualizarUsuarioRequest request, CancellationToken cancellationToken);

    Task<ResultadoUsuario> AtualizarSituacaoAsync(Guid id, AtualizarSituacaoUsuarioRequest request, CancellationToken cancellationToken);

    Task<ResultadoUsuario> ExcluirAsync(Guid id, CancellationToken cancellationToken);
}
