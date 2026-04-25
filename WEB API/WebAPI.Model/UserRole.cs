using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.Model
{
    public class UserRole
    {
        public int UserId { get; set; }
        public Usuario User { get; set; }
        public int RoleId { get; set; }
        public Rol Role { get; set; } 

    }
}
