namespace GestaoEscolar.Dominio.Avaliacoes;

public sealed class LancamentoDeNota(Guid alunoId, Nota nota)
{
    public Guid AlunoId { get; } = alunoId;
    public Nota Nota { get; private set; } = nota ?? throw new ArgumentNullException(nameof(nota));

    public void CorrigirNota(Nota novaNota)
    {
        ArgumentNullException.ThrowIfNull(novaNota);
        Nota = novaNota;
    }
}