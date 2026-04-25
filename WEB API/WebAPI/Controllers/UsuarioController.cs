using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using WebAPI.Model;
using WebAPI.Data;
using WebAPI.Data.Repository;
using WebAPI.Model.DTO;
using System.Data;
using Microsoft.AspNetCore.Authorization;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        UsuarioRepository _usuarioRepository;
        public UsuarioController(UsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;  
        }
        [HttpGet("Lista")]
        public IActionResult GetAllUsuario() 
        {
            var listaUsuario = _usuarioRepository.Get();

            return Ok(listaUsuario); // Devuelve siempre 200, incluso si está vacío
        }

        [HttpGet("ListaInactiva")]
        public IActionResult GetAllUsuarioInactivo() 
        {
            var listaUsuario = _usuarioRepository.GetInactivo();

            return Ok(listaUsuario); // Devuelve siempre 200, incluso si está vacío
        }


        //[Authorize(Roles = "Admin,Vendedor")]
        [HttpPost("RegisterNewUsuario")]
        public UsuarioReponseDTO RegisterNewUsuario(UsuarioRegisterDTO usuario)    
        {
            var result = _usuarioRepository.RegisterNewUsuario(usuario);

            return result;
        }



        [AllowAnonymous]
        [HttpPost("AuthenticateUser")]
        public UsuarioReponseDTO AuthenticateUser(UsuarioLoginDTO usuario)  
        {
            var result = _usuarioRepository.AuthenticateUser(usuario);

            return result;
        }

        [HttpPost("Logout")]
        public IActionResult Logout([FromBody] LogoutRequestDTO request)
        {

            Console.WriteLine($"Cierre de Sesión registrado para usuario: {request.NombreUsuario}, SessionID: {request.SessionId}");

            return Ok(new { message = "Sesión cerrada correctamente." });
        }


        [Authorize(Policy = "Admin")]
        [HttpDelete("DeleteById")]
        public bool DeleteUsuarioById(int id)
        {
            var result = _usuarioRepository.DeleteUsuarioById(id);
            return result;
        }

        /// <summary>
        /// Cambiar estado del producto (activar o desactivar)
        /// </summary>
        /// <param name="IdUsuario">ID de la Usuario</param>
        /// <param name="nuevoEstado">true para activar, false para inactivar</param>
        [HttpPut("CambiarEstado")]
        public IActionResult CambiarEstado(int IdUsuario, bool nuevoEstado)
        {
            try
            {
                bool resultado = _usuarioRepository.CambiarEstadoUsuario(IdUsuario, nuevoEstado);
                if (resultado)
                    return Ok(new { message = "Estado actualizado correctamente." });
                else
                    return NotFound(new { message = "No se encontró el Usuario o no se pudo actualizar." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor.", error = ex.Message });
            }
        }  
    }
}
