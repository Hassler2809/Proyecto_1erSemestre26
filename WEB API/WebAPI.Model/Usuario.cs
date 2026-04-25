using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;


namespace WebAPI.Model
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string? NombreUsuario { get; set; }
        public string? Clave { get; set; }
        public bool Estado { get; set; }
        [NotMapped]
        public string? NombreRol { get; set; }
        [NotMapped]
        public string? Rol { get; set; }

        public ICollection<UserRole> UserRoles { get; set; }




    }
}
