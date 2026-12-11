using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using SmartHome.Infrastructure.Models;

namespace SmartHome.Identity.REST.Security;

public sealed class Lab5ClaimsPrincipalFactory(
    UserManager<ApplicationUser> users,
    RoleManager<IdentityRole> roles,
    IOptions<IdentityOptions> options) : UserClaimsPrincipalFactory<ApplicationUser, IdentityRole>(users, roles, options)
{
    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
    {
        var identity = await base.GenerateClaimsAsync(user);
        if (!identity.HasClaim(claim => claim.Type == identity.RoleClaimType))
        {
            identity.AddClaim(new Claim(identity.RoleClaimType, Lab5Roles.Viewer));
        }

        return identity;
    }
}
