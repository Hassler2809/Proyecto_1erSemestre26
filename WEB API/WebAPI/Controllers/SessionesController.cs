using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Model.DTO; // Usaremos el namespace de tus DTOs

namespace WebAPI.Controllers
{
    // Reemplaza 'UsuarioController' por 'SesionesController' o el nombre que uses
    // La app Flutter usa 'Autenticacion/Login' y 'Sesiones/Logout'
    [Authorize] // Requiere que el usuario esté autenticado para usar este controlador
    [Route("api/[controller]")] // Ruta base: /api/Sesiones
    [ApiController]
    public class SesionesController : ControllerBase
    {
        // DTO que la app Flutter envía al hacer logout
        public class SessionLogoutDTO
        {
            // El nombre de la propiedad debe coincidir con el body enviado desde Flutter
            public string? SessionId { get; set; }
        }

        /// <summary>
        /// Registra el cierre de sesión del usuario. 
        /// El endpoint es: POST /api/Sesiones/Logout
        /// </summary>
        /// <param name="logoutDto">Contiene el ID de sesión a cerrar.</param>
        [HttpPost("Logout")]
        public IActionResult Logout([FromBody] SessionLogoutDTO logoutDto)
        {
            if (string.IsNullOrEmpty(logoutDto.SessionId))
            {
                return BadRequest(new { message = "El ID de sesión es requerido." });
            }

            // 1. Opcional: Obtener el ID del usuario del token JWT (User.FindFirst...)
            // Esto asegura que solo el dueño del token pueda cerrar su sesión.

            // 2. LÓGICA CLAVE: Usa tu SesionRepository (si existe) para:
            //    - Buscar el SessionId en la base de datos (Ej: tabla SesionesActivas).
            //    - Marcar la sesión como inactiva o eliminar el registro.

            // System.Console.WriteLine($"[LOGOUT] Intentando cerrar sesión: {logoutDto.SessionId}");

            // En este punto, asumo que la lógica de backend para invalidar la sesión se ejecutó.

            // Retorna 200 OK para que la app Flutter pueda proceder a limpiar el token local.
            return Ok(new { message = "Sesión cerrada correctamente." });
        }
    }
}