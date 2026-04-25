using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Data.Repository;
using WebAPI.Model;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventarioController : ControllerBase
    {
        InventarioRepository repository = new InventarioRepository();

        
        [Authorize(Roles = "Admin,Vendedor")]
        [HttpGet("Get")]
        public List<Inventario> GetAllInventario()
        {
            var ListaInventario = repository.GetAllInventario();
            return ListaInventario;
        }

        [Authorize(Roles = "Admin,Vendedor")]
        [HttpGet("InventarioInactivo")]
        public List<Inventario> GetAllInventarioInactivo()
        {
            var ListaInventario = repository.GetAllInventarioInactivo();
            return ListaInventario;
        }
        
        [Authorize(Policy = "Admin")]
        [HttpDelete("DeleteById")]
        public bool DeleteInventarioById(int id)
        {
            var result = repository.DeleteInventarioById(id);
            return result;
        }

        /// <summary>
        /// Cambiar estado del producto (activar o desactivar)
        /// </summary>
        /// <param name="idInventario">ID del Inventario</param>
        /// <param name="nuevoEstado">true para activar, false para inactivar</param>
        [HttpPut("CambiarEstado")]
        public IActionResult CambiarEstadoInventario(int idInventario, bool nuevoEstado)
        {
            try
            {
                bool resultado = repository.CambiarEstadoInventario(idInventario, nuevoEstado);
                if (resultado)
                    return Ok(new { message = "Estado actualizado correctamente." });
                else
                    return NotFound(new { message = "No se encontró el Inventario o no se pudo actualizar." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor.", error = ex.Message });
            }
        }  

    }
}
