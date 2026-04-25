using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.Model.DTO
{
    public class UsuarioReponseDTO
    {
        public bool Result { get; set; }    
        public string? Token { get; set; }
        public string NombreUsuario { get; set; }
        public string Rol { get; set; }
        public List<string> Errors { get; set; }

        public string? SessionId { get; set; }

    }
}
