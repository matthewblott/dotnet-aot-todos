namespace Todos.Extensions;

using System.Security.Claims;

public interface ICurrentUser
{
  bool IsSignedIn { get; }
  int? UserId { get; }
  string? Email { get; }
}

public sealed class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
  private ClaimsPrincipal? Principal => accessor.HttpContext?.User;

  public bool IsSignedIn => Principal?.Identity?.IsAuthenticated ?? false;
  public int? UserId => int.TryParse(Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;
  public string? Email => Principal?.FindFirstValue(ClaimTypes.Email);
}
