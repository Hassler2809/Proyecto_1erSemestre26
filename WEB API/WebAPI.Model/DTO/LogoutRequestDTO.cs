using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.Model.DTO
{
    public class LogoutRequestDTO
    {
        public string? NombreUsuario { get; set; }
        public string? SessionId { get; set; }
    }
}