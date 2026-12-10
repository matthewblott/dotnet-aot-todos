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

  public static void MapRoutes(IEndpointRouteBuilder app)
  {
    app.MapGet("/sign-in", SignIn);
    app.MapPost("/sign-in", SendCode);
    app.MapGet("/verify", EnterCode);
    app.MapPost("/verify", VerifyCode);
    app.MapGet("/sign-out", SignOut);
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
    // var now = DateTime.Now;
    // var user = isNew ? new User{ Email = email, CreatedAt = now, UpdatedAt = now } : users.First();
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
        new Claim(ClaimTypes.Email, email),
        new Claim("DeviceToken", deviceToken),
      ],
      CookieAuthenticationDefaults.AuthenticationScheme
    );

    context.SignInAsync(new ClaimsPrincipal(identity), new AuthenticationProperties { IsPersistent = true });
    // context.Response.Redirect("/");
  }

  private static RazorSlice SignOut(HttpContext context, IUnitOfWork work)
  {
    var deviceToken = context.User.FindFirstValue("DeviceToken");
    
    work.SessionRepository.DeleteByToken(deviceToken);
    work.Commit();  
    context.SignOutAsync();

    return Slices.Auth.SignOut.Create();
  }

}
