using Centelha.Api.Data;
using Centelha.Api.Dtos;
using Centelha.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace Centelha.Api.Tests;

// Testes das regras iniciais do cadastro administrativo de marcas.
public sealed class MarcaServiceTests
{
    [Fact]
    public async Task Criar_DeveCadastrarMarca_QuandoChaveECodigoErpNaoExistem()
    {
        await using var dbContext = CriarDbContext();
        var service = new MarcaService(dbContext);

        var resultado = await service.CriarAsync(CriarRequestPadrao(), CancellationToken.None);

        Assert.True(resultado.Sucesso);
        Assert.NotNull(resultado.Marca);
        Assert.Equal("kipling", resultado.Marca.Chave);
        Assert.Equal("KIP001", resultado.Marca.CodigoErp);
    }

    [Fact]
    public async Task Criar_DeveRecusarChaveDuplicada()
    {
        await using var dbContext = CriarDbContext();
        var service = new MarcaService(dbContext);

        await service.CriarAsync(CriarRequestPadrao(), CancellationToken.None);
        var resultado = await service.CriarAsync(
            CriarRequestPadrao(nome: "Kipling Brasil", codigoErp: "KIP002", chave: "KIPLING"),
            CancellationToken.None);

        Assert.False(resultado.Sucesso);
        Assert.Equal("Ja existe uma marca cadastrada com esta chave.", resultado.Erro);
    }

    private static CentelhaDbContext CriarDbContext()
    {
        var options = new DbContextOptionsBuilder<CentelhaDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new CentelhaDbContext(options);
    }

    private static CriarMarcaRequest CriarRequestPadrao(
        string nome = "Kipling",
        string codigoErp = "KIP001",
        string chave = "kipling")
    {
        return new CriarMarcaRequest
        {
            Nome = nome,
            CodigoErp = codigoErp,
            Chave = chave,
            MarkupPadraoColecao = 2.5m,
            MarkupPadraoEstoque = 2.1m,
            ValorMinimoPedido = 1000m,
            ParcelaMinima = 250m,
            QuantidadeMinima = 12
        };
    }
}
