using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.Model
{
    public class Producto
    {
        public int IdProducto { get; set; }
        public string? NombreProducto { get; set; } 
        public int IdCategoria { get; set; } 
        public string? NombreCategoria { get; set; } 
        public bool Estado { get; set; }
    }
}
