using Centelha.Api.Dtos;

namespace Centelha.Api.Services;

// Define o contrato do modulo de marcas.
public interface IMarcaService
{
    Task<IReadOnlyCollection<MarcaResponse>> ListarAsync(CancellationToken cancellationToken);

    Task<MarcaResponse?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken);

    Task<ResultadoMarca> CriarAsync(CriarMarcaRequest request, CancellationToken cancellationToken);

    Task<ResultadoMarca> AtualizarAsync(Guid id, AtualizarMarcaRequest request, CancellationToken cancellationToken);

    Task<ResultadoMarca> ExcluirAsync(Guid id, CancellationToken cancellationToken);
}
