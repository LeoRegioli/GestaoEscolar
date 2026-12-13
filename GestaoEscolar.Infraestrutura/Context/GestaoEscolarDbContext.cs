using GestaoEscolar.Dominio.Avaliacoes;
using GestaoEscolar.Dominio.Disciplinas;
using GestaoEscolar.Dominio.Turmas;
using GestaoEscolar.Dominio.Usuarios;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using GestaoEscolar.Dominio.Boletins;
using System.Text.Json;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace GestaoEscolar.Infraestrutura.Context;

public class GestaoEscolarDbContext(DbContextOptions<GestaoEscolarDbContext> options) : DbContext(options)
{
    public DbSet<Turma> Turmas => Set<Turma>();
    public DbSet<Disciplina> Disciplinas => Set<Disciplina>();
    public DbSet<OfertaDisciplina> OfertasDisciplinas => Set<OfertaDisciplina>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Matricula> Matriculas => Set<Matricula>();
    public DbSet<Boletim> Boletins => Set<Boletim>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigurarTurma(modelBuilder.Entity<Turma>());
        ConfigurarDisciplina(modelBuilder.Entity<Disciplina>());
        ConfigurarOferta(modelBuilder.Entity<OfertaDisciplina>());
        ConfigurarUsuario(modelBuilder.Entity<Usuario>());
        ConfigurarAvaliacao(modelBuilder.Entity<Avaliacao>());
        ConfigurarMatricula(modelBuilder.Entity<Matricula>());
        ConfigurarBoletim(modelBuilder);
    }

    private static void ConfigurarLancamentosDeNota(EntityTypeBuilder<Avaliacao> avaliacao)
    {
        avaliacao.OwnsMany<LancamentoDeNota>("LancamentoDeNotas", lancamento =>
        {
            lancamento.ToTable("LancamentosDeNota");
            lancamento.WithOwner().HasForeignKey("AvaliacaoId");
            lancamento.Property(nota => nota.AlunoId).ValueGeneratedNever();
            lancamento.HasKey("AvaliacaoId", nameof(LancamentoDeNota.AlunoId));
            lancamento.Property(nota => nota.Nota).HasColumnName("Valor").HasConversion(nota => nota.Valor, valor => new Nota(valor)).IsRequired();
            lancamento.HasOne<Usuario>().WithMany().HasForeignKey(nota => nota.AlunoId).OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigurarMatricula(EntityTypeBuilder<Matricula> matricula)
    {
        matricula.ToTable("Matriculas");
        matricula.HasKey(m => new { m.AlunoId, m.TurmaId });
        matricula.HasOne<Usuario>().WithMany().HasForeignKey(m => m.AlunoId).OnDelete(DeleteBehavior.Restrict);
        matricula.HasOne<Turma>().WithMany().HasForeignKey(m => m.TurmaId).OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigurarBoletim(ModelBuilder modelBuilder)
    {
        var boletim = modelBuilder.Entity<Boletim>();

        boletim.HasKey(b => new
        {
            b.AlunoId,
            b.AnoLetivo,
            b.Bimestre
        });

        boletim.Property(b => b.DataPublicacao).IsRequired();

        boletim.Property(b => b.ResultadosPublicados)
            .HasConversion(
                resultados => JsonSerializer.Serialize(resultados, (JsonSerializerOptions?)null),
                json => JsonSerializer.Deserialize<ResultadoDisciplina[]>(json, (JsonSerializerOptions?)null)!)
                .Metadata.SetValueComparer(CriarComparadorResultados());
    }

    private static ValueComparer<IReadOnlyList<ResultadoDisciplina>> CriarComparadorResultados()
    {
        return new((a, b) => a!.SequenceEqual(b!), resultados => resultados.Aggregate(0, (hash, item) => HashCode.Combine(hash, item)), resultados => resultados.ToArray());
    }

    private static void ConfigurarTurma(EntityTypeBuilder<Turma> turma)
    {
        turma.HasKey(t => t.Id);
        turma.Property(t => t.Id).ValueGeneratedNever();
        turma.Property(t => t.Nome).IsRequired();
        turma.Property(t => t.AnoLetivo).IsRequired();
    }

    private static void ConfigurarDisciplina(EntityTypeBuilder<Disciplina> disciplina)
    {
        disciplina.HasKey(d => d.Id);
        disciplina.Property(d => d.Id).ValueGeneratedNever();
        disciplina.Property(d => d.Nome).IsRequired();
        disciplina.Property(d => d.ModalidadeMedia).IsRequired();
    }

    private static void ConfigurarOferta(EntityTypeBuilder<OfertaDisciplina> oferta)
    {
        oferta.HasKey(o => new { o.TurmaId, o.DisciplinaId });
        oferta.HasOne<Turma>().WithMany().HasForeignKey(o => o.TurmaId).OnDelete(DeleteBehavior.Restrict);
        oferta.HasOne<Disciplina>().WithMany().HasForeignKey(o => o.DisciplinaId).OnDelete(DeleteBehavior.Restrict);
        oferta.HasOne<Usuario>().WithMany().HasForeignKey(o => o.ProfessorTitularId).OnDelete(DeleteBehavior.Restrict);
        oferta.HasMany<Avaliacao>("_avaliacoes").WithOne().HasForeignKey("TurmaId", "DisciplinaId").IsRequired().OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigurarUsuario(EntityTypeBuilder<Usuario> usuario)
    {
        usuario.HasKey(u => u.Id);
        usuario.Property(u => u.Id).ValueGeneratedNever();
        usuario.Property(u => u.Nome).IsRequired();
        usuario.Property(u => u.Email).IsRequired();

        usuario.OwnsMany<UsuarioPerfil>("_perfis", perfis =>
        {
            perfis.ToTable("UsuarioPerfis");
            perfis.WithOwner().HasForeignKey("UsuarioId");
            perfis.Property(p => p.Perfil).ValueGeneratedNever();
            perfis.HasKey("UsuarioId", nameof(UsuarioPerfil.Perfil));
        });
    }

    private static void ConfigurarAvaliacao(EntityTypeBuilder<Avaliacao> avaliacao)
    {
        avaliacao.ToTable("Avaliacoes");
        avaliacao.HasKey(a => a.Id);
        avaliacao.Property(a => a.Id).ValueGeneratedNever();
        avaliacao.OwnsOne(a => a.Definicao, definicao =>
        {
            definicao.Property(d => d.Titulo).HasColumnName("Titulo").IsRequired();

            definicao.Property(d => d.Categoria).HasColumnName("Categoria");
            definicao.Property(d => d.Bimestre).HasColumnName("Bimestre");
        });

        avaliacao.Navigation(a => a.Definicao).IsRequired();
        ConfigurarLancamentosDeNota(avaliacao);
    }

}