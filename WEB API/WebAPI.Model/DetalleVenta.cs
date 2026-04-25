using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.Model
{
    public class DetalleVenta
    {
        public int IdDetalleVenta { get; set; } 
        public int IdVenta { get; set; }
        public int IdInventario { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; } 
        public decimal TotalLinea { get; set; }
        public decimal IVA { get; set; }     
        public decimal Total { get; set; }
        public string NombreProducto { get; set; }
        public string NombreUsuario { get; set; }
        public DateTime FechaVenta { get; set; }
        public bool Estado { get; set; }
    }
}
