using Microsoft.AspNetCore.Authorization;using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Data.Repository;
using WebAPI.Model;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DetalleCompraController : ControllerBase
    {
        DetalleCompraRepository _repository = new DetalleCompraRepository();

        
        [Authorize(Roles = "Admin,Vendedor")]
        [HttpGet("Get")]
        public List<DetalleCompra> Get()    
        {
            var registroDetalleCompra = _repository.Get();
            return registroDetalleCompra;
        }

        [Authorize(Roles = "Admin,Vendedor")]
        [HttpGet("CompraInactivo")]
        public List<DetalleCompra> GetInactivo()
        {
            var registroDetalleCompra = _repository.GetInactivo();
            return registroDetalleCompra;
        }

        /// <summary>
        /// Cambiar estado del producto (activar o desactivar)
        /// </summary>
        /// <param name="IdDetalleCompra">ID de la Compra</param>
        /// <param name="nuevoEstado">true para activar, false para inactivar</param>
        [HttpPut("CambiarEstado")]
        public IActionResult CambiarEstado(int IdDetalleCompra, bool nuevoEstado)
        {
            try
            {
                bool resultado = _repository.CambiarEstado(IdDetalleCompra, nuevoEstado);
                if (resultado)
                    return Ok(new { message = "Estado actualizado correctamente." });
                else
                    return NotFound(new { message = "No se encontró el IdDetalleVenta o no se pudo actualizar." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor.", error = ex.Message });
            }
        } 
    }
}
