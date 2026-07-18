// ============================================================
// Domain/ContactoModel.cs — Entidad de dominio
// ============================================================
// ANTES: Tenía [Required] de MVC (System.ComponentModel.DataAnnotations)
//        mezclados con lógica de presentación.
// AHORA: Entidad de dominio pura, sin acoplamiento a ninguna capa de UI.
//        Las validaciones de entrada se manejan en ContactoRequestDto.
// ============================================================

namespace CRUDCORE.Models.Domain
{
    /// <summary>
    /// Entidad de dominio que representa un Contacto en la base de datos.
    /// </summary>
    public class ContactoModel
    {
        public int    IdContacto { get; set; }
        public string Nombre     { get; set; } = string.Empty;
        public string Telefono   { get; set; } = string.Empty;
        public string Correo     { get; set; } = string.Empty;
    }
}
