// ============================================================
// Models/Common/ApiResponse.cs
// ============================================================
// Wrapper genérico de respuesta. Garantiza que TODOS los endpoints
// retornen un formato JSON consistente y predecible.
//
// Estructura de respuesta exitosa:
// {
//   "success": true,
//   "message": "Contacto obtenido correctamente.",
//   "data": { ... }
// }
//
// Estructura de respuesta con error:
// {
//   "success": false,
//   "message": "El contacto con Id 99 no fue encontrado.",
//   "data": null
// }
// ============================================================

namespace CRUDCORE.Models.Common
{
    /// <summary>
    /// Wrapper genérico para todas las respuestas de la API.
    /// Garantiza un contrato de respuesta consistente y predecible.
    /// </summary>
    /// <typeparam name="T">Tipo de datos retornado en la respuesta.</typeparam>
    public class ApiResponse<T>
    {
        /// <summary>Indica si la operación fue exitosa.</summary>
        public bool Success { get; set; }

        /// <summary>Mensaje descriptivo del resultado de la operación.</summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>Datos retornados por la operación. Null en caso de error.</summary>
        public T? Data { get; set; }

        // ─── Métodos de fábrica estáticos ──────────────────────

        /// <summary>Crea una respuesta exitosa con datos.</summary>
        public static ApiResponse<T> Ok(T data, string message = "Operación realizada correctamente.")
            => new() { Success = true, Message = message, Data = data };

        /// <summary>Crea una respuesta exitosa sin datos (ej: DELETE).</summary>
        public static ApiResponse<T> OkNoData(string message = "Operación realizada correctamente.")
            => new() { Success = true, Message = message, Data = default };

        /// <summary>Crea una respuesta de error.</summary>
        public static ApiResponse<T> Fail(string message)
            => new() { Success = false, Message = message, Data = default };
    }
}
