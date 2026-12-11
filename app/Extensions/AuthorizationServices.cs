namespace Todos.Extensions;

using System.Security.Claims;
using Microsoft.Extensions.DependencyInjection;

// Then apply it to a group that holds the {userId} prefix:
// // Routes.cs
// var tenant = app.MapGroup("/{userId}").RequireAuthorization("OwnTenant");
//
// tenant.MapGet("/todos", Todos);
// tenant.MapGet("/todos/{id:int}", Todo);

public static partial class ServiceCollectionExtensions
{
  public static IServiceCollection AddAuthorizationServices(
    this IServiceCollection services)
  {
    services.AddAuthorization(options =>
    {
      options.AddPolicy("OwnTenant", policy => policy
        .RequireAuthenticatedUser()
        .RequireAssertion(context =>
          context.Resource is HttpContext http
          && http.Request.RouteValues["userId"] is string userId
          && string.Equals(
               userId,
               context.User.FindFirstValue(ClaimTypes.NameIdentifier),
               StringComparison.OrdinalIgnoreCase)));
    });

    return services;
  }
}

