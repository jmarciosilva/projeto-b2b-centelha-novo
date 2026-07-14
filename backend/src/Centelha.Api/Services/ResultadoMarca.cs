using Centelha.Api.Dtos;

namespace Centelha.Api.Services;

// Padroniza o retorno das operacoes de marca sem acoplar a regra de negocio ao HTTP.
public sealed class ResultadoMarca
{
    private ResultadoMarca(bool sucesso, MarcaResponse? marca, string? erro)
    {
        Sucesso = sucesso;
        Marca = marca;
        Erro = erro;
    }

    public bool Sucesso { get; }

    public MarcaResponse? Marca { get; }

    public string? Erro { get; }

    public static ResultadoMarca Ok(MarcaResponse marca)
    {
        return new ResultadoMarca(true, marca, null);
    }

    public static ResultadoMarca Falha(string erro)
    {
        return new ResultadoMarca(false, null, erro);
    }
}
