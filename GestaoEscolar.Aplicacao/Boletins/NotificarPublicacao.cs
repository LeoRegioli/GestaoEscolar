using GestaoEscolar.Aplicacao.Notificacoes;
using GestaoEscolar.Aplicacao.Usuarios;
using GestaoEscolar.Dominio.Boletins;

namespace GestaoEscolar.Aplicacao.Boletins;

public sealed class NotificarPublicacao(IRepositorioUsuarios usuarios, INotificador notificador)
{
    public async Task ExecutarAsync(Boletim boletim, CancellationToken cancellationToken)
    {
        var aluno = await usuarios.ObterPorIdAsync(boletim.AlunoId, cancellationToken);

        if (aluno is null)
            return;

        var mensagem = $"Seu boletim do {boletim.Bimestre} " +
                       $"bimestre de {boletim.AnoLetivo} foi publicado.";

        notificador.Enviar(aluno.Email, mensagem);
    }
}