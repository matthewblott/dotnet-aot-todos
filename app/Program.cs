using System.Data.SQLite;
using Todos.Features.Todos.Data;
using Todos.Extensions;
using IAuthUnitOfWork = Todos.Features.Auth.Data.IUnitOfWork;
using AuthUnitOfWork = Todos.Features.Auth.Data.UnitOfWork;

var builder = WebApplication.CreateSlimBuilder(args);

builder.Services.AddOpenApi();

var solutionFolder = Directory.GetParent(Directory.GetCurrentDirectory())!.FullName;
var storageFolder = Path.Combine(solutionFolder, "storage");
var todosPath = Path.Combine(storageFolder, "todos.sqlite3"); 
var connStr = $"Data Source={todosPath}";
var authPath = Path.Combine(storageFolder, "auth.sqlite3"); 
var authConnStr = $"Data Source={authPath}";

builder.Services.AddScoped<IUnitOfWork>(_ => new UnitOfWork(new SQLiteConnection(connStr)));
builder.Services.AddScoped<IAuthUnitOfWork>(_ => new AuthUnitOfWork(new SQLiteConnection(authConnStr)));
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();
builder.Services.AddAuthenticationServices();
builder.Services.AddAuthorizationServices();
builder.Services.AddAntiforgery();

var app = builder.Build();

app.UseHttpMethodOverride(new HttpMethodOverrideOptions { FormFieldName = "_method" });
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();
app.UseStaticFiles();

Todos.Features.StaticPages.Routes.MapRoutes(app);
Todos.Features.Auth.Routes.MapRoutes(app);
Todos.Features.Todos.Routes.MapRoutes(app);

app.Run();
