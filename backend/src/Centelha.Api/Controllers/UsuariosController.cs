using Centelha.Api.Dtos;
using Centelha.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Centelha.Api.Controllers;

// Controller MVC responsavel pelos endpoints administrativos de usuarios.
[ApiController]
[Route("api/usuarios")]
public sealed class UsuariosController : ControllerBase
{
    private readonly IUsuarioService _usuarioService;

    public UsuariosController(IUsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<UsuarioResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(CancellationToken cancellationToken)
    {
        return Ok(await _usuarioService.ListarAsync(cancellationToken));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterPorId(Guid id, CancellationToken cancellationToken)
    {
        var usuario = await _usuarioService.ObterPorIdAsync(id, cancellationToken);

        return usuario is null ? NotFound() : Ok(usuario);
    }

    [HttpPost]
    [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Criar([FromBody] CriarUsuarioRequest request, CancellationToken cancellationToken)
    {
        var resultado = await _usuarioService.CriarAsync(request, cancellationToken);

        if (!resultado.Sucesso || resultado.Usuario is null)
        {
            return BadRequest(new { mensagem = resultado.Erro });
        }

        return CreatedAtAction(nameof(ObterPorId), new { id = resultado.Usuario.Id }, resultado.Usuario);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Atualizar(Guid id, [FromBody] AtualizarUsuarioRequest request, CancellationToken cancellationToken)
    {
        var resultado = await _usuarioService.AtualizarAsync(id, request, cancellationToken);

        if (resultado.Sucesso && resultado.Usuario is not null)
        {
            return Ok(resultado.Usuario);
        }

        return resultado.Erro == "Usuario nao encontrado."
            ? NotFound(new { mensagem = resultado.Erro })
            : BadRequest(new { mensagem = resultado.Erro });
    }

    [HttpPatch("{id:guid}/situacao")]
    [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AtualizarSituacao(Guid id, [FromBody] AtualizarSituacaoUsuarioRequest request, CancellationToken cancellationToken)
    {
        var resultado = await _usuarioService.AtualizarSituacaoAsync(id, request, cancellationToken);

        if (!resultado.Sucesso || resultado.Usuario is null)
        {
            return NotFound(new { mensagem = resultado.Erro });
        }

        return Ok(resultado.Usuario);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Excluir(Guid id, CancellationToken cancellationToken)
    {
        var resultado = await _usuarioService.ExcluirAsync(id, cancellationToken);

        if (!resultado.Sucesso)
        {
            return NotFound(new { mensagem = resultado.Erro });
        }

        return NoContent();
    }
}
