using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.Model.DTO
{
    public class CompraDto
    {
        public int IdProveedor { get; set; }
        public DateTime FechaCompra { get; set; }
        public int IdUsuario { get; set; } 
        public List<DetalleCompraDto> PurchaseDetails { get; set; }

    }

}