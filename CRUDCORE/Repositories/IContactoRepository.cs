// ============================================================
// Repositories/IContactoRepository.cs — Interfaz del repositorio
// ============================================================
// Define el contrato de acceso a datos para la entidad Contacto.
// La interfaz permite:
//  - Testear con mocks (sin tocar la BD)
//  - Cambiar la implementación (ADO.NET → EF → Dapper) sin tocar la lógica
//  - Principio de Inversión de Dependencias (SOLID - D)
// ============================================================

using CRUDCORE.Models.Domain;

namespace CRUDCORE.Repositories
{
    /// <summary>
    /// Contrato de acceso a datos para la entidad Contacto.
    /// </summary>
    public interface IContactoRepository
    {
        /// <summary>Obtiene todos los contactos.</summary>
        Task<IEnumerable<ContactoModel>> GetAllAsync();

        /// <summary>Obtiene un contacto por su identificador. Retorna null si no existe.</summary>
        Task<ContactoModel?> GetByIdAsync(int idContacto);

        /// <summary>Crea un nuevo contacto y retorna el Id generado.</summary>
        Task<int> CreateAsync(ContactoModel contacto);

        /// <summary>Actualiza un contacto existente. Retorna true si se actualizó al menos una fila.</summary>
        Task<bool> UpdateAsync(ContactoModel contacto);

        /// <summary>Elimina un contacto por su Id. Retorna true si se eliminó al menos una fila.</summary>
        Task<bool> DeleteAsync(int idContacto);
    }
}
