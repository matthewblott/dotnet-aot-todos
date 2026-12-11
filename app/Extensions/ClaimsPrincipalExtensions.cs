namespace Todos.Extensions;

using System.Security.Claims;

public static class ClaimsPrincipalExtensions
{
  public static bool IsSignedIn(this ClaimsPrincipal user) =>
    user.Identity?.IsAuthenticated ?? false;

  public static int? GetUserId(this ClaimsPrincipal user) =>
    int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

  public static string? GetEmail(this ClaimsPrincipal user) =>
    user.FindFirstValue(ClaimTypes.Email);
}
