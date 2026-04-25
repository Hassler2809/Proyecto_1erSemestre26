using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using WebAPI.Model;
using WebAPI.Data.Repository;
using Microsoft.AspNetCore.Authorization;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteController : ControllerBase
    {

        ClienteRepository Repository = new ClienteRepository();

        [Authorize(Roles = "Admin,Vendedor")]
        [HttpGet("Lista")]
        public List<Cliente> GetAllClientes() 
        {
            var ListaCliente = Repository.GetAllClientes();
            return ListaCliente;        
        }

        [Authorize(Roles = "Admin,Vendedor")]
        [HttpGet("ClientesInactivo")]
        public List<Cliente> GetAllClientesInactivo() 
        {
            var ListaCliente = Repository.GetAllClientesInactivo();
            return ListaCliente;        
        }


        [Authorize(Roles = "Admin,Vendedor")]
        [HttpGet("GetById")]
        public Cliente GetClienteById(int id)
        {
            var cliente = Repository.GetClienteById(id);
            return cliente;
        }

        [Authorize(Roles = "Admin,Vendedor")]
        [HttpPost("Insert")]
        public bool InsertNewCliente(Cliente cliente) 
        {
            var result = Repository.InsertNewCliente(cliente);
            return result;

        }

        [Authorize(Roles = "Admin,Vendedor")]
        [HttpPut("Update")]
        public bool UpdateCliente(Cliente cliente)
        {
            var result = Repository.UpdateCliente(cliente);
            return result;

        }


        /// <summary>
        /// Cambiar estado del producto (activar o desactivar)
        /// </summary>
        /// <param name="IdCliente">ID del Cliente</param>
        /// <param name="nuevoEstado">true para activar, false para inactivar</param>
        [HttpPut("CambiarEstado")]
        public IActionResult CambiarEstado(int IdCliente, bool nuevoEstado)
        {
            try
            {
                bool resultado = Repository.CambiarEstado(IdCliente, nuevoEstado);
                if (resultado)
                    return Ok(new { message = "Estado actualizado correctamente." });
                else
                    return NotFound(new { message = "No se encontró el IdCliente o no se pudo actualizar." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor.", error = ex.Message });
            }
        }  

        [Authorize(Policy = "Admin")]
        [HttpDelete("DeleteById")]
        public bool DeleteClienteById(int id)
        {
            var result = Repository.DeleteClienteById(id);
            return result;
        }

    }
}
