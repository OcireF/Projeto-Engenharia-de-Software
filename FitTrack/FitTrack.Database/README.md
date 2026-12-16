# FitTrack.Database

Este projeto contém o `FitTrackDbContext`, baseado em ASP.NET Core Identity e configurado para PostgreSQL via Npgsql.

## Configuração

Configure `ConnectionStrings:FitTrack` fora do repositório, por exemplo com User Secrets no projeto servidor:

```powershell
dotnet user-secrets set "ConnectionStrings:FitTrack" "Host=localhost;Port=5432;Database=postgres;Username=<utilizador>;Password=<palavra-passe>" --project .\FitTrack.Server\FitTrack.Server.csproj
```

A aplicação também aceita a variável de ambiente `ConnectionStrings__FitTrack`. Não guardar credenciais no `appsettings.json`.

## Migrações

Aplicar as migrações à base de dados configurada:

```powershell
dotnet ef database update --project .\FitTrack.Database\FitTrack.Database.csproj --startup-project .\FitTrack.Server\FitTrack.Server.csproj
```

Criar uma migração após alterar o modelo:

```powershell
dotnet ef migrations add NomeDaMigracao --project .\FitTrack.Database\FitTrack.Database.csproj --startup-project .\FitTrack.Server\FitTrack.Server.csproj --output-dir Migrations
```

## Autenticação

O servidor expõe os endpoints de Identity em `/api/auth`, incluindo `/register` e `/login`. A autenticação por token e cookies e a autorização estão registadas no `FitTrack.Server`; proteger os endpoints da aplicação com `[Authorize]`.
