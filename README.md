# TaskManager API

API RESTful de gerenciamento de tarefas construída com **ASP.NET Core 8**.
## Arquitetura

```
TaskManager/
├── src/
│   ├── TaskManager.Domain/          # Entidades, interfaces, enums, Result Pattern
│   ├── TaskManager.Application/     # CQRS (Commands/Queries), Validators, Behaviors
│   ├── TaskManager.Infrastructure/  # EF Core, Repositories, DbContext
│   └── TaskManager.API/             # Controllers, Middleware, Program.cs
└── tests/
    └── TaskManager.Tests/           # Testes unitários (xUnit + Moq)
```

### Decisões de design

| Padrão | Onde | Por quê |
|---|---|---|
| **Clean Architecture** | Estrutura de projetos | Separação de responsabilidades, independência de frameworks |
| **CQRS** | Application layer | Leituras e escritas com responsabilidades distintas |
| **Result Pattern** | Domain + Application | Erros explícitos no tipo de retorno, sem exceptions no fluxo de negócio |
| **Repository + UoW** | Infrastructure | Abstrai o acesso ao banco, facilita testes |
| **Pipeline Behavior** | MediatR | Validação automática antes de qualquer handler |
| **Factory Method** | `TaskItem.Create()` | Garante invariantes — entidade nunca "spawna" em estado inválido |

---

## Como rodar

### Pré-requisitos
- [.NET 8 SDK](https://dotnet.microsoft.com/download)

### 1. Criar a solution e projetos

```bash
# Criar solution
dotnet new sln -n TaskManager

# Criar projetos
dotnet new classlib -n TaskManager.Domain         -o src/TaskManager.Domain
dotnet new classlib -n TaskManager.Application    -o src/TaskManager.Application
dotnet new classlib -n TaskManager.Infrastructure -o src/TaskManager.Infrastructure
dotnet new webapi   -n TaskManager.API            -o src/TaskManager.API
dotnet new xunit    -n TaskManager.Tests          -o tests/TaskManager.Tests

# Adicionar à solution
dotnet sln add src/TaskManager.Domain/TaskManager.Domain.csproj
dotnet sln add src/TaskManager.Application/TaskManager.Application.csproj
dotnet sln add src/TaskManager.Infrastructure/TaskManager.Infrastructure.csproj
dotnet sln add src/TaskManager.API/TaskManager.API.csproj
dotnet sln add tests/TaskManager.Tests/TaskManager.Tests.csproj
```

### 2. Adicionar referências entre projetos

```bash
dotnet add src/TaskManager.Application/TaskManager.Application.csproj    reference src/TaskManager.Domain/TaskManager.Domain.csproj
dotnet add src/TaskManager.Infrastructure/TaskManager.Infrastructure.csproj reference src/TaskManager.Domain/TaskManager.Domain.csproj
dotnet add src/TaskManager.Infrastructure/TaskManager.Infrastructure.csproj reference src/TaskManager.Application/TaskManager.Application.csproj
dotnet add src/TaskManager.API/TaskManager.API.csproj                     reference src/TaskManager.Application/TaskManager.Application.csproj
dotnet add src/TaskManager.API/TaskManager.API.csproj                     reference src/TaskManager.Infrastructure/TaskManager.Infrastructure.csproj
dotnet add tests/TaskManager.Tests/TaskManager.Tests.csproj               reference src/TaskManager.Domain/TaskManager.Domain.csproj
dotnet add tests/TaskManager.Tests/TaskManager.Tests.csproj               reference src/TaskManager.Application/TaskManager.Application.csproj
```

### 3. Instalar pacotes NuGet

```bash
# Application
dotnet add src/TaskManager.Application/TaskManager.Application.csproj package MediatR
dotnet add src/TaskManager.Application/TaskManager.Application.csproj package FluentValidation.DependencyInjectionExtensions

# Infrastructure
dotnet add src/TaskManager.Infrastructure/TaskManager.Infrastructure.csproj package Microsoft.EntityFrameworkCore.Sqlite
dotnet add src/TaskManager.Infrastructure/TaskManager.Infrastructure.csproj package Microsoft.EntityFrameworkCore.Tools

# API
dotnet add src/TaskManager.API/TaskManager.API.csproj package Swashbuckle.AspNetCore

# Tests
dotnet add tests/TaskManager.Tests/TaskManager.Tests.csproj package Moq
dotnet add tests/TaskManager.Tests/TaskManager.Tests.csproj package FluentValidation.TestHelper
```

### 4. Copiar os arquivos de código

Copie os arquivos `.cs` deste repositório para os projetos correspondentes.

### 5. Criar e aplicar migrations

```bash
dotnet ef migrations add InitialCreate --project src/TaskManager.Infrastructure --startup-project src/TaskManager.API
dotnet ef database update --project src/TaskManager.Infrastructure --startup-project src/TaskManager.API
```

### 6. Rodar a API

```bash
dotnet run --project src/TaskManager.API
```

Acesse o Swagger em: **https://localhost:5001/swagger**

### 7. Rodar os testes

```bash
dotnet test
```

---

## Endpoints

| Método | Rota | Descrição |
|---|---|---|
| `GET` | `/api/tasks` | Lista todas as tarefas (filtro: `?status=Pending`) |
| `GET` | `/api/tasks/{id}` | Busca tarefa por Id |
| `POST` | `/api/tasks` | Cria nova tarefa |
| `PUT` | `/api/tasks/{id}` | Atualiza tarefa |
| `PATCH` | `/api/tasks/{id}/complete` | Conclui tarefa |

### Exemplo de POST `/api/tasks`

```json
{
  "title": "Estudar CQRS",
  "description": "Implementar o padrão no projeto do portfólio",
  "priority": 3,
  "dueDate": "2025-12-31T00:00:00Z"
}
```

---

## Cobertura de testes

- `TaskItemTests` — regras de negócio da entidade de domínio
- `CreateTaskCommandHandlerTests` — handler com mocks de repositório
- `CreateTaskCommandValidatorTests` — validação de input com FluentValidation

---

## Possíveis evoluções (acho que faço tudo até maio)

- [ ] Autenticação JWT com ASP.NET Identity
- [ ] Testes de integração com `WebApplicationFactory`
- [ ] Paginação nas queries com `PagedResult<T>`
- [ ] Soft delete com `ISoftDeletable`
- [ ] Docker + docker-compose
- [ ] GitHub Actions CI/CD
