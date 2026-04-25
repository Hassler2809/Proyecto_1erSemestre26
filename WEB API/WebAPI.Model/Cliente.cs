using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.Model
{
    public class Cliente
    {
        public int IdCliente { get; set; }
        public string? NombreCompleto { get; set; }
        public string? Telefono { get; set; }
        public string? Domicilio { get; set; }
        public bool Estado { get; set; }  
        public DateTime FechaRegistro { get; set; } 
    }
}
