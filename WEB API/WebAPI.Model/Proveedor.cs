using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.Model
{
    public class Proveedor
    {
        public int IdProveedor { get; set; }
        public string? RazonSocial { get; set; }
        public string? NombreContacto { get; set; }
        public string? CorreoContacto { get; set; } 
        public string? TelefonoContacto { get; set; }
        public bool Estado { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}
