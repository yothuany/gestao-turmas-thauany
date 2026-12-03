# Gestão de Turmas — Blazor Server + MySQL

Sistema acadêmico demonstrativo para cadastrar professores, organizar turmas e matricular alunos.

## Relacionamentos

```text
Professor (N) -------- (N) Turma (1) -------- (N) Aluno
```

Um professor pode atuar em várias turmas, e uma turma pode ter vários professores. O Entity Framework Core representa esse relacionamento muitos-para-muitos por meio da tabela de junção `ProfessorTurma`. Cada aluno continua vinculado a uma única turma.

## Requisitos

- Visual Studio com suporte a ASP.NET e SDK .NET 10.
- MySQL Server em execução.
- Usuário MySQL com permissão para criar tabelas e índices.
- Conexão com a internet para restaurar pacotes NuGet e carregar Bootstrap pelo CDN.

## Configurar o MySQL

Abra `GestaoTurmas/appsettings.json` e coloque a sua senha no campo `Password` da conexão `DefaultConnection`.

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=gestao_turmas;User=root;Password=SUA_SENHA;SslMode=Disabled;"
  }
}
```

Não compartilhe o arquivo com a senha real em um repositório público.

## Migration e atualização do relacionamento

A migration inicial `20261201195557_CriarEstruturaInicial` já está incluída. Ela representa a estrutura original do banco, na qual cada turma tinha um único professor.

Esta versão do projeto altera o relacionamento para muitos-para-muitos. Por isso, é necessário criar uma **nova migration** antes de executar a aplicação:

1. Faça backup do banco `gestao_turmas`.
2. Abra `GestaoTurmas.sln` no Visual Studio 2026.
3. Aguarde a restauração dos pacotes.
4. Abra **Ferramentas → Gerenciador de Pacotes NuGet → Console do Gerenciador de Pacotes**.
5. Selecione `GestaoTurmas` em **Projeto padrão**.
6. Execute:

```powershell
Add-Migration PermitirVariosProfessoresPorTurma
```

Se a tabela `Turmas` já possuir registros, preserve os vínculos antigos inserindo, na migration gerada, um `migrationBuilder.Sql(...)` que copie `Turmas.ProfessorId` para `ProfessorTurma (ProfessorId, TurmaId)`. Essa cópia deve ocorrer depois da criação da tabela de junção e antes da remoção da coluna antiga. As instruções detalhadas estão em `INSTRUCOES-ALTERACAO-RELACIONAMENTO.md`.

Depois execute:

```powershell
Update-Database
```

Não apague a migration inicial. A nova migration transforma o relacionamento antigo e cria a tabela de junção `ProfessorTurma`. O `Program.cs` também executa `MigrateAsync()` ao iniciar, aplicando migrations já criadas e pendentes.

## Importante para a apresentação

O sistema **não cadastra dados de exemplo automaticamente**. O banco inicia sem professores, turmas e alunos, para que os dados sejam inseridos pela interface durante a apresentação, como pede a atividade.

Sequência sugerida para a demonstração:

1. Cadastrar pelo menos dois professores.
2. Criar uma turma e selecionar um ou mais professores.
3. Matricular um aluno nessa turma.
4. Editar os dados do professor e do aluno.
5. Mostrar as listagens e os nomes dos relacionamentos.
6. Abrir os detalhes do aluno.
7. Reiniciar a aplicação e confirmar que os dados continuam salvos.

Se você já executou uma versão anterior que inseria dados automáticos, as linhas antigas continuarão no banco. Para preparar uma base vazia para a apresentação, e **somente se não precisar preservar esses dados**, execute no MySQL Workbench:

```sql
USE gestao_turmas;
DELETE FROM Alunos;
DELETE FROM Turmas;
DELETE FROM Professores;
```

Não apague as tabelas nem a tabela `__EFMigrationsHistory`.

## Páginas e rotas

| Página | Rota | Função |
|---|---|---|
| Início | `/` | Resumo de professores, turmas e alunos |
| Professores | `/professores` | Listar, editar e excluir |
| Cadastro de professor | `/professores/novo` | Cadastrar |
| Edição de professor | `/professores/editar/{Id}` | Editar |
| Turmas | `/turmas` | Listar, editar e excluir |
| Detalhes da turma | `/turmas/detalhes/{Id}` | Consultar professores e alunos vinculados à turma |
| Cadastro de turma | `/turmas/novo` | Cadastrar |
| Edição de turma | `/turmas/editar/{Id}` | Editar |
| Alunos | `/alunos` | Listar, editar e excluir |
| Matrícula de aluno | `/alunos/novo` | Cadastrar |
| Edição de aluno | `/alunos/editar/{Id}` | Editar |
| Detalhes do aluno | `/alunos/detalhes/{Id}` | Consultar um aluno por parâmetro de rota |

## Componentes reutilizáveis

Os componentes ficam em `Components/Shared` e não acessam o banco. As páginas fazem as consultas e alterações.

- `PageHeader`: recebe título e descrição por `[Parameter]`; recebe links e botões por `ChildContent`.
- `ContentCard`: recebe o conteúdo interno por `ChildContent`.
- `DeleteButton`: recebe um ID por `[Parameter]` e avisa a página por `EventCallback<int>`.
- `TabelaProfessores`, `TabelaTurmas` e `TabelaAlunos`: recebem listas por `[Parameter]`, mostram os dados e avisam o componente pai sobre a exclusão por `EventCallback<int>`.
- `FormularioProfessor`, `FormularioTurma` e `FormularioAluno`: recebem o modelo por `[Parameter]`, validam com `EditForm` e avisam a página por `EventCallback<T>` quando o formulário está válido. A página é responsável por salvar no banco.

## Validações

- Nome obrigatório e limites de tamanho.
- E-mail com formato válido.
- Código da turma com letras, números e hífen, entre 2 e 12 caracteres.
- Capacidade da turma entre 1 e 60 alunos.
- Ano letivo entre 2020 e 2100.
- Data de nascimento não pode ser futura.
- Não permite matricular aluno em turma que já atingiu a capacidade.

## Estrutura do banco

- `Professores`: dados dos professores.
- `Turmas`: dados da turma.
- `ProfessorTurma`: tabela de junção com as chaves estrangeiras `ProfessorId` e `TurmaId`, que representa o relacionamento muitos-para-muitos.
- `Alunos`: dados do aluno e `TurmaId` como chave estrangeira.
- `__EFMigrationsHistory`: histórico de migrations do EF Core.

## Explicação do acesso ao banco

- `GestaoTurmasContext` herda de `DbContext` e define os `DbSet`.
- `Program.cs` registra `IDbContextFactory<GestaoTurmasContext>` com a string de conexão lida do `appsettings.json`.
- As páginas criam um contexto por operação, usam `AsNoTracking()` nas consultas de leitura e `SaveChangesAsync()` para gravar.
- `DeleteBehavior.Restrict` protege a relação Aluno–Turma. A tabela de junção `ProfessorTurma` é mantida pelo EF Core para os vínculos entre professores e turmas.
