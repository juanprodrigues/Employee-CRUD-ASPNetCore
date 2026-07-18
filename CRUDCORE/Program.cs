// ============================================================
// Program.cs — Entry point de la REST API
// ============================================================
// ANTES: AddControllersWithViews + AddRazorPages + MapControllerRoute
// AHORA: AddControllers + Swagger + CORS + MapControllers
// ============================================================

using System.Reflection;
using CRUDCORE.Repositories;
using CRUDCORE.Services;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ─────────────────────────────────────────────
// 1. Controllers (sin Views)
// ─────────────────────────────────────────────
builder.Services.AddControllers();

// ─────────────────────────────────────────────
// 2. Swagger / OpenAPI
// ─────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title       = "Contactos REST API",
        Version     = "v1",
        Description = "API RESTful para la gestión de contactos. " +
                      "Migrada desde ASP.NET MVC a una arquitectura 100% REST.",
        Contact = new OpenApiContact
        {
            Name  = "Employee-CRUD-ASPNetCore",
            Email = "dev@example.com"
        }
    });

    // Habilita los comentarios XML generados desde ///
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    options.IncludeXmlComments(xmlPath);
});

// ─────────────────────────────────────────────
// 3. CORS — permite cualquier origen en desarrollo
//    Restricción por dominio en producción
// ─────────────────────────────────────────────
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

// ─────────────────────────────────────────────
// 4. Dependency Injection — Repositorios y Servicios
// ─────────────────────────────────────────────
builder.Services.AddScoped<IContactoRepository, ContactoRepository>();
builder.Services.AddScoped<IContactoService, ContactoService>();

// ─────────────────────────────────────────────
// 5. Build de la aplicación
// ─────────────────────────────────────────────
var app = builder.Build();

// ─────────────────────────────────────────────
// 6. Middleware pipeline
// ─────────────────────────────────────────────
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Contactos API v1");
        c.RoutePrefix = "swagger"; // Acceso en /swagger
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();
