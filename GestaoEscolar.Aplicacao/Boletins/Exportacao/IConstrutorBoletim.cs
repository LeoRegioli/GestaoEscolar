using GestaoEscolar.Dominio.Boletins;

namespace GestaoEscolar.Aplicacao.Boletins.Exportacao;

public interface IConstrutorBoletim
{
    void Iniciar(Boletim boletim);
    void AdicionarDisciplina(ResultadoDisciplina resultado);
    byte[] Finalizar();
}