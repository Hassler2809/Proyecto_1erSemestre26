using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.Model.DTO
{
    public class UsuarioLoginDTO
    {
        public string? NombreUsuario { get; set; }
        public string? Clave { get; set; }
    }
}
