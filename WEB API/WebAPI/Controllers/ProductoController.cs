using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using WebAPI.Data;
using WebAPI.Data.Repository;
using WebAPI.Model;
using WebAPI.Model.DTO;

namespace WebAPI.Controllers
{
   // [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        ProductoRepository repository = new ProductoRepository();

         
        [HttpGet("GetProducto")]
        public List<Producto> GetAllProducto()
        {    
            var ListaProducto = repository.GetAllProducto();
            return ListaProducto;
        }

        [HttpGet("GetAllProductoCompra")]
        public List<Producto> GetAllProductoCompra()
        {
            var ListaProducto = repository.GetAllProductoCompra();
            return ListaProducto;
        }

        [HttpGet("ProductosInactivo")]
        public List<Producto> GetAllProductoInactivo()
        { 
            var ListaProducto = repository.GetAllProductoInactivo();
            return ListaProducto;
        }

        [Authorize(Roles = "Admin,Vendedor")]
        [HttpGet("ProductoById")]
        public Producto ProductoById(int id)
        {
            var producto = repository.ProductoById(id);
            return producto;
        }


        [Authorize(Policy = "Admin")]
        [HttpPost("InsertProducto")]
        public ProductoResponseDTO RegisterNewProducto(ProductoRegister producto)   
        {
            var result = repository.Insert(producto);
            return result;
        }


        [Authorize(Policy = "Admin")]
        [HttpPut("UpdateProducto")]
        public bool UpdateProducto(Producto producto)
        {
            var result = repository.UpdateProducto(producto);
            return result;
        }


        [Authorize(Policy = "Admin")]
        [HttpDelete("DeleteById")]
        public bool DeleteProductoById(int id)
        {
            var result = repository.DeleteById(id);
            return result;
        }

        [HttpGet("ProductoConStock")]
        public IActionResult GetProductosConStock()
        {
            var productos = repository.ObtenerProductosConStock();
            return Ok(productos);
        }


        /// <summary>
        /// Cambiar estado del producto (activar o desactivar)
        /// </summary>
        /// <param name="idProducto">ID del producto</param>
        /// <param name="nuevoEstado">true para activar, false para inactivar</param>
        [HttpPut("CambiarEstado")]
        public IActionResult CambiarEstadoProducto(int idProducto, bool nuevoEstado)
        {
            try
            {
                bool resultado = repository.CambiarEstadoProducto(idProducto, nuevoEstado);
                if (resultado)
                    return Ok(new { message = "Estado actualizado correctamente." });
                else
                    return NotFound(new { message = "No se encontró el producto o no se pudo actualizar." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor.", error = ex.Message });
            }
        }  
    }
}
