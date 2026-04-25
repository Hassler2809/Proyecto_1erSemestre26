using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Data.Repository;
using WebAPI.Model;
using WebAPI.Model.DTO;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VentaController : ControllerBase
    {
        private readonly VentaRepository _repository;

        public VentaController(VentaRepository repository)
        {
            _repository = repository;
        }

        [Authorize(Roles = "Admin,Vendedor")]
        [HttpGet("get")]
        public IEnumerable<Venta> GetVenta()
        {
            var sales = _repository.GetVenta();
            return sales;
        }

        [Authorize(Roles = "Admin,Vendedor")]
        [HttpPost("create")]
        public VentaResponseDto Create([FromBody] CreateVentaDTO saleDto)
        {
            // Crear el objeto de venta
            var sale = new CreateVentaDTO
            {
                IdCliente = saleDto.IdCliente,
                FechaVenta = saleDto.FechaVenta
            };

            // Obtener IdUsuario desde el token
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "IdUsuario")?.Value;
            if (userIdClaim == null)
                throw new Exception("Usuario no identificado.");
            sale.IdUsuario = Convert.ToInt32(userIdClaim);

            // Mapear detalles
            var saleDetails = saleDto.DetallesVenta.Select(s => new CreateDetalleVentaDto
            {
                IdProducto = s.IdProducto,
                Cantidad = s.Cantidad,
                PrecioUnitario = s.PrecioUnitario
            }).ToList();

            // Llamar al repositorio
            var result = _repository.InsertVenta(sale, saleDetails);

            return result;
        }


        [Authorize(Policy = "Admin")]
        [HttpDelete("DeleteById")]
        public bool DeleteVentaById(int id)
        {
            var result = _repository.DeleteVentaById(id);
            return result;
        }


    }
}
