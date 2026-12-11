using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Identity;
using SmartHome.Infrastructure.Models;

namespace SmartHome.Identity.REST.Security;

public static class BearerSecurityStampValidation
{
    public static async Task ValidateAsync(MessageReceivedContext context)
    {
        if (!AuthenticationHeaderValue.TryParse(context.Request.Headers.Authorization, out var header)
            || !string.Equals(header.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase)
            || string.IsNullOrEmpty(header.Parameter))
        {
            return;
        }

        context.Token = header.Parameter;
        var ticket = context.Options.BearerTokenProtector.Unprotect(context.Token);
        if (ticket is null)
        {
            return;
        }

        var signIn = context.HttpContext.RequestServices.GetRequiredService<SignInManager<ApplicationUser>>();
        if (await signIn.ValidateSecurityStampAsync(ticket.Principal) is null)
        {
            context.Fail("The token is no longer valid.");
        }
    }
}
