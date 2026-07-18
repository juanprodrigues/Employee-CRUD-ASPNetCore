// ============================================================
// Repositories/ContactoRepository.cs — Implementación del repositorio
// ============================================================
// ANTES (ContactoDatos.cs):
//   - Sin interfaz
//   - Instancia Conexion() manualmente (reconstruye IConfiguration)
//   - Usa System.Data.SqlClient (deprecado)
//   - Métodos sincrónicos
//   - Errores silenciados con bool + catch que loguea en string local
//   - La conexión era re-creada en cada método con new Conexion()
//
// AHORA:
//   - Implementa IContactoRepository (SOLID - D)
//   - IConfiguration inyectado por constructor (DI nativo de ASP.NET Core)
//   - Microsoft.Data.SqlClient (driver moderno y soportado)
//   - Métodos async/await (no bloquea el thread pool)
//   - Excepciones propagadas correctamente (el servicio las maneja)
//   - Retorna int del Id generado en CreateAsync (útil para 201 Created)
// ============================================================

using CRUDCORE.Models.Domain;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CRUDCORE.Repositories
{
    /// <summary>
    /// Implementación ADO.NET del repositorio de Contactos.
    /// Utiliza Stored Procedures para todas las operaciones de base de datos.
    /// </summary>
    public class ContactoRepository : IContactoRepository
    {
        private readonly string _connectionString;

        /// <summary>
        /// Constructor. IConfiguration es inyectado por el contenedor de DI.
        /// No se reconstruye manualmente (a diferencia del patrón anterior con Conexion.cs).
        /// </summary>
        public ContactoRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("CadenaSQL")
                ?? throw new InvalidOperationException(
                    "La cadena de conexión 'CadenaSQL' no está configurada en appsettings.json.");
        }

        // ─────────────────────────────────────────────────────
        // GET ALL
        // ─────────────────────────────────────────────────────

        /// <inheritdoc/>
        public async Task<IEnumerable<ContactoModel>> GetAllAsync()
        {
            var lista = new List<ContactoModel>();

            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var cmd = new SqlCommand("sp_Listar", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                lista.Add(MapToModel(reader));
            }

            return lista;
        }

        // ─────────────────────────────────────────────────────
        // GET BY ID
        // ─────────────────────────────────────────────────────

        /// <inheritdoc/>
        public async Task<ContactoModel?> GetByIdAsync(int idContacto)
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var cmd = new SqlCommand("sp_Obtener", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@IdContacto", idContacto);

            await using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
                return MapToModel(reader);

            return null; // No encontrado → el servicio retornará 404
        }

        // ─────────────────────────────────────────────────────
        // CREATE — retorna el Id generado
        // ─────────────────────────────────────────────────────

        /// <inheritdoc/>
        public async Task<int> CreateAsync(ContactoModel contacto)
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var cmd = new SqlCommand("sp_Guardar", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Nombre",   contacto.Nombre);
            cmd.Parameters.AddWithValue("@Telefono", contacto.Telefono);
            cmd.Parameters.AddWithValue("@Correo",   contacto.Correo);

            // sp_Guardar ahora retorna el SCOPE_IDENTITY() del registro creado
            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        // ─────────────────────────────────────────────────────
        // UPDATE
        // ─────────────────────────────────────────────────────

        /// <inheritdoc/>
        public async Task<bool> UpdateAsync(ContactoModel contacto)
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var cmd = new SqlCommand("sp_Editar", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@IdContacto", contacto.IdContacto);
            cmd.Parameters.AddWithValue("@Nombre",     contacto.Nombre);
            cmd.Parameters.AddWithValue("@Telefono",   contacto.Telefono);
            cmd.Parameters.AddWithValue("@Correo",     contacto.Correo);

            var rowsAffected = await cmd.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        // ─────────────────────────────────────────────────────
        // DELETE
        // ─────────────────────────────────────────────────────

        /// <inheritdoc/>
        public async Task<bool> DeleteAsync(int idContacto)
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var cmd = new SqlCommand("sp_Eliminar", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@IdContacto", idContacto);

            var rowsAffected = await cmd.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        // ─────────────────────────────────────────────────────
        // Mapeo privado — evita repetición (DRY)
        // ─────────────────────────────────────────────────────

        private static ContactoModel MapToModel(SqlDataReader reader) => new()
        {
            IdContacto = Convert.ToInt32(reader["IdContacto"]),
            Nombre     = reader["Nombre"].ToString()   ?? string.Empty,
            Telefono   = reader["Telefono"].ToString() ?? string.Empty,
            Correo     = reader["Correo"].ToString()   ?? string.Empty
        };
    }
}
