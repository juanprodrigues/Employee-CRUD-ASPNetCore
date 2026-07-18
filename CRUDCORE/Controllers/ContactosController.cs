// ============================================================
// Controllers/ContactosController.cs — REST API Controller
// ============================================================
// ANTES (MantenedorController.cs):
//   - Heredaba de Controller (MVC con Views)
//   - Retornaba View(), RedirectToAction()
//   - Instanciaba ContactoDatos con new (sin DI)
//   - Sin documentación de API
//   - Sin códigos HTTP semánticos
//
// AHORA:
//   - Hereda de ControllerBase (sin soporte de Views)
//   - [ApiController] — validación automática de modelo, binding desde body
//   - [Route("api/v1/[controller]")] — versión en la URL
//   - Usa IContactoService inyectado por constructor (DI)
//   - Retorna únicamente ActionResult<ApiResponse<T>>
//   - Códigos HTTP semánticos: 200, 201, 204, 400, 404, 500
//   - Documentación XML completa para Swagger
// ============================================================

using CRUDCORE.Models.Common;
using CRUDCORE.Models.DTOs;
using CRUDCORE.Services;
using Microsoft.AspNetCore.Mvc;

namespace CRUDCORE.Controllers
{
    /// <summary>
    /// Controller REST para la gestión de Contactos.
    /// Todos los endpoints retornan JSON. No existe ninguna View asociada.
    /// </summary>
    [ApiController]
    [Route("api/v1/[controller]")]
    [Produces("application/json")]
    public class ContactosController : ControllerBase
    {
        private readonly IContactoService _service;
        private readonly ILogger<ContactosController> _logger;

        public ContactosController(IContactoService service, ILogger<ContactosController> logger)
        {
            _service = service;
            _logger  = logger;
        }

        // ─────────────────────────────────────────────────────
        // GET /api/v1/contactos
        // ─────────────────────────────────────────────────────

        /// <summary>
        /// Obtiene la lista completa de contactos.
        /// </summary>
        /// <remarks>
        /// Ejemplo de respuesta exitosa:
        ///
        ///     GET /api/v1/contactos
        ///     {
        ///         "success": true,
        ///         "message": "Lista de contactos obtenida correctamente.",
        ///         "data": [
        ///             {
        ///                 "idContacto": 1,
        ///                 "nombre": "Juan Pérez",
        ///                 "telefono": "+54 9 11 1234-5678",
        ///                 "correo": "juan.perez@email.com"
        ///             }
        ///         ]
        ///     }
        /// </remarks>
        /// <response code="200">Lista de contactos obtenida correctamente.</response>
        /// <response code="500">Error interno del servidor.</response>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<ContactoResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _service.GetAllAsync();

            if (!response.Success)
                return StatusCode(StatusCodes.Status500InternalServerError, response);

            return Ok(response);
        }

        // ─────────────────────────────────────────────────────
        // GET /api/v1/contactos/{id}
        // ─────────────────────────────────────────────────────

        /// <summary>
        /// Obtiene un contacto específico por su Id.
        /// </summary>
        /// <param name="id">Identificador único del contacto.</param>
        /// <remarks>
        /// Ejemplo de respuesta exitosa:
        ///
        ///     GET /api/v1/contactos/1
        ///     {
        ///         "success": true,
        ///         "message": "Contacto obtenido correctamente.",
        ///         "data": {
        ///             "idContacto": 1,
        ///             "nombre": "Juan Pérez",
        ///             "telefono": "+54 9 11 1234-5678",
        ///             "correo": "juan.perez@email.com"
        ///         }
        ///     }
        /// </remarks>
        /// <response code="200">Contacto encontrado y retornado correctamente.</response>
        /// <response code="404">No existe un contacto con el Id proporcionado.</response>
        /// <response code="500">Error interno del servidor.</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<ContactoResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var response = await _service.GetByIdAsync(id);

            if (!response.Success)
            {
                // Si el mensaje indica "no fue encontrado" → 404, sino → 500
                if (response.Message.Contains("no fue encontrado", StringComparison.OrdinalIgnoreCase))
                    return NotFound(response);

                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }

            return Ok(response);
        }

        // ─────────────────────────────────────────────────────
        // POST /api/v1/contactos
        // ─────────────────────────────────────────────────────

        /// <summary>
        /// Crea un nuevo contacto.
        /// </summary>
        /// <param name="request">Datos del contacto a crear.</param>
        /// <remarks>
        /// Ejemplo de body:
        ///
        ///     POST /api/v1/contactos
        ///     {
        ///         "nombre": "Juan Pérez",
        ///         "telefono": "+54 9 11 1234-5678",
        ///         "correo": "juan.perez@email.com"
        ///     }
        /// </remarks>
        /// <response code="201">Contacto creado correctamente. Retorna el contacto con el Id generado.</response>
        /// <response code="400">Los datos de entrada no son válidos (validación fallida).</response>
        /// <response code="500">Error interno del servidor.</response>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<ContactoResponseDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] ContactoRequestDto request)
        {
            // [ApiController] ya retorna 400 automáticamente si ModelState es inválido.
            // Este método solo se ejecuta si el modelo es válido.

            var response = await _service.CreateAsync(request);

            if (!response.Success)
                return StatusCode(StatusCodes.Status500InternalServerError, response);

            return CreatedAtAction(
                nameof(GetById),
                new { id = response.Data!.IdContacto },
                response);
        }

        // ─────────────────────────────────────────────────────
        // PUT /api/v1/contactos/{id}
        // ─────────────────────────────────────────────────────

        /// <summary>
        /// Actualiza completamente un contacto existente.
        /// </summary>
        /// <param name="id">Identificador del contacto a actualizar.</param>
        /// <param name="request">Nuevos datos del contacto.</param>
        /// <remarks>
        /// Ejemplo de body:
        ///
        ///     PUT /api/v1/contactos/1
        ///     {
        ///         "nombre": "Juan Pérez Actualizado",
        ///         "telefono": "+54 9 11 9999-0000",
        ///         "correo": "nuevo.correo@email.com"
        ///     }
        /// </remarks>
        /// <response code="200">Contacto actualizado correctamente.</response>
        /// <response code="400">Los datos de entrada no son válidos.</response>
        /// <response code="404">No existe un contacto con el Id proporcionado.</response>
        /// <response code="500">Error interno del servidor.</response>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<ContactoResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] ContactoRequestDto request)
        {
            var response = await _service.UpdateAsync(id, request);

            if (!response.Success)
            {
                if (response.Message.Contains("no fue encontrado", StringComparison.OrdinalIgnoreCase))
                    return NotFound(response);

                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }

            return Ok(response);
        }

        // ─────────────────────────────────────────────────────
        // DELETE /api/v1/contactos/{id}
        // ─────────────────────────────────────────────────────

        /// <summary>
        /// Elimina un contacto por su Id.
        /// </summary>
        /// <param name="id">Identificador del contacto a eliminar.</param>
        /// <remarks>
        /// En caso de éxito retorna 204 No Content (sin body).
        /// En caso de no encontrar el recurso retorna 404 con mensaje descriptivo.
        /// </remarks>
        /// <response code="204">Contacto eliminado correctamente. Sin contenido en la respuesta.</response>
        /// <response code="404">No existe un contacto con el Id proporcionado.</response>
        /// <response code="500">Error interno del servidor.</response>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var response = await _service.DeleteAsync(id);

            if (!response.Success)
            {
                if (response.Message.Contains("no fue encontrado", StringComparison.OrdinalIgnoreCase))
                    return NotFound(response);

                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }

            return NoContent(); // 204 — DELETE exitoso no retorna body
        }
    }
}
