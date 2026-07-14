using Centelha.Api.Dtos;

namespace Centelha.Api.Services;

// Padroniza o retorno das operacoes do servico sem acoplar a camada de dominio ao HTTP.
public sealed class ResultadoUsuario
{
    private ResultadoUsuario(bool sucesso, UsuarioResponse? usuario, string? erro)
    {
        Sucesso = sucesso;
        Usuario = usuario;
        Erro = erro;
    }

    public bool Sucesso { get; }

    public UsuarioResponse? Usuario { get; }

    public string? Erro { get; }

    public static ResultadoUsuario Ok(UsuarioResponse usuario)
    {
        return new ResultadoUsuario(true, usuario, null);
    }

    public static ResultadoUsuario Falha(string erro)
    {
        return new ResultadoUsuario(false, null, erro);
    }
}
