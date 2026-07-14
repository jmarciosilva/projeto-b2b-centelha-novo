using Centelha.Api.Dtos;
using Centelha.Api.Data;
using Centelha.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Centelha.Api.Services;

// Implementacao do cadastro de usuarios usando Entity Framework Core e SQL Server.
public sealed class UsuarioService : IUsuarioService
{
    private readonly CentelhaDbContext _dbContext;

    public UsuarioService(CentelhaDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyCollection<UsuarioResponse>> ListarAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.Usuarios
            .AsNoTracking()
            .OrderBy(usuario => usuario.Nome)
            .Select(usuario => new UsuarioResponse
            {
                Id = usuario.Id,
                Login = usuario.Login,
                Nome = usuario.Nome,
                Email = usuario.Email,
                TelefoneCelular = usuario.TelefoneCelular,
                TipoUsuario = usuario.TipoUsuario,
                Situacao = usuario.Situacao,
                CriadoEmUtc = usuario.CriadoEmUtc,
                AtualizadoEmUtc = usuario.AtualizadoEmUtc
            })
            .ToArrayAsync(cancellationToken);
    }

    public async Task<UsuarioResponse?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var usuario = await _dbContext.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(usuario => usuario.Id == id, cancellationToken);

        return usuario is null ? null : MapearParaResponse(usuario);
    }

    public async Task<ResultadoUsuario> CriarAsync(CriarUsuarioRequest request, CancellationToken cancellationToken)
    {
        if (await LoginJaCadastradoAsync(request.Login, null, cancellationToken))
        {
            return ResultadoUsuario.Falha("Ja existe um usuario cadastrado com este login.");
        }

        if (await EmailJaCadastradoAsync(request.Email, null, cancellationToken))
        {
            return ResultadoUsuario.Falha("Ja existe um usuario cadastrado com este email.");
        }

        var usuario = new Usuario
        {
            Login = NormalizarLogin(request.Login),
            Nome = request.Nome.Trim(),
            Email = NormalizarEmail(request.Email),
            TelefoneCelular = request.TelefoneCelular.Trim(),
            TipoUsuario = request.TipoUsuario,
            Situacao = request.Situacao
        };

        _dbContext.Usuarios.Add(usuario);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return ResultadoUsuario.Ok(MapearParaResponse(usuario));
    }

    public async Task<ResultadoUsuario> AtualizarAsync(Guid id, AtualizarUsuarioRequest request, CancellationToken cancellationToken)
    {
        var usuario = await _dbContext.Usuarios.FirstOrDefaultAsync(usuario => usuario.Id == id, cancellationToken);

        if (usuario is null)
        {
            return ResultadoUsuario.Falha("Usuario nao encontrado.");
        }

        if (await LoginJaCadastradoAsync(request.Login, id, cancellationToken))
        {
            return ResultadoUsuario.Falha("Ja existe outro usuario cadastrado com este login.");
        }

        if (await EmailJaCadastradoAsync(request.Email, id, cancellationToken))
        {
            return ResultadoUsuario.Falha("Ja existe outro usuario cadastrado com este email.");
        }

        usuario.Login = NormalizarLogin(request.Login);
        usuario.Nome = request.Nome.Trim();
        usuario.Email = NormalizarEmail(request.Email);
        usuario.TelefoneCelular = request.TelefoneCelular.Trim();
        usuario.TipoUsuario = request.TipoUsuario;
        usuario.Situacao = request.Situacao;
        usuario.AtualizadoEmUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return ResultadoUsuario.Ok(MapearParaResponse(usuario));
    }

    public async Task<ResultadoUsuario> AtualizarSituacaoAsync(Guid id, AtualizarSituacaoUsuarioRequest request, CancellationToken cancellationToken)
    {
        var usuario = await _dbContext.Usuarios.FirstOrDefaultAsync(usuario => usuario.Id == id, cancellationToken);

        if (usuario is null)
        {
            return ResultadoUsuario.Falha("Usuario nao encontrado.");
        }

        usuario.Situacao = request.Situacao;
        usuario.AtualizadoEmUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return ResultadoUsuario.Ok(MapearParaResponse(usuario));
    }

    public async Task<ResultadoUsuario> ExcluirAsync(Guid id, CancellationToken cancellationToken)
    {
        var usuario = await _dbContext.Usuarios.FirstOrDefaultAsync(usuario => usuario.Id == id, cancellationToken);

        if (usuario is null)
        {
            return ResultadoUsuario.Falha("Usuario nao encontrado.");
        }

        var usuarioResponse = MapearParaResponse(usuario);

        _dbContext.Usuarios.Remove(usuario);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return ResultadoUsuario.Ok(usuarioResponse);
    }

    private async Task<bool> EmailJaCadastradoAsync(string email, Guid? usuarioIgnoradoId, CancellationToken cancellationToken)
    {
        var emailNormalizado = NormalizarEmail(email);

        return await _dbContext.Usuarios.AnyAsync(usuario =>
            usuario.Email == emailNormalizado &&
            (!usuarioIgnoradoId.HasValue || usuario.Id != usuarioIgnoradoId.Value),
            cancellationToken);
    }

    private async Task<bool> LoginJaCadastradoAsync(string login, Guid? usuarioIgnoradoId, CancellationToken cancellationToken)
    {
        var loginNormalizado = NormalizarLogin(login);

        return await _dbContext.Usuarios.AnyAsync(usuario =>
            usuario.Login == loginNormalizado &&
            (!usuarioIgnoradoId.HasValue || usuario.Id != usuarioIgnoradoId.Value),
            cancellationToken);
    }

    private static string NormalizarEmail(string email)
    {
        return email.Trim().ToLowerInvariant();
    }

    private static string NormalizarLogin(string login)
    {
        return login.Trim().ToLowerInvariant();
    }

    private static UsuarioResponse MapearParaResponse(Usuario usuario)
    {
        return new UsuarioResponse
        {
            Id = usuario.Id,
            Login = usuario.Login,
            Nome = usuario.Nome,
            Email = usuario.Email,
            TelefoneCelular = usuario.TelefoneCelular,
            TipoUsuario = usuario.TipoUsuario,
            Situacao = usuario.Situacao,
            CriadoEmUtc = usuario.CriadoEmUtc,
            AtualizadoEmUtc = usuario.AtualizadoEmUtc
        };
    }
}
