# SchoolApi.RepositoryService

API ASP.NET Core / .NET 10 refactorizada con Clean Architecture, CQRS y Mediator mediante MediatR.

## Estructura principal

```txt
src/
  SchoolApi.Api             # Presentation: controllers, HTTP, OpenAPI, manejo de errores
  SchoolApi.Application     # Casos de uso CQRS, handlers, DTOs, validaciones, contratos
  SchoolApi.Domain          # Entidades y constantes de dominio
  SchoolApi.Infrastructure  # EF Core, SchoolContext y repositories
```

La documentación completa está en [`DOCUMENTACION.md`](DOCUMENTACION.md).

## Ejecutar

```bash
dotnet restore SchoolApi.RepositoryService.sln
dotnet build SchoolApi.RepositoryService.sln
dotnet run --project src/SchoolApi.Api
```

El endpoint OpenAPI queda disponible en desarrollo en:

```txt
/openapi/v1.json
```
