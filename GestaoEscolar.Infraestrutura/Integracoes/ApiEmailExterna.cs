namespace GestaoEscolar.Infraestrutura.Integracoes;

public sealed class ApiEmailExterna
{
    public void SendEmail(string emailAddress, string body)
    {
        Console.WriteLine($"[API EXTERNA] Destinatário: {emailAddress}");
        Console.WriteLine($"[API EXTERNA] Mensagem: {body}");
    }
}