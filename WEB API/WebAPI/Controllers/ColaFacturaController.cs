using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Data.Repository;
using WebAPI.Model;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ColaFacturaController : ControllerBase
    {
        ColaFacturaRepository _repository = new ColaFacturaRepository();

        [Authorize(Roles = "Admin,Vendedor")]
        [HttpGet("FacturaNoImpresa")]
        public List<ColaFactura> GetMostrarCola()   
        {
            //Llenar la cola con las facturas desde la base de datos
          _repository.LlenarColaDesdeDB();
          //Mostrar la lista de facturas no impresas desde la cola
           var facturasNoImpresas = _repository.MostrarFacturasNoImpresas();
            return facturasNoImpresas;

        }

        [Authorize(Roles = "Admin,Vendedor")]
        [HttpPost("ImprimirFactura")]
        public IActionResult Imprimir()
        {
            try
            {
                // Obtener el IdUsuario desde el token (claims)
                var idUsuarioClaim = User.Claims.FirstOrDefault(c => c.Type == "IdUsuario");
                if (idUsuarioClaim == null)
                    return Unauthorized("No se encontró el IdUsuario en el token.");

                int idUsuario = int.Parse(idUsuarioClaim.Value);

                // Llamar al método Imprimir pasando el IdUsuario
                _repository.Imprimir(idUsuario);

                return Ok("Factura impresa y actualizada correctamente.");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al imprimir y actualizar el estado de impresión: {ex.Message}");
            }
        }



[HttpGet("FacturaImpresas")]
public IActionResult GetFacturasImpresas()
{
    try
    {
        // Este método debe devolver una lista de ColaFactura con todos los datos necesarios
        var facturasImpresas = _repository.GetFacturasImpresas();

        return Ok(facturasImpresas); // Devuelve 200 OK con los datos
    }
    catch (Exception ex)
    {
        // Devuelve 400 BadRequest con el mensaje de error
        return BadRequest("Error al obtener facturas impresas: " + ex.Message);
    }
}


        [HttpGet("DetalleFactura/{idFactura}")]
        public IActionResult ObtenerDetalleFactura(int idFactura)
        {
            try
            {
                var detalle = _repository.ObtenerDetalleFacturaPorId(idFactura);

                if (detalle == null)
                    return NotFound(new { message = "No se encontró la factura con el ID proporcionado." });

                return Ok(detalle);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno al obtener los detalles de la factura.", error = ex.Message });
            }
        }

        /// <summary>
        /// Cambiar estado del producto (activar o desactivar)
        /// </summary>
        /// <param name="IdFactura">ID de la Compra</param>
        /// <param name="nuevoEstadoImpresion">true para activar, false para inactivar</param>
        [HttpPut("CambiarEstado")]
        public IActionResult CambiarEstado(int IdFactura, bool nuevoEstadoImpresion)
        {
            try
            {
                bool resultado = _repository.CambiarEstado(IdFactura, nuevoEstadoImpresion);
                if (resultado)
                    return Ok(new { message = "Estado actualizado correctamente." });
                else
                    return NotFound(new { message = "No se encontró el IdFactura o no se pudo actualizar." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor.", error = ex.Message });
            }
        } 
    }
}
