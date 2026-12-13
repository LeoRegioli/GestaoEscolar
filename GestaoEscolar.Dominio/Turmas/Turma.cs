namespace GestaoEscolar.Dominio.Turmas;

public sealed class Turma(string nome, int anoLetivo)
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Nome { get; } = !string.IsNullOrWhiteSpace(nome) ? nome : throw new ArgumentException("Informe o nome da turma.", nameof(nome));
    public int AnoLetivo { get; } = anoLetivo;
}
