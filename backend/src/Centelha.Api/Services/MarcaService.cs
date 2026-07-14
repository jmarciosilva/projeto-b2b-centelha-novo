using Centelha.Api.Data;
using Centelha.Api.Dtos;
using Centelha.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Centelha.Api.Services;

// Implementacao do CRUD de marcas usando Entity Framework Core e SQL Server.
public sealed class MarcaService : IMarcaService
{
    private readonly CentelhaDbContext _dbContext;

    public MarcaService(CentelhaDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyCollection<MarcaResponse>> ListarAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.Marcas
            .AsNoTracking()
            .OrderBy(marca => marca.Nome)
            .Select(marca => new MarcaResponse
            {
                Id = marca.Id,
                Nome = marca.Nome,
                CodigoErp = marca.CodigoErp,
                Chave = marca.Chave,
                MarkupPadraoColecao = marca.MarkupPadraoColecao,
                MarkupPadraoEstoque = marca.MarkupPadraoEstoque,
                ValorMinimoPedido = marca.ValorMinimoPedido,
                ParcelaMinima = marca.ParcelaMinima,
                QuantidadeMinima = marca.QuantidadeMinima,
                CriadoEmUtc = marca.CriadoEmUtc,
                AtualizadoEmUtc = marca.AtualizadoEmUtc
            })
            .ToArrayAsync(cancellationToken);
    }

    public async Task<MarcaResponse?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var marca = await _dbContext.Marcas
            .AsNoTracking()
            .FirstOrDefaultAsync(marca => marca.Id == id, cancellationToken);

        return marca is null ? null : MapearParaResponse(marca);
    }

    public async Task<ResultadoMarca> CriarAsync(CriarMarcaRequest request, CancellationToken cancellationToken)
    {
        if (await CodigoErpJaCadastradoAsync(request.CodigoErp, null, cancellationToken))
        {
            return ResultadoMarca.Falha("Ja existe uma marca cadastrada com este codigo ERP.");
        }

        if (await ChaveJaCadastradaAsync(request.Chave, null, cancellationToken))
        {
            return ResultadoMarca.Falha("Ja existe uma marca cadastrada com esta chave.");
        }

        var marca = new Marca
        {
            Nome = request.Nome.Trim(),
            CodigoErp = NormalizarCodigoErp(request.CodigoErp),
            Chave = NormalizarChave(request.Chave),
            MarkupPadraoColecao = request.MarkupPadraoColecao,
            MarkupPadraoEstoque = request.MarkupPadraoEstoque,
            ValorMinimoPedido = request.ValorMinimoPedido,
            ParcelaMinima = request.ParcelaMinima,
            QuantidadeMinima = request.QuantidadeMinima
        };

        _dbContext.Marcas.Add(marca);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return ResultadoMarca.Ok(MapearParaResponse(marca));
    }

    public async Task<ResultadoMarca> AtualizarAsync(Guid id, AtualizarMarcaRequest request, CancellationToken cancellationToken)
    {
        var marca = await _dbContext.Marcas.FirstOrDefaultAsync(marca => marca.Id == id, cancellationToken);

        if (marca is null)
        {
            return ResultadoMarca.Falha("Marca nao encontrada.");
        }

        if (await CodigoErpJaCadastradoAsync(request.CodigoErp, id, cancellationToken))
        {
            return ResultadoMarca.Falha("Ja existe outra marca cadastrada com este codigo ERP.");
        }

        if (await ChaveJaCadastradaAsync(request.Chave, id, cancellationToken))
        {
            return ResultadoMarca.Falha("Ja existe outra marca cadastrada com esta chave.");
        }

        marca.Nome = request.Nome.Trim();
        marca.CodigoErp = NormalizarCodigoErp(request.CodigoErp);
        marca.Chave = NormalizarChave(request.Chave);
        marca.MarkupPadraoColecao = request.MarkupPadraoColecao;
        marca.MarkupPadraoEstoque = request.MarkupPadraoEstoque;
        marca.ValorMinimoPedido = request.ValorMinimoPedido;
        marca.ParcelaMinima = request.ParcelaMinima;
        marca.QuantidadeMinima = request.QuantidadeMinima;
        marca.AtualizadoEmUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return ResultadoMarca.Ok(MapearParaResponse(marca));
    }

    public async Task<ResultadoMarca> ExcluirAsync(Guid id, CancellationToken cancellationToken)
    {
        var marca = await _dbContext.Marcas.FirstOrDefaultAsync(marca => marca.Id == id, cancellationToken);

        if (marca is null)
        {
            return ResultadoMarca.Falha("Marca nao encontrada.");
        }

        var marcaResponse = MapearParaResponse(marca);

        _dbContext.Marcas.Remove(marca);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return ResultadoMarca.Ok(marcaResponse);
    }

    private async Task<bool> CodigoErpJaCadastradoAsync(string codigoErp, Guid? marcaIgnoradaId, CancellationToken cancellationToken)
    {
        var codigoNormalizado = NormalizarCodigoErp(codigoErp);

        return await _dbContext.Marcas.AnyAsync(marca =>
            marca.CodigoErp == codigoNormalizado &&
            (!marcaIgnoradaId.HasValue || marca.Id != marcaIgnoradaId.Value),
            cancellationToken);
    }

    private async Task<bool> ChaveJaCadastradaAsync(string chave, Guid? marcaIgnoradaId, CancellationToken cancellationToken)
    {
        var chaveNormalizada = NormalizarChave(chave);

        return await _dbContext.Marcas.AnyAsync(marca =>
            marca.Chave == chaveNormalizada &&
            (!marcaIgnoradaId.HasValue || marca.Id != marcaIgnoradaId.Value),
            cancellationToken);
    }

    private static string NormalizarCodigoErp(string codigoErp)
    {
        return codigoErp.Trim().ToUpperInvariant();
    }

    private static string NormalizarChave(string chave)
    {
        return chave.Trim().ToLowerInvariant();
    }

    private static MarcaResponse MapearParaResponse(Marca marca)
    {
        return new MarcaResponse
        {
            Id = marca.Id,
            Nome = marca.Nome,
            CodigoErp = marca.CodigoErp,
            Chave = marca.Chave,
            MarkupPadraoColecao = marca.MarkupPadraoColecao,
            MarkupPadraoEstoque = marca.MarkupPadraoEstoque,
            ValorMinimoPedido = marca.ValorMinimoPedido,
            ParcelaMinima = marca.ParcelaMinima,
            QuantidadeMinima = marca.QuantidadeMinima,
            CriadoEmUtc = marca.CriadoEmUtc,
            AtualizadoEmUtc = marca.AtualizadoEmUtc
        };
    }
}
