using System.Data.SQLite;
using Todos.Features.Todos.Data;
using Todos.Extensions;
using IAuthUnitOfWork = Todos.Features.Auth.Data.IUnitOfWork;
using AuthUnitOfWork = Todos.Features.Auth.Data.UnitOfWork;

var builder = WebApplication.CreateSlimBuilder(args);

builder.Services.AddOpenApi();

// AppContext.BaseDirectory,
var solutionFolder = Directory.GetParent(Directory.GetCurrentDirectory())!.FullName;
// var solutionFolder = Directory.GetCurrentDirectory();
var storageFolder = Path.Combine(solutionFolder, "storage");
var todosPath = Path.Combine(storageFolder, "todos.sqlite3"); 
var connectionString = $"Data Source={todosPath}";

builder.Services.AddScoped<IUnitOfWork>(_ =>
  new UnitOfWork(new SQLiteConnection(connectionString)));

var authPath = Path.Combine(storageFolder, "auth.sqlite3"); 
var authConnectionString = $"Data Source={authPath}";

builder.Services.AddScoped<IAuthUnitOfWork>(_ =>
  new AuthUnitOfWork(new SQLiteConnection(authConnectionString)));
builder.Services.AddAuthenticationServices();
builder.Services.AddAuthorizationServices();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();
app.UseStaticFiles();

Todos.Features.StaticPages.Routes.MapRoutes(app);
Todos.Features.Auth.Routes.MapRoutes(app);
Todos.Features.Todos.Routes.MapRoutes(app);

app.Run();
