// ============================================================
// Services/ContactoService.cs — Lógica de negocio
// ============================================================
// ANTES: No existía capa de servicio. El controller llamaba
//        directamente a ContactoDatos con acoplamiento fuerte.
//
// AHORA:
//   - Orquesta llamadas al repositorio
//   - Valida existencia antes de UPDATE y DELETE → retorna 404 apropiado
//   - Mapea entidad de dominio ↔ DTOs (sin AutoMapper, manual y transparente)
//   - Maneja excepciones y retorna ApiResponse<T> estructurado
//   - El controller solo traduce ApiResponse → HTTP status code
// ============================================================

using CRUDCORE.Models.Common;
using CRUDCORE.Models.Domain;
using CRUDCORE.Models.DTOs;
using CRUDCORE.Repositories;

namespace CRUDCORE.Services
{
    /// <summary>
    /// Implementación de la lógica de negocio para la entidad Contacto.
    /// </summary>
    public class ContactoService : IContactoService
    {
        private readonly IContactoRepository _repository;
        private readonly ILogger<ContactoService> _logger;

        public ContactoService(IContactoRepository repository, ILogger<ContactoService> logger)
        {
            _repository = repository;
            _logger      = logger;
        }

        // ─────────────────────────────────────────────────────
        // GET ALL
        // ─────────────────────────────────────────────────────

        /// <inheritdoc/>
        public async Task<ApiResponse<IEnumerable<ContactoResponseDto>>> GetAllAsync()
        {
            try
            {
                var contactos = await _repository.GetAllAsync();
                var dtos      = contactos.Select(MapToResponseDto);
                return ApiResponse<IEnumerable<ContactoResponseDto>>
                    .Ok(dtos, "Lista de contactos obtenida correctamente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la lista de contactos.");
                return ApiResponse<IEnumerable<ContactoResponseDto>>
                    .Fail("Ocurrió un error interno al obtener los contactos.");
            }
        }

        // ─────────────────────────────────────────────────────
        // GET BY ID
        // ─────────────────────────────────────────────────────

        /// <inheritdoc/>
        public async Task<ApiResponse<ContactoResponseDto>> GetByIdAsync(int idContacto)
        {
            try
            {
                var contacto = await _repository.GetByIdAsync(idContacto);
                if (contacto is null)
                    return ApiResponse<ContactoResponseDto>
                        .Fail($"El contacto con Id {idContacto} no fue encontrado.");

                return ApiResponse<ContactoResponseDto>
                    .Ok(MapToResponseDto(contacto), "Contacto obtenido correctamente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener el contacto con Id {IdContacto}.", idContacto);
                return ApiResponse<ContactoResponseDto>
                    .Fail($"Ocurrió un error interno al obtener el contacto con Id {idContacto}.");
            }
        }

        // ─────────────────────────────────────────────────────
        // CREATE
        // ─────────────────────────────────────────────────────

        /// <inheritdoc/>
        public async Task<ApiResponse<ContactoResponseDto>> CreateAsync(ContactoRequestDto request)
        {
            try
            {
                var entidad = MapToDomain(request);
                var nuevoId = await _repository.CreateAsync(entidad);

                // Recuperamos el contacto recién creado para incluirlo en la respuesta
                var creado = await _repository.GetByIdAsync(nuevoId);
                return ApiResponse<ContactoResponseDto>
                    .Ok(MapToResponseDto(creado!), "Contacto creado correctamente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear el contacto.");
                return ApiResponse<ContactoResponseDto>
                    .Fail("Ocurrió un error interno al crear el contacto.");
            }
        }

        // ─────────────────────────────────────────────────────
        // UPDATE
        // ─────────────────────────────────────────────────────

        /// <inheritdoc/>
        public async Task<ApiResponse<ContactoResponseDto>> UpdateAsync(int idContacto, ContactoRequestDto request)
        {
            try
            {
                // Verificar existencia antes de actualizar
                var existente = await _repository.GetByIdAsync(idContacto);
                if (existente is null)
                    return ApiResponse<ContactoResponseDto>
                        .Fail($"El contacto con Id {idContacto} no fue encontrado.");

                var entidad = MapToDomain(request);
                entidad.IdContacto = idContacto;

                await _repository.UpdateAsync(entidad);

                var actualizado = await _repository.GetByIdAsync(idContacto);
                return ApiResponse<ContactoResponseDto>
                    .Ok(MapToResponseDto(actualizado!), "Contacto actualizado correctamente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar el contacto con Id {IdContacto}.", idContacto);
                return ApiResponse<ContactoResponseDto>
                    .Fail($"Ocurrió un error interno al actualizar el contacto con Id {idContacto}.");
            }
        }

        // ─────────────────────────────────────────────────────
        // DELETE
        // ─────────────────────────────────────────────────────

        /// <inheritdoc/>
        public async Task<ApiResponse<bool>> DeleteAsync(int idContacto)
        {
            try
            {
                // Verificar existencia antes de eliminar
                var existente = await _repository.GetByIdAsync(idContacto);
                if (existente is null)
                    return ApiResponse<bool>
                        .Fail($"El contacto con Id {idContacto} no fue encontrado.");

                await _repository.DeleteAsync(idContacto);
                return ApiResponse<bool>
                    .OkNoData("Contacto eliminado correctamente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar el contacto con Id {IdContacto}.", idContacto);
                return ApiResponse<bool>
                    .Fail($"Ocurrió un error interno al eliminar el contacto con Id {idContacto}.");
            }
        }

        // ─────────────────────────────────────────────────────
        // Mapeos privados (DRY — sin AutoMapper, transparentes)
        // ─────────────────────────────────────────────────────

        private static ContactoResponseDto MapToResponseDto(ContactoModel model) => new()
        {
            IdContacto = model.IdContacto,
            Nombre     = model.Nombre,
            Telefono   = model.Telefono,
            Correo     = model.Correo
        };

        private static ContactoModel MapToDomain(ContactoRequestDto dto) => new()
        {
            Nombre   = dto.Nombre,
            Telefono = dto.Telefono,
            Correo   = dto.Correo
        };
    }
}
