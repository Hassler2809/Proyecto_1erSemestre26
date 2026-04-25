using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.Model.Security
{
    public class ApplicationUser : IdentityUser
    {
        public ICollection<UserRole> UserRoles { get; set; }
    }

}
