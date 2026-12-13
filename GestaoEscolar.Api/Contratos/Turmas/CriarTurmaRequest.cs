using System.ComponentModel.DataAnnotations;

namespace GestaoEscolar.Api.Contratos.Turmas;

public sealed record CriarTurmaRequest(
    [Required(ErrorMessage = "Informe o nome da turma.")] string Nome,
    int AnoLetivo
);
    