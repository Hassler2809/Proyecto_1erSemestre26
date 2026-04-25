using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Data.Repository;
using WebAPI.Model;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
   [ApiController]
   public class DetalleVentaController : ControllerBase
    {
        DetalleVentaRepository _repository = new DetalleVentaRepository();

/* 
        [Authorize(Roles = "Admin,Vendedor")] */
        [HttpGet("Get")]
        public List<DetalleVenta> Get() 
        {
            var registroDetalleVenta = _repository.Get();
            return registroDetalleVenta;
        }

        [Authorize(Roles = "Admin,Vendedor")]
        [HttpGet("VentaInactivo")]
        public List<DetalleVenta> GetInactivo()
        {
            var registroDetalleVenta = _repository.GetInactivo();
            return registroDetalleVenta;
        }
        /// <summary>
        /// Cambiar estado del producto (activar o desactivar)
        /// </summary>
        /// <param name="IdDetalleVenta">ID de la venta</param>
        /// <param name="nuevoEstado">true para activar, false para inactivar</param>
        [HttpPut("CambiarEstado")]
        public IActionResult CambiarEstado(int IdDetalleVenta, bool nuevoEstado)
        {
            try
            {
                bool resultado = _repository.CambiarEstado(IdDetalleVenta, nuevoEstado);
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
