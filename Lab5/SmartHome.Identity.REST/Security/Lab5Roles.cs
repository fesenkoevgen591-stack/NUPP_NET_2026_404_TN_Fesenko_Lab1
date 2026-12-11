namespace SmartHome.Identity.REST.Security;

public static class Lab5Roles
{
    public const string Viewer = "Viewer";
    public const string Operator = "Operator";
    public const string Administrator = "Administrator";

    public static readonly string[] All = [Viewer, Operator, Administrator];
}
