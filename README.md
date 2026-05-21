# Setis.Users

API REST em **ASP.NET Core 8** para gerenciamento de usuários, com **PostgreSQL**, **Entity Framework Core**, **FluentValidation** e documentação via **Swagger**.

## Visão geral

O projeto segue uma arquitetura em camadas:

| Camada | Projeto | Responsabilidade |
|--------|---------|------------------|
| API | `Setis.Users.Api` | Controllers, middleware de exceções, Swagger |
| Application | `Setis.Users.Application` | Regras de negócio, DTOs, validadores, interfaces |
| Domain | `Setis.Users.Domain` | Entidades e exceções de domínio |
| Infrastructure | `Setis.Users.Infrastructure` | EF Core, repositórios, migrations, seed |
| Tests | `Setis.Users.Tests` | Testes unitários |

Na inicialização, a API aplica **migrations** automaticamente e executa um **seed** de dados de exemplo (quando o banco está vazio).

## Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (recomendado para subir API + banco)
- Opcional: [EF Core CLI](https://learn.microsoft.com/en-us/ef/core/cli/dotnet) para criar migrations

```bash
dotnet tool install --global dotnet-ef
```

## Executar com Docker (recomendado)

Certifique-se de que o **Docker Desktop está em execução**, depois na raiz do repositório:

```bash
docker compose up --build
```

Para rodar em segundo plano:

```bash
docker compose up -d --build
```

| Serviço | URL / porta |
|---------|-------------|
| API (Swagger) | http://localhost:5001 |
| PostgreSQL | `localhost:5432` |

> A API usa a porta **5001** no host porque a **5000** costuma estar ocupada no macOS (AirPlay Receiver).

Parar os containers:

```bash
docker compose down
```

Ver logs da API:

```bash
docker compose logs -f api
```

## Executar localmente (sem container da API)

1. Subir apenas o PostgreSQL:

```bash
docker compose up postgres -d
```

2. Rodar a API:

```bash
dotnet run --project src/Setis.Users.Api/Setis.Users.Api.csproj
```

A API ficará em **http://localhost:5000** (perfil `http` do `launchSettings.json`).

## Conexão com o banco (DataGrip / DBeaver / etc.)

Com o Postgres do Docker rodando:

| Campo | Valor |
|-------|--------|
| Host | `localhost` |
| Port | `5432` |
| Database | `setis_users_db` |
| User | `postgres` |
| Password | `postgres` |

**URL JDBC (DataGrip):**

```
jdbc:postgresql://localhost:5432/setis_users_db
```

**Connection string (.NET / Npgsql):**

```
Host=localhost;Port=5432;Database=setis_users_db;Username=postgres;Password=postgres
```

> Dentro do Docker Compose, a API usa `Host=postgres` (nome do serviço na rede interna). Na sua máquina, use sempre `localhost`.

## Endpoints

Base: `/users` — respostas no formato `ApiResponse<T>` (`success`, `message`, `data`).

| Método | Rota | Descrição |
|--------|------|-----------|
| `POST` | `/users` | Cria usuário |
| `GET` | `/users/{id}` | Busca por ID |
| `PUT` | `/users/{id}` | Atualiza usuário |
| `DELETE` | `/users/{id}` | Remove usuário |
| `GET` | `/users?page=1&pageSize=10` | Lista paginada |

### Exemplo — criar usuário

```bash
curl -X POST http://localhost:5001/users \
  -H "Content-Type: application/json" \
  -d '{
    "name": "João Silva",
    "email": "joao@example.com",
    "birthDate": "1990-05-15"
  }'
```

### Validações principais

- Nome obrigatório (máx. 50 caracteres)
- E-mail válido e único (máx. 254 caracteres)
- Data de nascimento não pode ser futura

A validação é feita no **Application** (`UserService` + FluentValidation), de forma assíncrona (incluindo checagem de e-mail duplicado no banco).

## Comandos úteis

### Build

```bash
dotnet build Setis.Users.sln
```

### Testes

```bash
dotnet test tests/Setis.Users.Tests/Setis.Users.Tests.csproj
```

### Migrations (EF Core)

Criar uma nova migration:

```bash
dotnet ef migrations add NomeDaMigration \
  --project src/Setis.Users.Infrastructure/Setis.Users.Infrastructure.csproj \
  --startup-project src/Setis.Users.Api/Setis.Users.Api.csproj \
  --output-dir Data/Migrations
```

Aplicar migrations manualmente (opcional — a API já aplica na subida):

```bash
dotnet ef database update \
  --project src/Setis.Users.Infrastructure/Setis.Users.Infrastructure.csproj \
  --startup-project src/Setis.Users.Api/Setis.Users.Api.csproj
```

### Rebuild da imagem Docker

```bash
docker compose up -d --build
```

## Estrutura do repositório

```
Setis.Users/
├── docker-compose.yml
├── Dockerfile
├── Setis.Users.sln
├── src/
│   ├── Setis.Users.Api/
│   ├── Setis.Users.Application/
│   ├── Setis.Users.Domain/
│   └── Setis.Users.Infrastructure/
│       └── Data/Migrations/
└── tests/
    └── Setis.Users.Tests/
```

## Problemas comuns

| Problema | Solução |
|----------|---------|
| `Cannot connect to the Docker daemon` | Abra o Docker Desktop e aguarde iniciar (`open -a Docker` no macOS) |
| `port 5000: bind: address already in use` | Use a API em **http://localhost:5001** (já configurado no `docker-compose.yml`) |
| `relation "users" does not exist` | Suba a API com migrations (rebuild: `docker compose up -d --build`) |
| Erro 500 ao criar usuário com validação async | A validação automática do ASP.NET foi desabilitada; use o fluxo via `UserService` (já configurado) |

## Licença

Projeto interno Setis — consulte o responsável pelo repositório para políticas de uso e contribuição.
