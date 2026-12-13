using GestaoEscolar.Aplicacao.Notificacoes;
using GestaoEscolar.Infraestrutura.Integracoes;

namespace GestaoEscolar.Infraestrutura.Notificacoes;

public sealed class EmailAdapter(ApiEmailExterna apiEmail): INotificador
{
    public void Enviar(string destinatario, string mensagem)
    {
        apiEmail.SendEmail(destinatario, mensagem);
    }
}