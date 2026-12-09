namespace Todos.Features.Auth;

using System.Net;
using System.Security.Claims;
using System.Security.Cryptography;
using Dapper;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using OtpNet;
using RazorSlices;
using Microsoft.AspNetCore.Http;
using Features.Auth.Data;
using Features.Auth.Data.Entities;

public static partial class Routes
{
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

    var user = work.UserRepository.Find(email);

    if(user is null) {
      user = new User
      {
        Email = email
      };

      work.UserRepository.Add(user);
    }
    else {

    } 

    // await db.ExecuteAsync(
    //   "insert into Users (Email) select @email where not exists (select 1 from Users where Email = @email)",
    //   new { email });

    // var user = await db.QuerySingleAsync<User>(
    //   "select UserId, OtpSecret from Users where Email = @email", new { email });

    // var secret = user.OtpSecret;
    // if (secret is null)
    // {
    //   secret = Base32Encoding.ToString(KeyGeneration.GenerateRandomKey(20));
    //   await db.ExecuteAsync(
    //     "update Users set OtpSecret = @secret, UpdatedAt = current_timestamp where UserId = @UserId",
    //     new { secret, user.UserId });
    // }

    // var code = NewTotp(secret).ComputeTotp();
    var code = "123456"; 
    Console.WriteLine($"OTP for {email}: {code}");
    
    context.Response.Redirect("/verify");
  }

  private static RazorSlice EnterCode()
  {
    return Slices.Auth.Verify.Create();
  }

  private static void VerifyCode(HttpContext context)
  {
    var task = context.Request.ReadFormAsync();
    var form = task.Result;
    // var email = form["email"].ToString();
    var code = form["code"].ToString().Trim();

    // var user = await db.QuerySingleOrDefaultAsync<User>(
    //   "select UserId, OtpSecret from Users where Email = @email", new { email });

    // if (user?.OtpSecret is null ||
    //   !NewTotp(user.OtpSecret).VerifyTotp(code, out _, new VerificationWindow(previous: 1)))
    // {
    //   return VerifyPage(email, "That code is not valid.");
    // }

    // await db.ExecuteAsync(
    //   "update Users set OtpEnabled = 1, UpdatedAt = current_timestamp where UserId = @UserId", new { user.UserId });
    //
    // var deviceToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
    // await db.ExecuteAsync(
    //   "insert into Sessions (DeviceToken, UserId) values (@deviceToken, @UserId)", new { deviceToken, user.UserId });

    // var identity = new ClaimsIdentity(
    //   [
    //     new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
    //       new Claim(ClaimTypes.Email, email),
    //       new Claim("DeviceToken", deviceToken),
    //     ],
    //   CookieAuthenticationDefaults.AuthenticationScheme);
    // await http.SignInAsync(new ClaimsPrincipal(identity), new AuthenticationProperties { IsPersistent = true });

    context.Response.Redirect("/");
  }

  private static RazorSlice SignOut()
  {
    return Slices.Auth.SignOut.Create();
  }

  private static IResult SeeOther(HttpContext context, string location)
  {
    context.Response.StatusCode = StatusCodes.Status303SeeOther;
    context.Response.Headers.Location = location;
    return Results.Empty;
  }

}
