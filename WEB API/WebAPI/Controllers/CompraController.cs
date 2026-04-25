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
    public class CompraController : ControllerBase
    {
        private readonly CompraRepository _repository;

        public CompraController(CompraRepository repository)
        {
            _repository = repository;
        }

        // [Authorize(Policy = "Admin")]
        // [HttpGet("Get")]
        // public IEnumerable<Compra> Get()
        // {
        //     var registers = _repository.GetCompras();

        //     return registers;
        // }


[Authorize(Policy = "Admin")]
[HttpPost("Create")]
public CompraResponseDto Create([FromBody] CompraDto purchaseDto)
{
    // Obtener el IdUsuario desde el token
    var idUsuarioClaim = User.Claims.FirstOrDefault(c => c.Type == "IdUsuario");
    if (idUsuarioClaim == null)
        throw new Exception("No se encontró el IdUsuario en el token.");

    int idUsuario = int.Parse(idUsuarioClaim.Value);

    var purchase = new CompraDto
    {
        IdProveedor = purchaseDto.IdProveedor,
        FechaCompra = purchaseDto.FechaCompra,
    };

    var purchaseDetails = purchaseDto.PurchaseDetails.Select(d => new DetalleCompraDto
    {
        IdProducto = d.IdProducto,
        Cantidad = d.Cantidad,
        PrecioUnitario = d.PrecioUnitario
    }).ToList();

    // Pasar idUsuario al repositorio
    var result = _repository.InsertCompra(purchase, purchaseDetails, idUsuario);

    return result;
}


        [Authorize(Policy = "Admin")]
        [HttpDelete("DeleteById")]
        public bool DeleteCompraById(int id)
        {
            var result = _repository.DeleteCompraById(id);
            return result;
        }

    }
}
