namespace Todos.Features.Account;

using System.Security.Claims;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using OtpNet;
using RazorSlices;
using Features.Auth.Data;
using Services;

public static partial class Routes
{
  static Totp NewTotp(string secret) => new(Base32Encoding.ToBytes(secret), step: 300);

  public static void MapRoutes(IEndpointRouteBuilder app)
  {
    var routes = app.MapGroup("account");

    routes.MapGet(string.Empty, Index);
    routes.MapGet("/new", New);
    routes.MapPost("/send", Send);
    routes.MapGet("/verify", Verify);
    routes.MapPost("/verify", Create);
    routes.MapGet("/sign-out", SignOut);
    routes.MapPost("/sign-out", DeleteSession);
    routes.MapGet("/delete", Delete);
    routes.MapPost("/delete", DeleteAccount);
  }

  private static RazorSlice Index(HttpContext context)
  {
    return Views.Index.Create();
  }

  private static RazorSlice<AntiforgeryTokenSet> New(HttpContext context, IAntiforgery antiforgery)
  {
    var tokens = antiforgery.GetAndStoreTokens(context);
    return Views.New.Create(tokens);
  }

  private static IResult Send(
    HttpContext context,
    IAntiforgery antiforgery,
    [FromServices] IUnitOfWork work,
    [FromServices] IEmailService emailService)
  {
    if (!antiforgery.IsRequestValidAsync(context).GetAwaiter().GetResult())
    {
      return Results.BadRequest();
    }

    var task = context.Request.ReadFormAsync();
    var form = task.Result;
    var email = form["email"].ToString().Trim().ToLowerInvariant();

    var users = work.UserRepository.FindByEmail(email);

    if (users.Any())
    {
      // Email already in use
      return Results.BadRequest();
    }

    var userId = long.Parse(context.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    var secret = Base32Encoding.ToString(KeyGeneration.GenerateRandomKey(20));
    var user = work.UserRepository.Find(userId)!;

    user.OtpSecret = secret;
    user.UpdatedAt = DateTime.Now;

    work.UserRepository.Update(user);
    work.Commit();

    var code = NewTotp(user.OtpSecret).ComputeTotp();

    emailService.SendSignInCodeAsync(email.Trim(), code);

    var url = QueryHelpers.AddQueryString($"/{userId}/account/verify", "email", email);

    return Results.Redirect(url);

  }

  private static RazorSlice<AntiforgeryTokenSet> Verify(string email, HttpContext context, IAntiforgery antiforgery)
  {
    var tokens = antiforgery.GetAndStoreTokens(context);
    return Views.Verify.Create(tokens);
  }

  private static IResult Create(HttpContext context, IAntiforgery antiforgery, [FromServices] IUnitOfWork work)
  {
    if (!antiforgery.IsRequestValidAsync(context).GetAwaiter().GetResult())
    {
      return Results.BadRequest();
    }

    var userId = long.Parse(context.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    var user = work.UserRepository.Find(userId)!;

    if (!string.IsNullOrEmpty(user.Email))
    {
      // Email exists for the currently signed in user
      return Results.BadRequest();
    }

    var task = context.Request.ReadFormAsync();
    var form = task.Result;
    var code = form["code"].ToString().Trim();
    var secret = user.OtpSecret;

    if (string.IsNullOrEmpty(secret))
    {
      return Results.BadRequest();
    }

    var isValid = NewTotp(secret).VerifyTotp(code, out _, new VerificationWindow(previous: 1));

    if (!isValid)
    {
      // Invalid code
      return Results.BadRequest();
    }

    var email = form["email"].ToString().Trim().ToLowerInvariant();
    var users = work.UserRepository.FindByEmail(email);

    if (users.Any())
    {
      // Email already in use
      return Results.BadRequest();
    }

    user.Email = email;
    user.OtpEnabled = true;
    user.UpdatedAt = DateTime.Now;

    work.UserRepository.Update(user);
    work.Commit();

    var deviceToken = context.User.FindFirstValue("DeviceToken")!;

    // Same device token and session; only the cookie's claims change.
    var claims = new List<Claim>
    {
      new(ClaimTypes.NameIdentifier, userId.ToString()),
      new("DeviceToken", deviceToken),
      new(ClaimTypes.Email, email),
    };

    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

    context.SignInAsync(new ClaimsPrincipal(identity), new AuthenticationProperties { IsPersistent = true });
    return Results.Redirect($"/{userId}/todos");
  }

  private static RazorSlice<AntiforgeryTokenSet> SignOut(HttpContext context, IAntiforgery antiforgery)
  {
    var tokens = antiforgery.GetAndStoreTokens(context);
    return Views.SignOut.Create(tokens);
  }

  private static IResult DeleteSession(HttpContext context, IAntiforgery antiforgery, [FromServices] IUnitOfWork work)
  {
    if (!antiforgery.IsRequestValidAsync(context).GetAwaiter().GetResult())
    {
      return Results.BadRequest();
    }

    var deviceToken = context.User.FindFirstValue("DeviceToken") ?? string.Empty;

    work.SessionRepository.DeleteByToken(deviceToken);

    var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    var user = work.UserRepository.Find(userId)!;

    if (string.IsNullOrEmpty(user.Email))
    {
      work.UserRepository.Remove(userId);
    }

    work.Commit();
    context.SignOutAsync();

    foreach (var cookie in context.Request.Cookies.Keys)
    {
      context.Response.Cookies.Delete(cookie);
    }

    return Results.Redirect($"/auth");
  }

  private static RazorSlice<AntiforgeryTokenSet> Delete(HttpContext context, IAntiforgery antiforgery)
  {
    var tokens = antiforgery.GetAndStoreTokens(context);
    return Views.Delete.Create(tokens);
  }

  private static IResult DeleteAccount(HttpContext context, IAntiforgery antiforgery, [FromServices] IUnitOfWork work)
  {
    if (!antiforgery.IsRequestValidAsync(context).GetAwaiter().GetResult())
    {
      return Results.BadRequest();
    }

    var deviceToken = context.User.FindFirstValue("DeviceToken") ?? string.Empty;

    work.SessionRepository.DeleteByToken(deviceToken);

    var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    work.UserRepository.Remove(userId);

    work.Commit();
    context.SignOutAsync();

    foreach (var cookie in context.Request.Cookies.Keys)
    {
      context.Response.Cookies.Delete(cookie);
    }

    var solutionFolder = Directory.GetParent(Directory.GetCurrentDirectory())!.FullName;
    var storageFolder = Path.Combine(solutionFolder, "storage");
    var targetFile = Path.Combine(storageFolder, "tenants", $"{userId}.sqlite3");
    
    if(File.Exists(targetFile))
    {
      File.Delete(targetFile);
    }

    return Results.Redirect($"/auth");
  }

}
