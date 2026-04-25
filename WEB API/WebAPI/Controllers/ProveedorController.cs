using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using WebAPI.Data;
using WebAPI.Data.Repository;
using WebAPI.Model;
using WebAPI.Model.DTO;
namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProveedorController : ControllerBase
    {
        ProveedorRepository Repository = new ProveedorRepository();


        [Authorize(Roles = "Admin,Vendedor")]
        [Authorize(Roles = "Admin,Vendedor")]
        [HttpGet("Proveedor")]
        public List<Proveedor> GetAllProveedor()
        {
            var ListaProveedor = Repository.GetAllProveedor();
            return ListaProveedor;
        }

        [Authorize(Roles = "Admin,Vendedor")]
        [HttpGet("ProveedorInactivo")]
        public List<Proveedor> GetAllProveedorsInactivo()
        {
            var ListaProveedor = Repository.GetAllProveedorsInactivo();
            return ListaProveedor;
        }



        [Authorize(Roles = "Admin,Vendedor")]
        [HttpGet("ProveedorById")]
        public Proveedor GetProveedorById(int id)
        {
            var proveedor = Repository.ProveedorById(id);
            return proveedor;
        }


        [Authorize(Policy = "Admin")]
        [HttpPost("Insert")]
        public bool Insert(Proveedor proveedor)
        {
            var result = Repository.Insert(proveedor);
            return result;

        }

        [Authorize(Policy = "Admin")]
        [HttpPut("UpdateProveedor")]
        public bool UpdateProveedor(Proveedor proveedor)
        {
            var result = Repository.UpdateProveedor(proveedor);
            return result;

        }

        /// <summary>
        /// Cambiar estado del producto (activar o desactivar)
        /// </summary>
        /// <param name="IdProveedor">ID de la Proveedor</param>
        /// <param name="nuevoEstado">true para activar, false para inactivar</param>
        [HttpPut("CambiarEstado")]
        public IActionResult CambiarEstado(int IdProveedor, bool nuevoEstado)
        {
            try
            {
                bool resultado = Repository.CambiarEstado(IdProveedor, nuevoEstado);
                if (resultado)
                    return Ok(new { message = "Estado actualizado correctamente." });
                else
                    return NotFound(new { message = "No se encontró el IdProveedor o no se pudo actualizar." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor.", error = ex.Message });
            }
        }  

        [Authorize(Policy = "Admin")]
        [HttpDelete("DeleteById")]
        public bool DeleteProveedorById(int id)
        {
            var result = Repository.DeleteById(id);
            return result;
        }

    }
}
