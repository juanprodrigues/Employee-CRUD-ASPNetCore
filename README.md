# Employee-CRUD-ASPNetCore

## Descripción

API REST desarrollada en **ASP.NET Core (.NET 10)** para la gestión de Contactos.  
Migrada desde una aplicación ASP.NET Core MVC hacia una arquitectura **100% REST API**, eliminando completamente la capa de presentación Razor.

## Objetivo

Transformar una aplicación monolítica MVC (con Razor Views acopladas al backend) en un servicio REST puro, desacoplado, documentado y preparado para ser consumido por cualquier frontend moderno (React, Angular, Vue, mobile, etc.) mediante **Axios** u otro cliente HTTP.

---

## Problema

### Limitaciones de la arquitectura MVC original

| Problema | Impacto |
|---|---|
| Controllers retornaban `View()` | Imposible consumir desde cualquier frontend sin rediseño total |
| `new ContactoDatos()` en el controller | Violación de DI, código imposible de testear unitariamente |
| `Conexion.cs` reconstruía `IConfiguration` manualmente | Antipatrón grave — ignora el sistema de DI nativo de ASP.NET Core |
| Sin interfaces en el repositorio | Sin abstracción, sin posibilidad de mock o cambio de implementación |
| Sin capa de Servicio | Lógica de negocio dispersa entre Controller y Datos |
| `catch` silenciaba errores con `string error = e.Message` | Errores perdidos, debugging imposible en producción |
| Stored Procedures con `CREATE` (no idempotentes) | Los scripts SQL rompían al ejecutarse más de una vez |
| `System.Data.SqlClient` deprecado | Driver sin soporte activo, vulnerabilidades potenciales |
| `VARCHAR(50)` en campo Correo | Insuficiente para emails reales (máx. 254 caracteres según RFC 5321) |
| Sin Swagger | API no documentada, consumo desde frontend requería adivinar contratos |
| Sin versionado en URLs | Imposible evolucionar la API sin romper clientes existentes |

---

## ¿Qué se hizo?

1. **Eliminación completa de la capa de presentación**: Se removieron 10+ archivos `.cshtml` (Views), ViewBag, ViewData, TempData, Html Helpers, `_Layout.cshtml`, `_ValidationScriptsPartial.cshtml`.

2. **Conversión de Controllers MVC a API Controllers**: `MantenedorController` (MVC) → `ContactosController` (`[ApiController]`, `[Route("api/v1/[controller]")]`).

3. **Implementación del Repository Pattern**: Se creó `IContactoRepository` + `ContactoRepository` con async/await.

4. **Implementación de la capa de Servicio**: `IContactoService` + `ContactoService` con lógica de negocio, validaciones y mapeo de DTOs.

5. **DTOs separados de la entidad de dominio**: `ContactoRequestDto` (entrada), `ContactoResponseDto` (salida), `ApiResponse<T>` (wrapper de respuesta).

6. **Swagger / OpenAPI completo**: Documentación de todos los endpoints con descripciones, parámetros, ejemplos y códigos HTTP.

7. **CORS configurado**: Permite consumo desde cualquier origen en desarrollo.

8. **Migración de driver SQL**: `System.Data.SqlClient` (deprecado) → `Microsoft.Data.SqlClient` (moderno).

9. **Scripts SQL idempotentes**: 10 scripts organizados, todos seguros para ejecutarse múltiples veces.

10. **Stored Procedures refactorizados**: `CREATE OR ALTER`, `sp_Guardar` retorna `SCOPE_IDENTITY()`, actualización de `FechaModificacion` automática.

11. **Campos de auditoría**: `FechaCreacion` y `FechaModificacion` en la tabla `CONTACTO`.

---

## Arquitectura Original

```
Navegador Web
     │
     ▼
 ASP.NET MVC
     │
 Controllers  ──── Razor Views (.cshtml)
     │                    │
     │              HTML + Razor
     │
 ContactoDatos (new, sin DI)
     │
 System.Data.SqlClient
     │
 SQL Server
```

## Arquitectura Final

```
Frontend (React / Angular / Vue / Mobile)
              │
           Axios HTTP
              │
        REST API  ──── /api/v1/contactos
              │
    [ApiController] ContactosController
              │
       IContactoService
              │
       ContactoService
              │
    IContactoRepository
              │
    ContactoRepository  ──── Microsoft.Data.SqlClient
              │
        Stored Procedures
              │
          SQL Server
          DBCRUDCORE
```

---

## Endpoints

| Método | URL | Descripción | Request Body | Response |
|--------|-----|-------------|-------------|----------|
| `GET` | `/api/v1/contactos` | Lista todos los contactos | — | `200 OK` + `ApiResponse<List<ContactoResponseDto>>` |
| `GET` | `/api/v1/contactos/{id}` | Obtiene un contacto por Id | — | `200 OK` / `404 Not Found` |
| `POST` | `/api/v1/contactos` | Crea un nuevo contacto | `ContactoRequestDto` | `201 Created` + contacto creado |
| `PUT` | `/api/v1/contactos/{id}` | Actualiza un contacto | `ContactoRequestDto` | `200 OK` / `404 Not Found` |
| `DELETE` | `/api/v1/contactos/{id}` | Elimina un contacto | — | `204 No Content` / `404 Not Found` |

### Swagger UI
Disponible en: `https://localhost:{port}/swagger`

### Ejemplo de respuesta exitosa (GET)
```json
{
  "success": true,
  "message": "Lista de contactos obtenida correctamente.",
  "data": [
    {
      "idContacto": 1,
      "nombre": "Juan Pérez",
      "telefono": "+54 9 11 1234-5678",
      "correo": "juan.perez@example.com"
    }
  ]
}
```

### Ejemplo de respuesta 404
```json
{
  "success": false,
  "message": "El contacto con Id 99 no fue encontrado.",
  "data": null
}
```

### Ejemplo de consumo con Axios
```javascript
const API_BASE_URL = "https://localhost:PORT/api/v1/contactos";

class ContactoService {
    getAll()                        { return axios.get(API_BASE_URL); }
    getById(id)                     { return axios.get(`${API_BASE_URL}/${id}`); }
    create(contacto)                { return axios.post(API_BASE_URL, contacto); }
    update(id, contacto)            { return axios.put(`${API_BASE_URL}/${id}`, contacto); }
    delete(id)                      { return axios.delete(`${API_BASE_URL}/${id}`); }
}
```

---

## Base de Datos

### Tabla: CONTACTO

| Columna | Tipo | Restricciones |
|---------|------|---------------|
| `IdContacto` | `INT IDENTITY(1,1)` | `PK`, `NOT NULL` |
| `Nombre` | `NVARCHAR(100)` | `NOT NULL`, mín. 2 chars |
| `Telefono` | `NVARCHAR(50)` | `NOT NULL` |
| `Correo` | `NVARCHAR(200)` | `NOT NULL`, `UNIQUE`, formato email |
| `FechaCreacion` | `DATETIME2` | `NOT NULL`, `DEFAULT GETUTCDATE()` |
| `FechaModificacion` | `DATETIME2` | `NOT NULL`, `DEFAULT GETUTCDATE()` |

### Índices

| Nombre | Columna(s) | Tipo |
|--------|-----------|------|
| `PK_CONTACTO` | `IdContacto` | Clustered (Primary Key) |
| `UQ_CONTACTO_Correo` | `Correo` | Unique |
| `IX_CONTACTO_Nombre` | `Nombre` | Non-clustered |
| `IX_CONTACTO_Correo` | `Correo` INCLUDE(Nombre, Telefono) | Non-clustered |
| `IX_CONTACTO_FechaCreacion` | `FechaCreacion DESC` | Non-clustered |

### Stored Procedures

| Nombre | Descripción | Cambio |
|--------|-------------|--------|
| `sp_Listar` | Lista todos los contactos | `CREATE OR ALTER`, incluye audit fields |
| `sp_Obtener` | Obtiene por Id | `CREATE OR ALTER`, prefijo `@` consistente |
| `sp_Guardar` | Crea un contacto | `CREATE OR ALTER`, **retorna `SCOPE_IDENTITY()`** |
| `sp_Editar` | Actualiza un contacto | `CREATE OR ALTER`, actualiza `FechaModificacion` |
| `sp_Eliminar` | Elimina por Id | `CREATE OR ALTER`, `SET NOCOUNT OFF` para RowCount |

### Scripts SQL generados

```
Database/
├── 001_CreateDatabase.sql      ← Crea DBCRUDCORE (IF NOT EXISTS)
├── 002_CreateTables.sql        ← Crea tabla CONTACTO con constraints completos
├── 003_ForeignKeys.sql         ← Reservado (sin FK en versión actual)
├── 004_Indexes.sql             ← 3 índices de rendimiento
├── 005_SeedData.sql            ← 5 contactos de prueba
├── 006_Views.sql               ← Reservado
├── 007_Functions.sql           ← Reservado
├── 008_StoredProcedures.sql    ← 5 SPs refactorizados (CREATE OR ALTER)
├── 009_Triggers.sql            ← Reservado
└── 010_UpdateSchema.sql        ← Migración segura de BD existente
```

---

## Estructura del Proyecto

```
CRUDCORE/
├── Controllers/
│   └── ContactosController.cs      ← API REST (no MVC)
├── Models/
│   ├── Domain/
│   │   └── ContactoModel.cs        ← Entidad de dominio pura
│   ├── DTOs/
│   │   ├── ContactoRequestDto.cs   ← DTO de entrada (validaciones)
│   │   └── ContactoResponseDto.cs  ← DTO de salida (contrato público)
│   └── Common/
│       └── ApiResponse.cs          ← Wrapper de respuesta genérico
├── Repositories/
│   ├── IContactoRepository.cs      ← Interfaz (SOLID - D)
│   └── ContactoRepository.cs       ← Implementación ADO.NET + async
├── Services/
│   ├── IContactoService.cs         ← Interfaz de negocio
│   └── ContactoService.cs          ← Lógica de negocio + mapeo DTOs
├── Program.cs                      ← DI + Swagger + CORS + Controllers
├── appsettings.json                ← ConnectionString CadenaSQL
└── CRUDCORE.csproj                 ← Swashbuckle + Microsoft.Data.SqlClient
```

---

## Tecnologías

| Tecnología | Versión | Uso |
|------------|---------|-----|
| .NET | 10.0 | Runtime y framework |
| ASP.NET Core | 10.0 | Web API |
| Microsoft.Data.SqlClient | 5.2.2 | Driver ADO.NET moderno |
| Swashbuckle.AspNetCore | 6.9.0 | Swagger / OpenAPI |
| SQL Server / LocalDB | — | Base de datos |

---

## Configuración y Ejecución

### 1. Base de datos
Ejecutar los scripts SQL en orden:
```sql
-- En SQL Server Management Studio o Azure Data Studio:
-- 1. Abrir 001_CreateDatabase.sql → Ejecutar
-- 2. Abrir 002_CreateTables.sql → Ejecutar
-- 3. Abrir 004_Indexes.sql → Ejecutar
-- 4. Abrir 008_StoredProcedures.sql → Ejecutar
-- 5. (Opcional) Abrir 005_SeedData.sql → Ejecutar
```

Si la BD ya existe, ejecutar solo `010_UpdateSchema.sql` + `008_StoredProcedures.sql`.

### 2. Cadena de conexión
Verificar `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "CadenaSQL": "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=DBCRUDCORE;Integrated Security=True;TrustServerCertificate=True"
  }
}
```

### 3. Compilar y ejecutar
```bash
dotnet restore
dotnet build
dotnet run --project CRUDCORE
```

### 4. Swagger UI
Abrir en el navegador: `https://localhost:{port}/swagger`

---

## Resultado

La aplicación pasó de ser un monolito MVC con Razor Views a una **REST API limpia**, desacoplada y documentada. Ahora cualquier frontend puede consumirla de forma independiente. La arquitectura cumple con los principios **SOLID**, **Clean Architecture**, **DRY** y **KISS**.

- ✅ 0 archivos `.cshtml` — capa de presentación eliminada completamente
- ✅ 5 endpoints REST documentados con Swagger
- ✅ Códigos HTTP semánticos en todos los endpoints
- ✅ Dependency Injection en toda la cadena
- ✅ Repository Pattern con interfaz
- ✅ Capa de Servicio con lógica de negocio
- ✅ DTOs separados de la entidad de dominio
- ✅ `ApiResponse<T>` — formato de respuesta consistente
- ✅ Async/Await en toda la cadena
- ✅ 10 scripts SQL idempotentes organizados
- ✅ Stored Procedures modernizados (CREATE OR ALTER)
- ✅ Driver SQL actualizado (Microsoft.Data.SqlClient)

---

## Aprendizajes Técnicos

1. **DI nativo de ASP.NET Core es suficiente** — No se necesita reconstruir `IConfiguration` manualmente. El sistema de DI lo provee donde lo necesites.

2. **Repository Pattern + Interface = testabilidad** — Con una interfaz, el controller y el servicio son testables sin tocar la base de datos real.

3. **`bool` como retorno de operaciones es un antipatrón** — Los errores silenciados hacen imposible el debugging en producción. Las excepciones deben propagarse y loguearse.

4. **`CREATE PROCEDURE` vs `CREATE OR ALTER`** — Los scripts de BD deben ser idempotentes desde el primer día.

5. **SCOPE_IDENTITY() es necesario para REST** — Sin retornar el Id generado, es imposible devolver un `201 Created` con la URL del recurso creado (`Location` header) o el recurso completo.

6. **VARCHAR vs NVARCHAR** — Siempre usar NVARCHAR para campos de texto en aplicaciones web que pueden recibir caracteres Unicode.

7. **`ControllerBase` vs `Controller`** — En REST APIs siempre usar `ControllerBase`. `Controller` agrega soporte de Views que no se necesita y aumenta el overhead.

---

## Mejoras Futuras

| Mejora | Beneficio |
|--------|-----------|
| **JWT Authentication** | Endpoints protegidos por token |
| **Refresh Tokens** | Sesiones persistentes sin re-login |
| **Docker** | Deploy reproducible en cualquier entorno |
| **CI/CD** (GitHub Actions) | Deploy automático en cada push |
| **Unit Testing** (xUnit + Moq) | Validar lógica sin BD real |
| **Integration Testing** | Validar flujo completo HTTP |
| **Structured Logging** (Serilog) | Logs parseables en producción |
| **Health Checks** | Endpoint `/health` para monitoreo |
| **Redis Cache** | Cache de listados para mejorar rendimiento |
| **Rate Limiting** | Protección contra abuso de la API |
| **Observabilidad** (OpenTelemetry) | Trazas distribuidas |
| **Global Exception Handler** | Manejo centralizado de excepciones |
| **Pagination** | Listados paginados para escalabilidad |
| **Fluent Validation** | Validaciones más expresivas |
| **Entity Framework Core** | ORM alternativo a ADO.NET raw |
