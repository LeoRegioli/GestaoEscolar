using System.Collections.ObjectModel;

namespace GestaoEscolar.Dominio.Avaliacoes;

public class NotasDoBimestre(IList<Nota> notaDasProvas, IList<Nota> notaDosTrabalhos)
{
    public IReadOnlyList<Nota> Provas { get; } = CopiarDuasNotas(notaDasProvas);
    public IReadOnlyList<Nota> Trabalhos { get; } = CopiarDuasNotas(notaDosTrabalhos);


    private static ReadOnlyCollection<Nota> CopiarDuasNotas(IList<Nota> notas)
    {
        ArgumentNullException.ThrowIfNull(notas);

        var copia = notas.ToArray();
        if (copia.Length != 2)
            throw new ArgumentException($"São necessárias exatamente duas notas. Quantidade recebida: {copia.Length}.", nameof(notas));

        if (copia.Any(nota => nota is null))
            throw new ArgumentException("Uma das notas está ausente.", nameof(notas));

        return Array.AsReadOnly(copia);
    }
}