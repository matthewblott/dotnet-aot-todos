namespace Todos.Features.Auth;

using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using OtpNet;
using RazorSlices;
using Microsoft.AspNetCore.Http;
using Features.Auth.Data;
using Features.Auth.Data.Entities;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;

public static partial class Routes
{
  static Totp NewTotp(string secret) => new(Base32Encoding.ToBytes(secret), step: 300);

  // var email = WebUtility.HtmlEncode(http.User.FindFirstValue(ClaimTypes.Email) ?? "guest");

  public static void MapRoutes(IEndpointRouteBuilder app)
  {
    app.MapGet("/sign-in", ShowSignIn);
    app.MapPost("/sign-in", SignIn);
    app.MapGet("/verify", ShowVerify);
    app.MapPost("/verify", Verify);
    app.MapPost("/sign-in/guest", GuestSignIn);
    app.MapGet("/add-email", ShowAddEmail);
    app.MapPost("/add-email", AddEmail);
    app.MapGet("/add-email/verify", ShowEmailVerify);
    app.MapPost("/add-email/verify", EmailVerify);
    app.MapGet("/sign-out", ShowSignOut);
    app.MapPost("/sign-out", SignOut);
  }

  private static RazorSlice<AntiforgeryTokenSet> ShowSignIn(HttpContext context, IAntiforgery antiforgery)
  {
    var tokens = antiforgery.GetAndStoreTokens(context);
    return Slices.Auth.SignIn.Create(tokens);
  }

  private static IResult SignIn(HttpContext context, IFormCollection form, IAntiforgery antiforgery, [FromServices] IUnitOfWork work)
  {
    if (!antiforgery.IsRequestValidAsync(context).GetAwaiter().GetResult())
    {
      return Results.BadRequest();
    }

    var email = form["email"].ToString().Trim().ToLowerInvariant();
    var users = work.UserRepository.FindByEmail(email);
    var isNew = !users.Any();
    var user = isNew ? new User { Email = email } : users.First();

    if (isNew)
    {
      user.UserId = Convert.ToInt32(work.UserRepository.Add(user));
    }

    if (string.IsNullOrEmpty(user.OtpSecret))
    {
      user.OtpSecret = Base32Encoding.ToString(KeyGeneration.GenerateRandomKey(20));
      work.UserRepository.Update(user);
    }

    work.Commit();

    var code = NewTotp(user.OtpSecret).ComputeTotp();

    Console.WriteLine($"OTP for {email}: {code}");

    return Results.Redirect("/verify");
  }

  private static RazorSlice ShowVerify()
  {
    return Slices.Auth.Verify.Create();
  }

  private static void Verify(HttpContext context, IUnitOfWork work)
  {
    var task = context.Request.ReadFormAsync();
    var form = task.Result;
    var email = form["email"].ToString();
    var users = work.UserRepository.FindByEmail(email);
    var isNew = !users.Any();

    if (isNew)
    {
      // User doesn't exist for the supplied email
      return;
    }

    var user = users.First();
    var code = form["code"].ToString().Trim();

    var isValid = NewTotp(user.OtpSecret).VerifyTotp(code, out _, new VerificationWindow(previous: 1));

    if (!isValid)
    {
      // The supplied code isn't valid
      return;
    }

    user.OtpEnabled = true;
    user.UpdatedAt = DateTime.Now;

    work.UserRepository.Update(user);

    var deviceToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

    var session = new Session
    {
      Devicetoken = deviceToken,
      UserId = user.UserId,
    };

    work.SessionRepository.Add(session);
    work.Commit();

    var identity = new ClaimsIdentity(
      [
        new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
        new Claim("DeviceToken", deviceToken),
        new Claim(ClaimTypes.Email, email),
      ],
      CookieAuthenticationDefaults.AuthenticationScheme
    );

    context.SignInAsync(new ClaimsPrincipal(identity), new AuthenticationProperties { IsPersistent = true });
    context.Response.Redirect("/");
  }

  private static void GuestSignIn(HttpContext context, IUnitOfWork work)
  {
    var userId = Convert.ToInt32(work.UserRepository.Add(new User()));
    var deviceToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

    var session = new Session
    {
      Devicetoken = deviceToken,
      UserId = userId,
    };

    work.SessionRepository.Add(session);
    work.Commit();

    var identity = new ClaimsIdentity(
      [
        new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
        new Claim("DeviceToken", deviceToken),
      ],
      CookieAuthenticationDefaults.AuthenticationScheme
    );

    context.SignInAsync(new ClaimsPrincipal(identity), new AuthenticationProperties { IsPersistent = true });
    context.Response.Redirect("/");
  }

  private static RazorSlice ShowAddEmail()
  {
    return Slices.Auth.AddEmail.Create();
  }

  private static void AddEmail(HttpContext context, IUnitOfWork work)
  {
    var task = context.Request.ReadFormAsync();
    var form = task.Result;
    var email = form["email"].ToString().Trim().ToLowerInvariant();

    var users = work.UserRepository.FindByEmail(email);

    if (users.Any())
    {
      // Email already in use
      return;
    }

    var userId = long.Parse(context.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    var secret = Base32Encoding.ToString(KeyGeneration.GenerateRandomKey(20));
    var user = work.UserRepository.Find(userId);

    user.OtpSecret = secret;
    user.UpdatedAt = DateTime.Now;

    work.UserRepository.Update(user);
    work.Commit();

    var code = NewTotp(user.OtpSecret).ComputeTotp();

    Console.WriteLine($"OTP for {email}: {code}");

    context.Response.Redirect("/add-email/verify");
  }

  private static RazorSlice ShowEmailVerify(HttpContext context)
  {
    return Slices.Auth.VerifyEmail.Create();
  }

  private static void EmailVerify(HttpContext context, IUnitOfWork work)
  {
    var userId = long.Parse(context.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    var user = work.UserRepository.Find(userId);

    if (!string.IsNullOrEmpty(user.Email))
    {
      // Email exists for the currently signed in user
      return;
    }

    var task = context.Request.ReadFormAsync();
    var form = task.Result;
    var code = form["code"].ToString().Trim();
    var secret = user.OtpSecret;

    if (string.IsNullOrEmpty(secret))
    {
      return;
    }

    var isValid = NewTotp(secret).VerifyTotp(code, out _, new VerificationWindow(previous: 1));

    if (!isValid)
    {
      // Invalid code
      return;
    }

    var email = form["email"].ToString().Trim().ToLowerInvariant();
    var users = work.UserRepository.FindByEmail(email);

    if (users.Any())
    {
      // Email already in use
      return;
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
    context.Response.Redirect("/");
  }

  private static RazorSlice ShowSignOut()
  {
    return Slices.Auth.SignOut.Create();
  }

  private static void SignOut(HttpContext context, IUnitOfWork work)
  {
    var deviceToken = context.User.FindFirstValue("DeviceToken") ?? string.Empty;

    work.SessionRepository.DeleteByToken(deviceToken);

    var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    var user = work.UserRepository.Find(userId);

    if (string.IsNullOrEmpty(user.Email))
    {
      work.UserRepository.Remove(userId);
    }

    work.Commit();
    context.SignOutAsync();
    context.Response.Redirect("/");
  }

}
