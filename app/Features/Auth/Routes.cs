namespace Todos.Features.Auth;

using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using OtpNet;
using RazorSlices;
using Features.Auth.Data;
using Features.Auth.Data.Entities;
using Services;

public static partial class Routes
{
  static Totp NewTotp(string secret) => new(Base32Encoding.ToBytes(secret), step: 300);

  public static void MapRoutes(IEndpointRouteBuilder app)
  {
    var routes = app.MapGroup("auth");

    routes.MapGet(string.Empty, Index);
    routes.MapGet("/new", New);
    routes.MapPost("/send", Send);
    routes.MapGet("/verify", Verify);
    routes.MapPost("/verify", Create);
    routes.MapPost("/guest", Guest);
  }

  private static IResult Index(HttpContext context, IAntiforgery antiforgery)
  {
    var user = context.User;
    var userValue = user?.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? 0.ToString();
    var userId = long.Parse(userValue);

    if(userId > 0)
    {
      return Results.Redirect($"/{userId}");
    }

    var tokens = antiforgery.GetAndStoreTokens(context);
    return Views.Index.Create(tokens);
  }

  private static RazorSlice<AntiforgeryTokenSet> New(HttpContext context, IAntiforgery antiforgery)
  {
    var tokens = antiforgery.GetAndStoreTokens(context);
    return Views.New.Create(tokens);
  }

  private static IResult Send(
    HttpContext context,
    IFormCollection form,
    IAntiforgery antiforgery,
    [FromServices] IUnitOfWork work,
    [FromServices] IEmailService emailService)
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

    emailService.SendSignInCodeAsync(email.Trim(), code);

    var url = QueryHelpers.AddQueryString("/auth/verify", "email", email);

    return Results.Redirect(url);
  }

  private static RazorSlice<AntiforgeryTokenSet> Verify(string email, HttpContext context, IAntiforgery antiforgery)
  {
    Console.WriteLine($"Email from the query string is : {email}");
    var tokens = antiforgery.GetAndStoreTokens(context);
    return Views.Verify.Create(tokens);
  }

  private static IResult Create(HttpContext context, IAntiforgery antiforgery, [FromServices] IUnitOfWork work)
  {
    var task = context.Request.ReadFormAsync();
    var form = task.Result;
    var email = form["email"].ToString();
    var users = work.UserRepository.FindByEmail(email);
    var isNew = !users.Any();

    if (isNew)
    {
      // User doesn't exist for the supplied email
      return Results.BadRequest();
    }

    var user = users.First();
    var code = form["code"].ToString().Trim();
    var isValid = NewTotp(user.OtpSecret).VerifyTotp(code, out _, new VerificationWindow(previous: 1));

    if (!isValid)
    {
      // The supplied code isn't valid
      return Results.BadRequest();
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
    
    // Check the user's database exists, if it's a new user then it will need to be created.
    var solutionFolder = Directory.GetParent(Directory.GetCurrentDirectory())!.FullName;
    var storageFolder = Path.Combine(solutionFolder, "storage");
    var sourceFile = Path.Combine(storageFolder, "todos.sqlite3");
    var targetFile = Path.Combine(storageFolder, "tenants", $"{user.UserId}.sqlite3");
    
    if(!File.Exists(targetFile))
    {
      File.Copy(sourceFile, targetFile);
    }

    context.SignInAsync(new ClaimsPrincipal(identity), new AuthenticationProperties { IsPersistent = true });
    return Results.Redirect($"/{user.UserId}");
  }

  private static IResult Guest(HttpContext context, IAntiforgery antiforgery, [FromServices] IUnitOfWork work)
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

    var solutionFolder = Directory.GetParent(Directory.GetCurrentDirectory())!.FullName;
    var storageFolder = Path.Combine(solutionFolder, "storage");
    var sourceFile = Path.Combine(storageFolder, "todos.sqlite3");
    var targetFile = Path.Combine(storageFolder, "tenants", $"{userId}.sqlite3");

    File.Copy(sourceFile, targetFile);

    context.SignInAsync(new ClaimsPrincipal(identity), new AuthenticationProperties { IsPersistent = true });
    return Results.Redirect($"/{userId}");
  }

}
