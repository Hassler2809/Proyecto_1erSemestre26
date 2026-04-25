using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.Model
{
    public class Compra
    {
        public int IdCompra { get; set; }
        public int IdProveedor { get; set; }
        public DateTime FechaCompra { get; set; }
        public decimal MontoTotal { get; set; }
        public string RazonSocial { get; set; }
        public int IdUsuario { get; set; } 
        public List<DetalleCompra> DetalleCompra { get; set; }    

    }
}