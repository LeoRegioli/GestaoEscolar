namespace GestaoEscolar.Aplicacao.Notificacoes;

public interface INotificador
{
    void Enviar(string destinatario, string mensagem);
}