namespace Todos.Extensions;

using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Authentication;
using Todos.Features.Auth.Data;

public static partial class ServiceCollectionExtensions
{
  public static IServiceCollection AddAuthenticationServices(
    this IServiceCollection services)
  {
    services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
      .AddCookie(options =>
      {
        // Your cookie options here
        options.LoginPath = "/sign-in";
        options.ExpireTimeSpan = TimeSpan.FromDays(30);
        // The cookie is only valid while its session row still exists.
        options.Events.OnValidatePrincipal = async context =>
        {
          var deviceToken = context.Principal?.FindFirstValue("DeviceToken");
          var work = context.HttpContext.RequestServices.GetRequiredService<IUnitOfWork>();
          var sessions = work.SessionRepository.FindByToken(deviceToken ?? string.Empty);
          var sessionExists = sessions.Any();

          if (!sessionExists)
          {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync();
          }
        };
      });
    return services;
  }
}
