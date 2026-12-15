# NUTRIGAS Backend (ASP.NET Core Web API · .NET 8)

API REST en C# con Entity Framework Core y PostgreSQL (`Npgsql`).

## Ejecutar localmente

Desde `backend/`:

```bash
dotnet restore
dotnet build
dotnet run --project Nutrigas.Api
```

O directamente desde `backend/Nutrigas.Api/`:

```bash
dotnet restore
dotnet build
dotnet run
```

## Base de datos y Migraciones

1. Crear la base de datos `nutrigas_db` en PostgreSQL.
2. Copiar `Nutrigas.Api/appsettings.Example.json` a `Nutrigas.Api/appsettings.Development.json` (ignorado por Git) y colocar la contraseña local.
3. Cuando se agreguen las entidades de `[DEMO-01]` en `Models/` y `Data/NutrigasDbContext.cs`, ejecutar desde `backend/Nutrigas.Api/`:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```
