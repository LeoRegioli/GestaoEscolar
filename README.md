# Gestão Escolar

API REST em C# para organizar turmas, registrar notas e publicar boletins bimestrais. O projeto nasceu de um estudo de caso em que cada professor usava uma planilha e a secretaria precisava reunir os arquivos para conferir as médias.

Uma decisão importante foi separar **a nota lançada pelo professor da média publicada pela secretaria**. Se uma nota for corrigida, o boletim continua mostrando a última média publicada até que a secretaria publique o bimestre novamente.

Projeto acadêmico desenvolvido para aplicar Clean Code, princípios SOLID e padrões de projeto GoF em um fluxo escolar.

## Como executar

Você precisa do **SDK do .NET 11**. O projeto usa ASP.NET Core, Entity Framework Core, SQLite e PDFsharp/MigraDoc. O banco fica em um arquivo local.

Os comandos abaixo partem da pasta que contém os quatro projetos `GestaoEscolar.*`. A solução do Visual Studio (`.sln`) é opcional.

### 1. Restaurar as dependências e compilar

```sh
cd GestaoEscolar.Api
dotnet restore
dotnet build
```

### 2. Preparar o SQLite

Se ainda não tiver a ferramenta `dotnet-ef`, instale a versão correspondente ao EF Core do projeto.

```sh
dotnet tool install --global dotnet-ef --version 11.0.1
```

Na pasta `GestaoEscolar.Api`, aplique as migrations existentes. Esse comando também cria o banco em uma instalação nova.

```sh
dotnet ef database update --project ../GestaoEscolar.Infraestrutura --startup-project .
```

A conexão `GestaoEscolar` está em [appsettings.json](GestaoEscolar.Api/appsettings.json) e usa `Data Source=gestaoescolar.db`. Execute a atualização e a API a partir da mesma pasta para usar o mesmo arquivo.

### 3. Iniciar a API

```sh
dotnet run --launch-profile http
```

Com a aplicação em execução, abra a [lista de turmas](http://localhost:5103/api/turmas). Em um banco novo, a resposta esperada é `[]`.

- **URL local** — `http://localhost:5103`
- **Contrato OpenAPI** — [openapi/v1.json](http://localhost:5103/openapi/v1.json), disponível em desenvolvimento
- **Exemplos no Visual Studio** — [GestaoEscolar.Api.http](GestaoEscolar.Api/GestaoEscolar.Api.http)

## Da matrícula ao boletim

O exemplo abaixo usa PowerShell e dados fictícios. Mantenha a API em execução e abra outro terminal. Execute os blocos na mesma sessão para reaproveitar os identificadores retornados pela API.

### 1. Cadastrar a turma, a disciplina e os usuários

```powershell
$api = 'http://localhost:5103/api'

function Enviar-RequisicaoEscolar($rota, $dados, $metodo = 'Post') {
    $json = $dados | ConvertTo-Json
    Invoke-RestMethod -Uri "$api/$rota" -Method $metodo -ContentType 'application/json; charset=utf-8' -Body $json
}

$turma = Enviar-RequisicaoEscolar 'turmas' @{ nome = '7º A'; anoLetivo = 2026 }
$disciplina = Enviar-RequisicaoEscolar 'disciplinas' @{ nome = 'Matemática'; modalidade = 2 }
$professor = Enviar-RequisicaoEscolar 'usuarios' @{
    nome = 'Ana'; email = 'ana@example.com'; perfilInicial = 3
}
$aluno = Enviar-RequisicaoEscolar 'usuarios' @{
    nome = 'Caio'; email = 'caio@example.com'; perfilInicial = 2
}
```

### 2. Montar a turma e atribuir a professora

A matrícula vale para todas as disciplinas da turma. Cada oferta liga uma disciplina a uma turma e precisa de um professor titular antes da criação de avaliações.

```powershell
$rotaTurma = "turmas/$($turma.id)"
$oferta = "$rotaTurma/ofertas/$($disciplina.id)"

Invoke-RestMethod -Method Post -Uri "$api/$rotaTurma/matriculas/$($aluno.id)"
Enviar-RequisicaoEscolar "$rotaTurma/ofertas" @{ disciplinaId = $disciplina.id }
Enviar-RequisicaoEscolar "$oferta/professor-titular" @{ professorId = $professor.id } 'Put'
```

### 3. Lançar as quatro notas do primeiro bimestre

```powershell
$atividades = @(
    @{ titulo = 'Prova 1';    categoria = 1; valor = 6 }
    @{ titulo = 'Prova 2';    categoria = 1; valor = 8 }
    @{ titulo = 'Trabalho 1'; categoria = 2; valor = 9 }
    @{ titulo = 'Trabalho 2'; categoria = 2; valor = 10 }
)

foreach ($item in $atividades) {
    $avaliacao = Enviar-RequisicaoEscolar "$oferta/avaliacoes" @{
        titulo = $item.titulo; categoria = $item.categoria; bimestre = 1
    }
    Enviar-RequisicaoEscolar "avaliacoes/$($avaliacao.id)/notas" @{
        alunoId = $aluno.id; valor = $item.valor
    }
}
```

### 4. Publicar, consultar e exportar

```powershell
$chave = @{ alunoId = $aluno.id; anoLetivo = 2026; bimestre = 1 }
$consulta = "alunoId=$($aluno.id)&anoLetivo=2026&bimestre=1"

Enviar-RequisicaoEscolar 'boletins/publicacoes' $chave
$boletim = Invoke-RestMethod -Uri "$api/boletins?$consulta"
$boletim.resultadosPublicados

Invoke-RestMethod -Uri "$api/boletins/csv?$consulta" -OutFile 'boletim.csv'
Invoke-RestMethod -Uri "$api/boletins/pdf?$consulta" -OutFile 'boletim.pdf'
```

A média esperada em Matemática é **7,75**. A disciplina foi cadastrada com média ponderada. A média das provas é 7 e a dos trabalhos é 9,5.

| Modalidade | Cálculo com as mesmas notas | Resultado |
| --- | --- | ---: |
| Simples | (6 + 8 + 9 + 10) ÷ 4 | 8,25 |
| Ponderada | (7 × 0,70) + (9,5 × 0,30) | 7,75 |

Para observar a diferença entre corrigir e republicar, altere a última nota de 10 para 8. A variável `$avaliacao` ainda contém o último trabalho criado no laço.

```powershell
Enviar-RequisicaoEscolar "avaliacoes/$($avaliacao.id)/notas" @{ alunoId = $aluno.id; valor = 8 } 'Put'
(Invoke-RestMethod -Uri "$api/boletins?$consulta").resultadosPublicados

Enviar-RequisicaoEscolar 'boletins/publicacoes' $chave
(Invoke-RestMethod -Uri "$api/boletins?$consulta").resultadosPublicados
```

A primeira consulta deve mostrar **7,75**. Após a republicação, a média passa a **7,45**. O sistema mantém a publicação mais recente para cada aluno, ano e bimestre.

## Regras e valores da API

| Campo | Valores |
| --- | --- |
| `perfilInicial` e `segundoPerfil` | 1 Administrador · 2 Aluno · 3 Professor · 4 Secretaria |
| `modalidade` | 1 Simples · 2 Ponderada |
| `categoria` | 1 Prova · 2 Trabalho |
| `bimestre` | 1 a 4 |
| `valor` | Nota de 0 a 10, inclusive |

- Apenas os perfis Professor e Secretaria podem ser combinados.
- A matrícula verifica se o aluno já pertence a uma turma no ano letivo.
- Cada disciplina precisa de duas provas e dois trabalhos com notas lançadas para publicar o bimestre. Uma nota zero é válida. Uma nota ausente impede a publicação.
- A API usa `POST` para lançar uma nota e `PUT` para corrigir um lançamento existente.
- O [tratamento centralizado de exceções](GestaoEscolar.Api/Excecoes/TratadorDeExcecoes.cs) distingue validações de negócio (`400`), recursos ausentes (`404`) e conflitos (`409`).

## Organização do código

| Projeto | Responsabilidade |
| --- | --- |
| [GestaoEscolar.Api](GestaoEscolar.Api) | Rotas HTTP, contratos de entrada, tratamento de erros e registro das dependências. |
| [GestaoEscolar.Aplicacao](GestaoEscolar.Aplicacao) | Coordenação dos casos de uso, como matricular um aluno e publicar um boletim. |
| [GestaoEscolar.Dominio](GestaoEscolar.Dominio) | Entidades, avaliações, validação das notas e cálculo de médias. |
| [GestaoEscolar.Infraestrutura](GestaoEscolar.Infraestrutura) | Persistência com EF Core, migrations, exportação e integração simulada. |

### Clean Code e SOLID

- **Nomes e métodos pequenos.** Em [MatricularAluno](GestaoEscolar.Aplicacao/Turmas/MatricularAluno.cs), o método principal apresenta a sequência de validação do aluno, conferência da matrícula e gravação.
- **Responsabilidade única (SRP).** [PrepararBoletim](GestaoEscolar.Aplicacao/Boletins/PrepararBoletim.cs) calcula os resultados, [PublicarBoletim](GestaoEscolar.Aplicacao/Boletins/PublicarBoletim.cs) coordena a gravação e [NotificarPublicacao](GestaoEscolar.Aplicacao/Boletins/NotificarPublicacao.cs) prepara o aviso.
- **Aberto para extensão (OCP).** O [seletor de regras](GestaoEscolar.Dominio/Avaliacoes/CalculoMedia/SeletorRegraCalculoMedia.cs) recebe as estratégias registradas. Uma nova modalidade pode ser incluída sem alterar as fórmulas existentes.
- **Inversão de dependência (DIP).** A aplicação usa [INotificador](GestaoEscolar.Aplicacao/Notificacoes/INotificador.cs). A escolha da implementação fica em [Program.cs](GestaoEscolar.Api/Program.cs).

### Padrões de projeto GoF

| Padrão | Categoria | Aplicação no projeto |
| --- | --- | --- |
| [Strategy](GestaoEscolar.Dominio/Avaliacoes/CalculoMedia) | Comportamental | A disciplina usa a mesma interface para calcular a média simples ou ponderada. |
| [Builder](GestaoEscolar.Aplicacao/Boletins/Exportacao/ExportarBoletim.cs) | Criacional | O exportador percorre os resultados uma vez e delega a montagem do arquivo aos [construtores de PDF e CSV](GestaoEscolar.Infraestrutura/Boletins/Exportacao). |
| [Adapter](GestaoEscolar.Infraestrutura/Notificacoes/EmailAdapter.cs) | Estrutural | O adaptador traduz a chamada `Enviar` para `SendEmail` da [API simulada](GestaoEscolar.Infraestrutura/Integracoes/ApiEmailExterna.cs). |

## Limites da versão acadêmica

O aviso de publicação aparece no console da API. Nenhum e-mail real é enviado. Os perfis validam regras escolares, mas a API não implementa autenticação nem restringe as rotas por identidade. Use dados fictícios em ambiente local.

A exportação em PDF utiliza a fonte Arial. Se houver erro de fonte, confira a disponibilidade dela e a configuração do PDFsharp no ambiente de execução.
