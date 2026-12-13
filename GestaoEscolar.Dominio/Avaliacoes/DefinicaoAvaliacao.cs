using GestaoEscolar.Dominio.Avaliacoes.Enums;

namespace GestaoEscolar.Dominio.Avaliacoes;

public sealed class DefinicaoAvaliacao
{
    public required string Titulo
    {
        get;
        init
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            field = value;
        }
    }
    public required CategoriaAvaliacao Categoria
    {
        get;
        init { field = Enum.IsDefined(value) ? value : throw new ArgumentException("Categoria Inválida."); }
    }
    public required Bimestre Bimestre
    {
        get;
        init { field = Enum.IsDefined(value) ? value : throw new ArgumentException("Bimestre Inválido."); }
    }
}