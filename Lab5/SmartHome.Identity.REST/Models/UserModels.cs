using System.ComponentModel.DataAnnotations;

namespace SmartHome.Identity.REST.Models;

public sealed class GrantRoleRequest
{
    [Required]
    public required string Role { get; init; }
}

public sealed record UserResponse(string Id, string? Email, string DisplayName, IEnumerable<string> Roles);
