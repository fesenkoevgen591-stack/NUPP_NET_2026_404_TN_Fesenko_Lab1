using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using SmartHome.Infrastructure.Models;

namespace SmartHome.Identity.REST.Security;

public sealed class CurrentUserClaimsTransformation(
    UserManager<ApplicationUser> users,
    IUserClaimsPrincipalFactory<ApplicationUser> claimsFactory,
    IOptions<IdentityOptions> options) : IClaimsTransformation
{
    public async Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        var user = await users.GetUserAsync(principal);
        var tokenStamp = principal.FindFirstValue(options.Value.ClaimsIdentity.SecurityStampClaimType);
        if (user is null || tokenStamp is null ||
            !string.Equals(tokenStamp, await users.GetSecurityStampAsync(user), StringComparison.Ordinal))
        {
            return new ClaimsPrincipal(new ClaimsIdentity());
        }

        return await claimsFactory.CreateAsync(user);
    }
}
