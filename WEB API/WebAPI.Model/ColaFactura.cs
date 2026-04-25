using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.Model
{
    public class NodoFactura
    {
        public ColaFactura Factura { get; set; }
        public NodoFactura Sig { get; set; }

        public NodoFactura(ColaFactura factura)
        {
            Factura = factura;
            Sig = null;
        }
    }



    public class ColaFactura    
    {

        public int IdFactura { get; set; }
        public DateTime FechaCreacion { get; set; }
        public bool EstadoImpresion { get; set; }
        public DateTime? FechaImpresion { get; set; }    
        public string NombreUsuario { get; set; }
        // Cliente
        public string NombreCliente { get; set; }
        public string Domicilio { get; set; }
        public string Telefono { get; set; }

    // Producto (plano)
        public string NombreProducto { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal TotalLinea { get; set; }
        public decimal IVA { get; set; }     
        public decimal Total { get; set; }
    
        // Detalle de productos
        public List<DetalleProductoFactura> Productos { get; set; }

    }


  


}
