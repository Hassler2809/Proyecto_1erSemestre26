using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using WebAPI.Data.Repository;
using WebAPI.Model.Security;

namespace WebAPI.Data.Security
{
    public class CustomClaimsPrincipalFactory: UserClaimsPrincipalFactory<ApplicationUser, IdentityRole>
    {
        private readonly RolRepository _rolesRepository;

        public CustomClaimsPrincipalFactory(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            RolRepository rolesRepository,
            IOptions<IdentityOptions> optionsAccessor)
            : base(userManager, roleManager, optionsAccessor)
        {
            _rolesRepository = rolesRepository;
        }

        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
        {
            // Genera la identidad base con los claims predeterminados
            var identity = await base.GenerateClaimsAsync(user);

            // Obtiene los roles del usuario desde el repositorio
            var roles = _rolesRepository.GetUserRoles(user.Id);

            // Añade cada rol como un claim
            foreach (var role in roles)
            {
                identity.AddClaim(new Claim(ClaimTypes.Role, role));
            }

            return identity;
        }

    }
}
