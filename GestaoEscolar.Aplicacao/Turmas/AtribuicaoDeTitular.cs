using GestaoEscolar.Dominio.Turmas;

namespace GestaoEscolar.Aplicacao.Turmas;

public sealed record AtribuicaoDeTitular(ChaveOferta Oferta, Guid ProfessorId);