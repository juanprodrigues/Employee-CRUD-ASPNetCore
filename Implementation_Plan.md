# Migración ASP.NET MVC → REST API — Employee-CRUD-ASPNetCore

## Análisis del Estado Actual

La aplicación es un CRUD de **Contactos** (no empleados) construida con ASP.NET Core MVC (net10.0). Su arquitectura presenta múltiples problemas que impiden escalar o desacoplar el frontend.

### Inventario de archivos existentes

| Archivo | Tipo | Problema |
|---|---|---|
| `HomeController.cs` | Controller MVC | Retorna `View()` |
| `MantenedorController.cs` | Controller MVC | Retorna `View()`, instancia directamente `ContactoDatos` (sin DI) |
| `ContactoModel.cs` | Model | Contiene anotaciones de validación MVC (`[Required]`) |
| `ErrorViewModel.cs` | ViewModel | Ligado a la vista de error MVC |
| `Conexion.cs` | Acceso a datos | Lee `appsettings.json` manualmente (antipatrón, ignora DI) |
| `ContactoDatos.cs` | Repositorio implícito | Sin interfaz, sin DI, lógica de negocio mezclada con acceso a datos |
| `Program.cs` | Entry point | Registra Views, Razor, rutas MVC tradicionales |
| `CRUDCORE.csproj` | Proyecto | Referencia `Razor.RuntimeCompilation` y paquetes MVC innecesarios |
| `appsettings.json` | Config | Connection string bien definida (se conserva) |
| `Views/**/*.cshtml` | Razor Views (7 archivos) | **Deben ser eliminadas completamente** |

### Problemas arquitectónicos detectados

1. **`MantenedorController`** instancia `ContactoDatos` con `new` — viola DI y hace el código inprobable.
2. **`Conexion.cs`** reconstruye `IConfiguration` manualmente desde el sistema de archivos — antipatrón grave en ASP.NET Core.
3. **Sin interfaz en el repositorio** — imposible mockear/testear o cambiar la implementación.
4. **Sin capa de Servicio** — la lógica de negocio está dispersa entre controller y datos.
5. **Sin Swagger** — la API no está documentada.
6. **`bool` como retorno de operaciones** — silencia errores (el `catch` solo loguea en string local).
7. **Los Stored Procedures originales no son idempotentes** — usan `CREATE` sin verificar existencia.
8. **`System.Data.SqlClient`** — paquete deprecado; se debe migrar a `Microsoft.Data.SqlClient`.

---

## Arquitectura Final

```
Frontend (Axios / Cualquier cliente HTTP)
        │
        ▼
  REST API  ─── /api/v1/contactos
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
  SQL Server (DBCRUDCORE)
        │
  Stored Procedures (idempotentes)
```

---

## Propuesta de Cambios

### Módulo 1 — Proyecto (.csproj + Program.cs)

#### [MODIFY] [CRUDCORE.csproj](file:///c:/Users/JuanPC/Documents/.net/Employee-CRUD-ASPNetCore/CRUDCORE/CRUDCORE.csproj)
- Eliminar `Razor.RuntimeCompilation` y `CodeGeneration.Design`
- Agregar `Swashbuckle.AspNetCore`, `Microsoft.Data.SqlClient`, `Microsoft.AspNetCore.OpenApi`

#### [MODIFY] [Program.cs](file:///c:/Users/JuanPC/Documents/.net/Employee-CRUD-ASPNetCore/CRUDCORE/Program.cs)
- Eliminar `AddControllersWithViews`, `AddRazorPages`, rutas MVC y handler de error MVC
- Agregar `AddControllers`, `AddEndpointsApiExplorer`, `AddSwaggerGen`
- Registrar `IContactoRepository`, `IContactoService` en DI
- Agregar CORS para permitir el frontend
- Configurar middleware de Swagger (UI + JSON)
- Mapear `MapControllers()` en lugar de `MapControllerRoute`

---

### Módulo 2 — Modelos, DTOs y Respuestas

#### [MODIFY] [ContactoModel.cs](file:///c:/Users/JuanPC/Documents/.net/Employee-CRUD-ASPNetCore/CRUDCORE/Models/ContactoModel.cs)
- Moverlo a `Domain/` y limpiar anotaciones MVC (queda como entidad de dominio puro)

#### [DELETE] [ErrorViewModel.cs](file:///c:/Users/JuanPC/Documents/.net/Employee-CRUD-ASPNetCore/CRUDCORE/Models/ErrorViewModel.cs)
- No aplica en API REST

#### [NEW] `Models/DTOs/ContactoRequestDto.cs`
- Propiedades: `Nombre`, `Telefono`, `Correo` con validación vía DataAnnotations

#### [NEW] `Models/DTOs/ContactoResponseDto.cs`
- Propiedades: `IdContacto`, `Nombre`, `Telefono`, `Correo`

#### [NEW] `Models/Common/ApiResponse.cs`
- Wrapper genérico `ApiResponse<T>` con `Success`, `Message`, `Data`, `StatusCode`

---

### Módulo 3 — Capa de Repositorio

#### [DELETE] `Datos/Conexion.cs`
- Reemplazado por `IConfiguration` inyectado correctamente

#### [NEW] `Repositories/IContactoRepository.cs`
- Interfaz: `GetAllAsync`, `GetByIdAsync`, `CreateAsync`, `UpdateAsync`, `DeleteAsync`

#### [MODIFY] `Datos/ContactoDatos.cs` → **[NEW]** `Repositories/ContactoRepository.cs`
- Implementa `IContactoRepository`
- Usa `IConfiguration` inyectado vía DI (no reconstruye manualmente)
- Migra de `System.Data.SqlClient` a `Microsoft.Data.SqlClient`
- Manejo de excepciones correcto (propaga la excepción, no silencia)
- Métodos `async/await`

---

### Módulo 4 — Capa de Servicio

#### [NEW] `Services/IContactoService.cs`
- Interfaz con métodos de negocio

#### [NEW] `Services/ContactoService.cs`
- Implementa lógica de negocio
- Valida existencia antes de Update/Delete (retorna 404 si no existe)
- Mapea entre `ContactoModel` ↔ DTOs

---

### Módulo 5 — Controllers API

#### [DELETE] `Controllers/HomeController.cs`
- No tiene equivalente en REST

#### [MODIFY] `Controllers/MantenedorController.cs` → **reemplazado por** `Controllers/ContactosController.cs`
- `[ApiController]`, `[Route("api/v1/[controller]")]`
- `GET /api/v1/contactos` → `200 OK` con lista
- `GET /api/v1/contactos/{id}` → `200 OK` o `404 Not Found`
- `POST /api/v1/contactos` → `201 Created`
- `PUT /api/v1/contactos/{id}` → `200 OK` o `404 Not Found`
- `DELETE /api/v1/contactos/{id}` → `204 No Content` o `404 Not Found`
- Documentación XML para Swagger en cada endpoint

---

### Módulo 6 — Eliminación de Views

#### [DELETE] `Views/` (directorio completo)
- `Mantenedor/Editar.cshtml`
- `Mantenedor/Eliminar.cshtml`
- `Mantenedor/Guardar.cshtml`
- `Mantenedor/Listar.cshtml`
- `Shared/Error.cshtml`
- `Shared/_Layout.cshtml`
- `Shared/_Layout.cshtml.css`
- `Shared/_ValidationScriptsPartial.cshtml`
- `_ViewImports.cshtml`
- `_ViewStart.cshtml`
- `Home/` (si existe)

---

### Módulo 7 — Base de Datos

Carpeta nueva: `Database/`

| Archivo | Contenido |
|---|---|
| `001_CreateDatabase.sql` | `IF NOT EXISTS` → crea `DBCRUDCORE` |
| `002_CreateTables.sql` | `CREATE TABLE` idempotente con constraints completos |
| `003_ForeignKeys.sql` | Reservado (tabla única, sin FK por ahora) |
| `004_Indexes.sql` | Índices en `Nombre`, `Correo` |
| `005_SeedData.sql` | Datos de prueba |
| `008_StoredProcedures.sql` | `CREATE OR ALTER PROCEDURE` para los 5 SPs |

---

## Open Questions

> [!IMPORTANT]
> **Nombre del dominio**: El proyecto se llama "Employee-CRUD" pero el modelo es `Contacto`. ¿Querés renombrar la entidad a `Employee`/`Empleado` o mantenemos `Contacto`?

> [!IMPORTANT]
> **Puerto de la API**: El ejemplo Axios usa `http://localhost:8080`. ¿Confirmamos ese puerto, o usamos el puerto por defecto de Kestrel (`https://localhost:7xxx`)?

> [!NOTE]
> **CORS**: Asumo que el frontend correrá en `http://localhost:3000` o similar. Configuraré CORS para `*` en desarrollo, que se puede restringir en producción.

> [!NOTE]
> **Framework target**: El proyecto apunta a `net10.0`. Se conservará ese target framework.

---

## Verification Plan

### Build
```bash
dotnet build CRUDCORE/CRUDCORE.csproj
```

### Swagger UI
Navegar a `https://localhost:{port}/swagger` — deben aparecer todos los endpoints documentados.

### Manual (Swagger UI / curl)
- `GET /api/v1/contactos` → `200 []`
- `POST /api/v1/contactos` con body JSON → `201`
- `GET /api/v1/contactos/1` → `200` con datos
- `PUT /api/v1/contactos/1` → `200`
- `DELETE /api/v1/contactos/1` → `204`
- `GET /api/v1/contactos/9999` → `404`
- `POST /api/v1/contactos` con body inválido → `400`
