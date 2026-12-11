using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SmartHome.Identity.REST.Models;
using SmartHome.Identity.REST.Security;
using SmartHome.Infrastructure.Models;

namespace SmartHome.Identity.REST.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public sealed class UsersController(UserManager<ApplicationUser> users) : ControllerBase
{
    [HttpGet("me")]
    public async Task<ActionResult<UserResponse>> GetMe()
    {
        var user = await users.GetUserAsync(User);
        if (user is null)
        {
            return Unauthorized();
        }

        return Ok(new UserResponse(user.Id, user.Email, user.DisplayName,
            User.FindAll(ClaimTypes.Role).Select(claim => claim.Value).ToArray()));
    }

    [HttpGet]
    [Authorize(Roles = Lab5Roles.Administrator)]
    public async Task<ActionResult<IEnumerable<UserResponse>>> GetUsers()
    {
        var result = new List<UserResponse>();
        foreach (var user in await users.Users.OrderBy(user => user.Email).ToListAsync())
        {
            var roles = await users.GetRolesAsync(user);
            result.Add(new UserResponse(user.Id, user.Email, user.DisplayName,
                roles.Count > 0 ? roles : [Lab5Roles.Viewer]));
        }
        return Ok(result);
    }

    [HttpPost("{id}/roles")]
    [Authorize(Roles = Lab5Roles.Administrator)]
    public async Task<IActionResult> GrantRole(string id, GrantRoleRequest request)
    {
        if (!Lab5Roles.All.Contains(request.Role, StringComparer.Ordinal))
        {
            ModelState.AddModelError(nameof(request.Role), "Choose Viewer, Operator or Administrator.");
            return ValidationProblem(ModelState);
        }

        var user = await users.FindByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }
        if (await users.IsInRoleAsync(user, request.Role))
        {
            return NoContent();
        }

        IdentityResult result;
        try
        {
            result = await users.AddToRoleAsync(user, request.Role);
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqliteException { SqliteErrorCode: 19 })
        {
            return Conflict(new ProblemDetails { Title = "Role assignment conflicts with another request." });
        }
        if (!result.Succeeded)
        {
            return Conflict(new ProblemDetails { Title = "Role assignment could not be saved." });
        }
        return NoContent();
    }
}
