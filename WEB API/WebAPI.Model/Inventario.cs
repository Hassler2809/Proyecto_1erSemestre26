using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.Model
{
    public class Inventario
    {
        public int IdInventario { get; set; }
        public int IdProducto { get; set; }
        public string NombreProducto { get; set; }
        public string CodigoLote { get; set; }
        public DateTime FechaIngreso { get; set; }
        public int Stock { get; set; }
        public decimal PrecioUnitario { get; set; } 
        public bool Estado { get; set; }
    }
}
