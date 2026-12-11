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

public static partial class Routes
{
  static Totp NewTotp(string secret) => new(Base32Encoding.ToBytes(secret), step: 300);

  // var email = WebUtility.HtmlEncode(http.User.FindFirstValue(ClaimTypes.Email) ?? "guest");

  // auth/guest
  // auth/add-email (get)
  // auth/add-email (post)
  // auth/add-email/verify

  public static void MapRoutes(IEndpointRouteBuilder app)
  {
    app.MapGet("/sign-in", SignIn);
    app.MapPost("/sign-in", SendCode);
    app.MapPost("/sign-in/guest", GuestSignIn);
    app.MapGet("/verify", EnterCode);
    app.MapPost("/verify", VerifyCode);
    app.MapGet("/sign-out", SignOut);
    app.MapPost("/sign-out", DeleteSession);
  }

  private static RazorSlice SignIn()
  {
    return Slices.Auth.SignIn.Create();
  }

  private static void SendCode(HttpContext context, IUnitOfWork work)
  {
    var task = context.Request.ReadFormAsync();
    var form = task.Result;
    var email = form["email"].ToString().Trim().ToLowerInvariant();
    var users = work.UserRepository.FindByEmail(email);
    var isNew = !users.Any();
    var user = isNew ? new User{ Email = email } : users.First();
    
    if(isNew)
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
    
    context.Response.Redirect("/verify");
  }

  private static RazorSlice EnterCode()
  {
    return Slices.Auth.Verify.Create();
  }

  private static void VerifyCode(HttpContext context, IUnitOfWork work)
  {
    var task = context.Request.ReadFormAsync();
    var form = task.Result;
    var email = form["email"].ToString();
    var users = work.UserRepository.FindByEmail(email);
    var isNew = !users.Any();
    
    if(isNew)
    {
      // User doesn't exist for the supplied email
      return;
    }

    var user = users.First();
    var code = form["code"].ToString().Trim();
    
    var isValid = NewTotp(user.OtpSecret).VerifyTotp(code, out _, new VerificationWindow(previous: 1));      
    
    if(!isValid)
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

  private static RazorSlice SignOut()
  {
    return Slices.Auth.SignOut.Create();
  }

  private static void DeleteSession(HttpContext context, IUnitOfWork work)
  {
    var deviceToken = context.User.FindFirstValue("DeviceToken") ?? string.Empty;

    work.SessionRepository.DeleteByToken(deviceToken);

    var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    var user = work.UserRepository.Find(userId);

    if(string.IsNullOrEmpty(user.Email))
    {
      work.UserRepository.Remove(userId);
    }

    work.Commit();  
    context.SignOutAsync();
    context.Response.Redirect("/");
  }

}
