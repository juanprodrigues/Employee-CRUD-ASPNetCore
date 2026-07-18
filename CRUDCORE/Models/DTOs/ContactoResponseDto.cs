// ============================================================
// Models/DTOs/ContactoResponseDto.cs
// ============================================================
// DTO de salida. Define exactamente qué datos se exponen al cliente.
// Desacopla la entidad de dominio del contrato público de la API.
// ============================================================

namespace CRUDCORE.Models.DTOs
{
    /// <summary>
    /// DTO de salida que representa un contacto retornado por la API.
    /// </summary>
    public class ContactoResponseDto
    {
        /// <summary>Identificador único del contacto.</summary>
        /// <example>1</example>
        public int IdContacto { get; set; }

        /// <summary>Nombre completo del contacto.</summary>
        /// <example>Juan Pérez</example>
        public string Nombre { get; set; } = string.Empty;

        /// <summary>Número de teléfono del contacto.</summary>
        /// <example>+54 9 11 1234-5678</example>
        public string Telefono { get; set; } = string.Empty;

        /// <summary>Dirección de correo electrónico del contacto.</summary>
        /// <example>juan.perez@email.com</example>
        public string Correo { get; set; } = string.Empty;
    }
}
