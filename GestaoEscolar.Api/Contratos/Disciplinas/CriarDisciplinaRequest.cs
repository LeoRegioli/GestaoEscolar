using GestaoEscolar.Dominio.Disciplinas.Enums;
using System.ComponentModel.DataAnnotations;

namespace GestaoEscolar.Api.Contratos.Disciplinas;

public sealed record CriarDisciplinaRequest(
    [Required(ErrorMessage = "Informe o nome da disciplina.")] string Nome,

    [Required(ErrorMessage = "Informa a modalidade da média.")]
    [EnumDataType(typeof(ModalidadeMedia), ErrorMessage = "Modalidade de média inválida.")] ModalidadeMedia? Modalidade
);