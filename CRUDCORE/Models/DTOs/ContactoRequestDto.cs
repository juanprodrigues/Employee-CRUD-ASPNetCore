// ============================================================
// Models/DTOs/ContactoRequestDto.cs
// ============================================================
// DTO para recibir datos del cliente en POST y PUT.
// Contiene las validaciones de entrada (DataAnnotations).
// El Controller valida automáticamente con [ApiController].
// ============================================================

using System.ComponentModel.DataAnnotations;

namespace CRUDCORE.Models.DTOs
{
    /// <summary>
    /// DTO de entrada para crear o actualizar un contacto.
    /// </summary>
    public class ContactoRequestDto
    {
        /// <summary>Nombre completo del contacto.</summary>
        /// <example>Juan Pérez</example>
        [Required(ErrorMessage = "El campo Nombre es obligatorio.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "El Nombre debe tener entre 2 y 100 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        /// <summary>Número de teléfono del contacto.</summary>
        /// <example>+54 9 11 1234-5678</example>
        [Required(ErrorMessage = "El campo Teléfono es obligatorio.")]
        [StringLength(50, ErrorMessage = "El Teléfono no puede superar los 50 caracteres.")]
        public string Telefono { get; set; } = string.Empty;

        /// <summary>Dirección de correo electrónico del contacto.</summary>
        /// <example>juan.perez@email.com</example>
        [Required(ErrorMessage = "El campo Correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "El formato del Correo no es válido.")]
        [StringLength(200, ErrorMessage = "El Correo no puede superar los 200 caracteres.")]
        public string Correo { get; set; } = string.Empty;
    }
}
