// ============================================================
// Services/IContactoService.cs — Interfaz de servicio
// ============================================================
// Define las operaciones de negocio disponibles.
// El Controller depende únicamente de esta interfaz (SOLID - D).
// ============================================================

using CRUDCORE.Models.Common;
using CRUDCORE.Models.DTOs;

namespace CRUDCORE.Services
{
    /// <summary>
    /// Contrato de lógica de negocio para la entidad Contacto.
    /// </summary>
    public interface IContactoService
    {
        /// <summary>Obtiene la lista completa de contactos.</summary>
        Task<ApiResponse<IEnumerable<ContactoResponseDto>>> GetAllAsync();

        /// <summary>Obtiene un contacto por Id. Retorna 404 si no existe.</summary>
        Task<ApiResponse<ContactoResponseDto>> GetByIdAsync(int idContacto);

        /// <summary>Crea un nuevo contacto. Retorna el contacto creado con su Id.</summary>
        Task<ApiResponse<ContactoResponseDto>> CreateAsync(ContactoRequestDto request);

        /// <summary>Actualiza un contacto existente. Retorna 404 si no existe.</summary>
        Task<ApiResponse<ContactoResponseDto>> UpdateAsync(int idContacto, ContactoRequestDto request);

        /// <summary>Elimina un contacto. Retorna 404 si no existe.</summary>
        Task<ApiResponse<bool>> DeleteAsync(int idContacto);
    }
}
