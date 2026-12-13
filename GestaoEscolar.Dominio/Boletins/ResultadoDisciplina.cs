namespace GestaoEscolar.Dominio.Boletins;

public class ResultadoDisciplina(Guid disciplinaId, decimal mediaPublicada)
{
    public Guid DisciplinaId { get; } = disciplinaId != Guid.Empty ? disciplinaId : throw new ArgumentException("Informe a disciplina do resultado.", nameof(disciplinaId));
    public decimal MediaPublicada { get; } = mediaPublicada is >= 0m and <= 10m ? mediaPublicada : throw new ArgumentOutOfRangeException(nameof(mediaPublicada), mediaPublicada, "A média publicada deve estar entre 0 e 10.");
}
