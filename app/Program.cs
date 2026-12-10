using System.Security.Claims;
using Dapper;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Todos.ViewModels;
using Todos.Slices;
using System.Data.SQLite;
using Todos.Features.Todos.Data;
using IAuthUnitOfWork = Todos.Features.Auth.Data.IUnitOfWork;
using AuthUnitOfWork = Todos.Features.Auth.Data.UnitOfWork;

var builder = WebApplication.CreateSlimBuilder(args);

builder.Services.AddOpenApi();

// AppContext.BaseDirectory,
var solutionFolder = Directory.GetParent(Directory.GetCurrentDirectory())!.FullName;
var storageFolder = Path.Combine(solutionFolder, "storage");
var todosPath = Path.Combine(storageFolder, "todos.sqlite3"); 
var connectionString = $"Data Source={todosPath}";

builder.Services.AddScoped<IUnitOfWork>(_ =>
  new UnitOfWork(new SQLiteConnection(connectionString)));

var authPath = Path.Combine(storageFolder, "auth.sqlite3"); 
var authConnectionString = $"Data Source={authPath}";

builder.Services.AddScoped<IAuthUnitOfWork>(_ =>
  new AuthUnitOfWork(new SQLiteConnection(authConnectionString)));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
  .AddCookie(options =>
  {
    options.LoginPath = "/sign-in";
    options.ExpireTimeSpan = TimeSpan.FromDays(30);
    // The cookie is only valid while its session row still exists.
    options.Events.OnValidatePrincipal = async context =>
    {
      var deviceToken = context.Principal?.FindFirstValue("DeviceToken");
      var work = new AuthUnitOfWork(new SQLiteConnection(authConnectionString));
      var sessions = work.SessionRepository.FindByToken(deviceToken ?? string.Empty);
      var sessionExists = sessions.Any();
      work.Dispose();

      // using var db = new SQLiteConnection(authConnectionString);
      // var count = await db.ExecuteScalarAsync<long>(
      //   "select count(*) from Sessions where DeviceToken = @deviceToken", new { deviceToken });

      if (!sessionExists)
      // if (count == 0)
      {
        context.RejectPrincipal();
        await context.HttpContext.SignOutAsync();
      }
    };
  });
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();
app.UseStaticFiles();

// auth/sign-in (get)
// auth/sign-in (post)
// auth/verify (get)
// auth/verify (post)
// auth/guest
// auth/add-email (get)
// auth/add-email (post)
// auth/add-email/verify
// auth/sign-out (post)

app.MapGet("/home", () => Home.Create(new HomeModel(DateTime.Now)));

Todos.Features.Auth.Routes.MapRoutes(app);
Todos.Features.Todos.Routes.MapRoutes(app);

app.Run();
