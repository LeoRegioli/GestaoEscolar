using GestaoEscolar.Dominio.Excecoes;
using Microsoft.AspNetCore.Diagnostics;

namespace GestaoEscolar.Api.Excecoes;

public static class TratadorDeExcecoes
{
    public static Task TratarAsync(HttpContext contexto)
    {
        var excecao = contexto.Features.Get<IExceptionHandlerFeature>()?.Error;
        var resposta = CriarResposta(excecao);
        return resposta.ExecuteAsync(contexto);
    }

    private static IResult CriarResposta(Exception? excecao)
    {
        return excecao switch
        {
            RecursoNaoEncontradoException erro =>
                Results.Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Recurso não encontrado.",
                    detail: erro.Message),

            ValidacaoNegocioException erro =>
                Results.Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Dados inválidos.",
                    detail: erro.Message),

            ConflitoNegocioException erro =>
                Results.Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: "Conflito de negócio.",
                    detail: erro.Message),

            _ => Results.Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Erro interno.",
                detail: "Ocorreu um erro inesperado.")
        };
    }
}