namespace GestaoEscolar.Dominio.Avaliacoes;

public sealed record Nota(decimal Valor)
{
    public decimal Valor { get; private set; } = Valor is >= 0 and <= 10 ? Valor : throw new ArgumentOutOfRangeException(nameof(Valor), "A nota deve estar entre 0 e 10.");

}