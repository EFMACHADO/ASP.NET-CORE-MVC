# Gestão de Empregados

Aplicação ASP.NET Core MVC (.NET 10) para gerir empregados e departamentos, com
Entity Framework Core, SQL Server e autenticação ASP.NET Core Identity. As operações
de gestão estão limitadas à função `Admin`.

## Requisitos

- .NET 10 SDK
- Docker e Docker Compose
- EF Core CLI (`dotnet tool install --global dotnet-ef --version 10.0.14`)

## Preparar a base de dados

Defina uma palavra-passe forte para o SQL Server antes de iniciar o contentor:

```bash
export MSSQL_SA_PASSWORD='Use-uma-palavra-passe-forte-1!'
docker compose up -d
```

Antes de aplicar as migrações, aguarde que o SQL Server esteja pronto
(`docker compose logs -f sqlserver` mostra o estado de arranque).

Configure localmente a ligação e o endereço de email da conta administradora.
Os valores ficam no armazenamento de User Secrets e não no repositório:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" \
  "Server=localhost,1433;Database=GestaoEmpregadosDb;User Id=sa;Password=$MSSQL_SA_PASSWORD;Encrypt=True;TrustServerCertificate=True"
dotnet user-secrets set "Admin:Email" "admin@example.com"
dotnet ef database update
dotnet run
```

Registe uma conta com o email configurado em `Admin:Email` através de
`/Identity/Account/Register` e reinicie a aplicação. No arranque seguinte, essa
conta recebe a função `Admin`. Não existe palavra-passe de administrador
predefinida; mantenha credenciais reais fora do código e do controlo de versões.

Para outros ambientes, forneça `ConnectionStrings__DefaultConnection` e
`Admin__Email` através do gestor de segredos do ambiente de execução. Aplique
migrações com `dotnet ef database update` antes de iniciar a aplicação.