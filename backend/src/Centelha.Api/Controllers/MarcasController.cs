using Centelha.Api.Dtos;
using Centelha.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Centelha.Api.Controllers;

// Controller MVC responsavel pelos endpoints administrativos de marcas.
[ApiController]
[Route("api/marcas")]
public sealed class MarcasController : ControllerBase
{
    private readonly IMarcaService _marcaService;

    public MarcasController(IMarcaService marcaService)
    {
        _marcaService = marcaService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<MarcaResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(CancellationToken cancellationToken)
    {
        return Ok(await _marcaService.ListarAsync(cancellationToken));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(MarcaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterPorId(Guid id, CancellationToken cancellationToken)
    {
        var marca = await _marcaService.ObterPorIdAsync(id, cancellationToken);

        return marca is null ? NotFound() : Ok(marca);
    }

    [HttpPost]
    [ProducesResponseType(typeof(MarcaResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Criar([FromBody] CriarMarcaRequest request, CancellationToken cancellationToken)
    {
        var resultado = await _marcaService.CriarAsync(request, cancellationToken);

        if (!resultado.Sucesso || resultado.Marca is null)
        {
            return BadRequest(new { mensagem = resultado.Erro });
        }

        return CreatedAtAction(nameof(ObterPorId), new { id = resultado.Marca.Id }, resultado.Marca);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(MarcaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Atualizar(Guid id, [FromBody] AtualizarMarcaRequest request, CancellationToken cancellationToken)
    {
        var resultado = await _marcaService.AtualizarAsync(id, request, cancellationToken);

        if (resultado.Sucesso && resultado.Marca is not null)
        {
            return Ok(resultado.Marca);
        }

        return resultado.Erro == "Marca nao encontrada."
            ? NotFound(new { mensagem = resultado.Erro })
            : BadRequest(new { mensagem = resultado.Erro });
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Excluir(Guid id, CancellationToken cancellationToken)
    {
        var resultado = await _marcaService.ExcluirAsync(id, cancellationToken);

        if (!resultado.Sucesso)
        {
            return NotFound(new { mensagem = resultado.Erro });
        }

        return NoContent();
    }
}
