using Centelha.Api.Data;
using Centelha.Api.Dtos;
using Centelha.Api.Models;
using Centelha.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace Centelha.Api.Tests;

// Testes das regras iniciais do cadastro administrativo de usuarios.
public sealed class UsuarioServiceTests
{
    [Fact]
    public async Task Criar_DeveCadastrarUsuario_QuandoEmailNaoExiste()
    {
        await using var dbContext = CriarDbContext();
        var service = new UsuarioService(dbContext);
        var request = CriarRequestPadrao();

        var resultado = await service.CriarAsync(request, CancellationToken.None);

        Assert.True(resultado.Sucesso);
        Assert.NotNull(resultado.Usuario);
        Assert.Equal("rep.teste", resultado.Usuario.Login);
        Assert.Equal("usuario.teste@grupoaste.com.br", resultado.Usuario.Email);
        Assert.Equal(TipoUsuario.Admin, resultado.Usuario.TipoUsuario);
        Assert.Equal(SituacaoUsuario.Ativo, resultado.Usuario.Situacao);
    }

    [Fact]
    public async Task Criar_DeveRecusarEmailDuplicado()
    {
        await using var dbContext = CriarDbContext();
        var service = new UsuarioService(dbContext);

        await service.CriarAsync(CriarRequestPadrao(), CancellationToken.None);
        var resultado = await service.CriarAsync(
            CriarRequestPadrao(login: "rep.outro", email: "USUARIO.TESTE@GRUPOASTE.COM.BR"),
            CancellationToken.None);

        Assert.False(resultado.Sucesso);
        Assert.Equal("Ja existe um usuario cadastrado com este email.", resultado.Erro);
    }

    [Fact]
    public async Task Criar_DeveRecusarLoginDuplicado()
    {
        await using var dbContext = CriarDbContext();
        var service = new UsuarioService(dbContext);

        await service.CriarAsync(CriarRequestPadrao(), CancellationToken.None);
        var resultado = await service.CriarAsync(
            CriarRequestPadrao(login: "REP.TESTE", email: "outro.usuario@grupoaste.com.br"),
            CancellationToken.None);

        Assert.False(resultado.Sucesso);
        Assert.Equal("Ja existe um usuario cadastrado com este login.", resultado.Erro);
    }

    [Fact]
    public async Task AtualizarSituacao_DeveInativarUsuarioExistente()
    {
        await using var dbContext = CriarDbContext();
        var service = new UsuarioService(dbContext);
        var usuarioCriado = (await service.CriarAsync(CriarRequestPadrao(), CancellationToken.None)).Usuario!;

        var resultado = await service.AtualizarSituacaoAsync(
            usuarioCriado.Id,
            new AtualizarSituacaoUsuarioRequest { Situacao = SituacaoUsuario.Inativo },
            CancellationToken.None);

        Assert.True(resultado.Sucesso);
        Assert.Equal(SituacaoUsuario.Inativo, resultado.Usuario!.Situacao);
        Assert.NotNull(resultado.Usuario.AtualizadoEmUtc);
    }

    [Fact]
    public async Task Atualizar_DeveRetornarFalha_QuandoUsuarioNaoExiste()
    {
        await using var dbContext = CriarDbContext();
        var service = new UsuarioService(dbContext);

        var resultado = await service.AtualizarAsync(Guid.NewGuid(), new AtualizarUsuarioRequest
        {
            Login = "rep.inexistente",
            Nome = "Usuario Inexistente",
            Email = "inexistente@grupoaste.com.br",
            TelefoneCelular = "11999999999",
            TipoUsuario = TipoUsuario.Representante,
            Situacao = SituacaoUsuario.Ativo
        }, CancellationToken.None);

        Assert.False(resultado.Sucesso);
        Assert.Equal("Usuario nao encontrado.", resultado.Erro);
    }

    private static CentelhaDbContext CriarDbContext()
    {
        var options = new DbContextOptionsBuilder<CentelhaDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new CentelhaDbContext(options);
    }

    private static CriarUsuarioRequest CriarRequestPadrao(
        string login = "rep.teste",
        string email = "usuario.teste@grupoaste.com.br")
    {
        return new CriarUsuarioRequest
        {
            Login = login,
            Nome = "Usuario Teste",
            Email = email,
            TelefoneCelular = "11999999999",
            TipoUsuario = TipoUsuario.Admin,
            Situacao = SituacaoUsuario.Ativo
        };
    }
}
