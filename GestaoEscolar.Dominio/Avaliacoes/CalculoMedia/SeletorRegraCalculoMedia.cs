using GestaoEscolar.Dominio.Disciplinas.Enums;

namespace GestaoEscolar.Dominio.Avaliacoes.CalculoMedia;

public sealed class SeletorRegraCalculoMedia(IEnumerable<IRegraCalculoMedia> regras)
{
    private readonly IReadOnlyDictionary<ModalidadeMedia, IRegraCalculoMedia> _regras = regras.ToDictionary(regra => regra.Modalidade);

    public IRegraCalculoMedia Obter(ModalidadeMedia modalidade)
    {
        if (!_regras.TryGetValue(modalidade, out var regra))
            throw new InvalidOperationException($"Não existe regra para a modalidade {modalidade}.");

        return regra;
    }
}