using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using WebAPI.Data;
using WebAPI.Data.Repository;
using WebAPI.Model;

namespace WebAPI.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class CategoriaController : ControllerBase
    {
        CategoriaRepository _repository = new CategoriaRepository();

        [Authorize(Roles = "Admin,Vendedor")]
        [HttpGet("Lista")]
        public List<Categoria> GetAllCategoria()
        {
            var ListaCategoria = _repository.GetAllCategoria();
            return ListaCategoria;
        }
        [Authorize(Roles = "Admin,Vendedor")]
        [HttpGet("CategoriaInactivo")]
        public List<Categoria> GetAllCategoriaInactivo()
        {
            var ListaCategoria = _repository.GetAllCategoriaInactivo();
            return ListaCategoria;
        }

        [Authorize(Roles = "Admin,Vendedor")]

        [HttpGet("GetById")]
        public Categoria GetCategoriaById(int id)
        {
            var categoria = _repository.GetCategoriaById(id);
            return categoria;
        }

        [Authorize(Policy = "Admin")]
        [HttpPost("Insert")]
        public bool InsertNewCategoria(Categoria categoria)
        {
            var result = _repository.InsertNewCategoria(categoria);
            return result;

        }


        [Authorize(Policy = "Admin")]
        [HttpPut("Update")]
        public bool UpdateCategoria(Categoria categoria)
        {
            var result = _repository.UpdateCategoria(categoria);
            return result;

        }

        /// <summary>
        /// Cambiar estado del producto (activar o desactivar)
        /// </summary>
        /// <param name="IdCategoria">ID de la Categoria</param>
        /// <param name="nuevoEstado">true para activar, false para inactivar</param>
        [HttpPut("CambiarEstado")]
        public IActionResult CambiarEstado(int IdCategoria, bool nuevoEstado)
        {
            try
            {
                bool resultado = _repository.CambiarEstado(IdCategoria, nuevoEstado);
                if (resultado)
                    return Ok(new { message = "Estado actualizado correctamente." });
                else
                    return NotFound(new { message = "No se encontró el IdCategoria o no se pudo actualizar." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor.", error = ex.Message });
            }
        }  


        [Authorize(Policy = "Admin")]
        [HttpDelete("DeleteById")]
        public bool DeleteCategoriaById(int id)
        {
            var result = _repository.DeleteCategoriaById(id);
            return result;
        }


    }
}
