# Documentación técnica - SchoolApi.RepositoryService

## 1. Objetivo de la refactorización

El proyecto fue refactorizado desde una arquitectura por capas clásica basada en `Controllers -> Services -> Repositories` hacia una arquitectura limpia con separación explícita de responsabilidades, CQRS y patrón Mediator.

El objetivo principal es que los controllers dejen de conocer servicios de negocio concretos y deleguen cada caso de uso a un request específico enviado mediante `ISender`. De esta manera, cada operación queda encapsulada en un command o query con su handler, validación y dependencias mínimas.

## 2. Arquitectura resultante

```txt
HTTP Request
   ↓
SchoolApi.Api / Controllers
   ↓  ISender.Send(...)
SchoolApi.Application / Command o Query
   ↓
SchoolApi.Application / Handler
   ↓
SchoolApi.Application / Repository Interface
   ↓
SchoolApi.Infrastructure / EF Repository
   ↓
SchoolApi.Infrastructure / SchoolContext
   ↓
SQL Server SchoolDB
```

## 3. Proyectos de la solución

```txt
SchoolApi.RepositoryService.sln

src/SchoolApi.Api
src/SchoolApi.Application
src/SchoolApi.Domain
src/SchoolApi.Infrastructure
```

### 3.1 SchoolApi.Api

Responsabilidades:

- Exponer endpoints HTTP.
- Recibir DTOs de entrada.
- Convertir DTOs HTTP en commands o queries.
- Enviar requests con `ISender`.
- Convertir `ServiceResult` en respuestas HTTP.
- Configurar OpenAPI y manejo global de excepciones.

No contiene reglas de negocio ni acceso directo a EF Core.

### 3.2 SchoolApi.Application

Responsabilidades:

- Definir commands y queries CQRS.
- Implementar handlers de casos de uso.
- Definir DTOs de entrada/salida.
- Definir interfaces de repositories.
- Ejecutar validaciones con FluentValidation.
- Centralizar el pipeline de validación de MediatR.
- Mapear entidades de dominio hacia DTOs.

Esta capa depende de `Domain`, pero no depende de `Infrastructure` ni de `Api`.

### 3.3 SchoolApi.Domain

Responsabilidades:

- Contener entidades del dominio: `Course`, `Department`, `Person`, `StudentGrade`, etc.
- Contener constantes de dominio, por ejemplo `PersonDiscriminators.Student`.

No depende de ninguna otra capa.

### 3.4 SchoolApi.Infrastructure

Responsabilidades:

- Configurar EF Core.
- Implementar `SchoolContext`.
- Implementar repositories concretos.
- Registrar dependencias de infraestructura.

Esta capa depende de `Application` para implementar contratos y de `Domain` para persistir entidades.

## 4. CQRS aplicado

Las operaciones de lectura se modelaron como queries y las operaciones de escritura como commands.

| Recurso | Queries | Commands |
|---|---|---|
| Students | `GetStudentsQuery`, `GetStudentByIdQuery` | `CreateStudentCommand`, `UpdateStudentCommand`, `DeleteStudentCommand` |
| Departments | `GetDepartmentsQuery`, `GetDepartmentByIdQuery` | `CreateDepartmentCommand`, `UpdateDepartmentCommand`, `DeleteDepartmentCommand` |
| Courses | `GetCoursesQuery`, `GetCourseByIdQuery` | `CreateCourseCommand`, `UpdateCourseCommand`, `DeleteCourseCommand` |
| StudentGrades | `GetStudentGradesQuery`, `GetStudentGradeByIdQuery` | `CreateStudentGradeCommand`, `UpdateStudentGradeCommand`, `DeleteStudentGradeCommand` |

## 5. Mediator

Se agregó MediatR como implementación del patrón Mediator. Los controllers ya no inyectan services; ahora inyectan `ISender`.

Ejemplo:

```csharp
var result = await _sender.Send(new GetStudentByIdQuery(id), cancellationToken);
return ToActionResult(result);
```

Esto desacopla la capa HTTP de la lógica de aplicación y permite agregar comportamientos transversales como validación, logging, auditoría o transacciones sin modificar los controllers.

## 6. Validación

La validación se mueve a la capa `Application` y se ejecuta mediante un pipeline behavior:

```txt
Controller -> ISender -> ValidationBehavior -> Handler
```

Archivo principal:

```txt
src/SchoolApi.Application/Behaviors/ValidationBehavior.cs
```

Los validators están organizados por feature:

```txt
src/SchoolApi.Application/Features/Students/Validators
src/SchoolApi.Application/Features/Departments/Validators
src/SchoolApi.Application/Features/Courses/Validators
src/SchoolApi.Application/Features/StudentGrades/Validators
```

Cuando una validación falla, se lanza `ValidationException`. La API la captura en `UseApiExceptionHandling` y devuelve HTTP `400 Bad Request` con `ValidationProblemDetails`.

## 7. Manejo de errores funcionales

Las reglas de negocio que no son simples validaciones sintácticas siguen devolviendo `ServiceResult`.

Ejemplos:

- Entidad no encontrada: `ServiceResult.NotFound(...)` -> HTTP 404.
- Conflicto de negocio: `ServiceResult.Conflict(...)` -> HTTP 409.
- Relación inexistente: `ServiceResult.Validation(...)` -> HTTP 400.

El mapeo HTTP está centralizado en:

```txt
src/SchoolApi.Api/Controllers/ApiControllerBase.cs
```

## 8. Dependencias entre capas

```txt
SchoolApi.Api
  -> SchoolApi.Application
  -> SchoolApi.Infrastructure

SchoolApi.Infrastructure
  -> SchoolApi.Application
  -> SchoolApi.Domain

SchoolApi.Application
  -> SchoolApi.Domain

SchoolApi.Domain
  -> sin dependencias internas
```

Regla principal: `Application` define contratos; `Infrastructure` los implementa.

## 9. Endpoints disponibles

```txt
GET     /api/students
GET     /api/students/{id}
POST    /api/students
PUT     /api/students/{id}
DELETE  /api/students/{id}

GET     /api/departments
GET     /api/departments/{id}
POST    /api/departments
PUT     /api/departments/{id}
DELETE  /api/departments/{id}

GET     /api/courses
GET     /api/courses/{id}
POST    /api/courses
PUT     /api/courses/{id}
DELETE  /api/courses/{id}

GET     /api/student-grades
GET     /api/student-grades/{id}
POST    /api/student-grades
PUT     /api/student-grades/{id}
DELETE  /api/student-grades/{id}
```

## 10. Ejemplos de JSON

### Crear estudiante

```json
{
  "firstName": "Laura",
  "lastName": "Gomez",
  "enrollmentDate": "2026-06-04T00:00:00"
}
```

### Crear departamento

```json
{
  "departmentId": 99,
  "name": "Software Engineering",
  "budget": 250000,
  "startDate": "2026-06-04T00:00:00",
  "administrator": null
}
```

### Crear curso

```json
{
  "courseId": 9001,
  "title": "Intro to APIs",
  "credits": 3,
  "departmentId": 99
}
```

### Crear calificación

```json
{
  "studentId": 1,
  "courseId": 9001,
  "grade": 3.75
}
```

## 11. Configuración de conexión

La API lee la connection string `SchoolDb` desde configuración.

Ejemplo con user secrets:

```bash
dotnet user-secrets init --project src/SchoolApi.Api

dotnet user-secrets set "ConnectionStrings:SchoolDb" "Server=(localdb)\MSSQLLocalDB;Database=SchoolDB;Trusted_Connection=True;TrustServerCertificate=True;" --project src/SchoolApi.Api
```

## 12. Restaurar, compilar y ejecutar

```bash
dotnet restore SchoolApi.RepositoryService.sln
dotnet build SchoolApi.RepositoryService.sln
dotnet run --project src/SchoolApi.Api
```

En desarrollo, OpenAPI se publica en:

```txt
/openapi/v1.json
```

## 13. Database-first / scaffolding

Si necesitas regenerar el modelo desde la base `SchoolDB`, usa los scripts actualizados.

Windows PowerShell:

```powershell
./scripts/scaffold-db-first.ps1
```

Bash/macOS/Linux:

```bash
./scripts/scaffold-db-first.sh
```

Comando equivalente:

```bash
dotnet ef dbcontext scaffold "Name=ConnectionStrings:SchoolDb" Microsoft.EntityFrameworkCore.SqlServer \
  --project src/SchoolApi.Infrastructure \
  --startup-project src/SchoolApi.Api \
  --context SchoolContext \
  --context-dir Data \
  --output-dir ../SchoolApi.Domain/Entities \
  --namespace SchoolApi.Domain.Entities \
  --context-namespace SchoolApi.Infrastructure.Data \
  --no-onconfiguring \
  --force
```

Importante: no uses `--use-database-names`, porque los handlers, mappers y repositories esperan propiedades en PascalCase como `CourseId`, `DepartmentId` y `PersonId`.

## 14. Cómo agregar un nuevo caso de uso

Para agregar una nueva operación:

1. Crear el command o query dentro de `SchoolApi.Application/Features/<Recurso>`.
2. Crear su handler e inyectar solo las interfaces necesarias.
3. Crear un validator si el request recibe parámetros de entrada.
4. Agregar métodos al repository interface solo si se necesita una consulta nueva.
5. Implementar el método en `SchoolApi.Infrastructure/Repositories`.
6. Llamar al command/query desde el controller mediante `ISender`.

## 15. Beneficios logrados

- Controllers más pequeños y sin lógica de negocio.
- Casos de uso aislados por command/query.
- Separación clara entre dominio, aplicación, infraestructura y presentación.
- Repositories detrás de interfaces definidas por la capa Application.
- Validaciones centralizadas mediante pipeline de MediatR.
- Mejor mantenibilidad y extensibilidad.
- Estructura preparada para tests unitarios de handlers sin levantar la API.
