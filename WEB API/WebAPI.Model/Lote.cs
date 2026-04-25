using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.Model
{
    public class Lote
    {
        public int IdLote { get; set; }
        public string? DescripcionLote { get; set; }
        public DateTime FechaRegistro { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; } 
        public decimal PrecioTotal { get; set; }    

    }
}
