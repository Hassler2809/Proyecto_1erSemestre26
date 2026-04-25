using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.Model.DTO
{
    public class CreateVentaDTO
    {
        public int IdCliente { get; set; }
        public DateTime FechaVenta { get; set; }
        public int IdUsuario { get; set; } 
        public List<CreateDetalleVentaDto> DetallesVenta { get; set; }
    }
}
