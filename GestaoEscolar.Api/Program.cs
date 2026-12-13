using GestaoEscolar.Api.Excecoes;
using GestaoEscolar.Aplicacao.Avaliacoes;
using GestaoEscolar.Aplicacao.Boletins;
using GestaoEscolar.Aplicacao.Boletins.Exportacao;
using GestaoEscolar.Aplicacao.Disciplinas;
using GestaoEscolar.Aplicacao.Notificacoes;
using GestaoEscolar.Aplicacao.Turmas;
using GestaoEscolar.Aplicacao.Usuarios;
using GestaoEscolar.Dominio.Avaliacoes.CalculoMedia;
using GestaoEscolar.Infraestrutura.Avaliacoes;
using GestaoEscolar.Infraestrutura.Boletins;
using GestaoEscolar.Infraestrutura.Boletins.Exportacao;
using GestaoEscolar.Infraestrutura.Context;
using GestaoEscolar.Infraestrutura.Disciplinas;
using GestaoEscolar.Infraestrutura.Integracoes;
using GestaoEscolar.Infraestrutura.Notificacoes;
using GestaoEscolar.Infraestrutura.Turmas;
using GestaoEscolar.Infraestrutura.Usuarios;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("GestaoEscolar") ?? throw new InvalidOperationException("A conexão 'GestaoEscolar' precisa ser configurada.");
builder.Services.AddDbContext<GestaoEscolarDbContext>(opt => opt.UseSqlite(connectionString));

builder.Services.AddScoped<CadastrarTurma>();
builder.Services.AddScoped<CadastrarDisciplina>();
builder.Services.AddScoped<OfertarDisciplina>();
builder.Services.AddScoped<CadastrarUsuario>();
builder.Services.AddScoped<AtribuirProfessorTitular>();
builder.Services.AddScoped<CriarAvaliacaoDaOferta>();
builder.Services.AddScoped<ApiEmailExterna>();
builder.Services.AddScoped<MatricularAluno>();
builder.Services.AddScoped<GerenciarNotas>();
builder.Services.AddScoped<PrepararBoletim>();
builder.Services.AddScoped<PublicarBoletim>();
builder.Services.AddScoped<ExportarBoletim>();
builder.Services.AddScoped<NotificarPublicacao>();
builder.Services.AddSingleton<SeletorRegraCalculoMedia>();
builder.Services.AddSingleton<IRegraCalculoMedia, MediaSimples>();
builder.Services.AddSingleton<IRegraCalculoMedia, MediaPonderada>();
builder.Services.AddScoped<IRepositorioBoletins, RepositorioBoletins>();
builder.Services.AddScoped<IRepositorioAvaliacoes, RepositorioAvaliacoes>();
builder.Services.AddScoped<IRepositorioMatriculas,RepositorioMatriculas>();
builder.Services.AddScoped<INotificador, EmailAdapter>();
builder.Services.AddScoped<IRepositorioUsuarios, RepositorioUsuarios>();
builder.Services.AddScoped<IRepositorioTurmas, RepositorioTurmas>();
builder.Services.AddScoped<IRepositorioDisciplinas, RepositorioDisciplinas>();
builder.Services.AddScoped<IRepositorioOfertasDisciplinas, RepositorioOfertasDisciplinas>();
builder.Services.AddScoped<IConsultaGradeAluno, ConsultaGradeAluno>();
builder.Services.AddKeyedTransient<IConstrutorBoletim, ConstrutorBoletimCsv>("csv");
builder.Services.AddKeyedTransient<IConstrutorBoletim, ConstrutorBoletimPdf>("pdf");

var app = builder.Build();

app.UseExceptionHandler(new ExceptionHandlerOptions
{
    ExceptionHandler = TratadorDeExcecoes.TratarAsync,
    AllowStatusCode404Response = true
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
