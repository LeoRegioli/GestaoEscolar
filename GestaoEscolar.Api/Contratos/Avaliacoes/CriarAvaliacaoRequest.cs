using System.ComponentModel.DataAnnotations;
using GestaoEscolar.Dominio.Avaliacoes.Enums;

namespace GestaoEscolar.Api.Contratos.Avaliacoes;

public sealed class CriarAvaliacaoRequest
{
    [Required]
    public string Titulo { get; init; } = string.Empty;

    [Required, EnumDataType(typeof(CategoriaAvaliacao))]
    public CategoriaAvaliacao? Categoria { get; init; }

    [Required, EnumDataType(typeof(Bimestre))]
    public Bimestre? Bimestre { get; init; }
}