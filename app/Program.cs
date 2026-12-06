using Todos.Models;
using Todos.ViewModels;
using Todos.Slices;
using System.Data.SQLite;

var builder = WebApplication.CreateSlimBuilder(args);

builder.Services.AddOpenApi();

// AppContext.BaseDirectory,
var solutionDirectory = Directory.GetParent(Directory.GetCurrentDirectory())!.FullName;
var databasePath = Path.Combine(solutionDirectory, "storage", "todos.sqlite3");
var connectionString = $"Data Source={databasePath}";

using var work = new UnitOfWork(new SQLiteConnection(connectionString));

var app = builder.Build();

app.UseStaticFiles();

var homeModel = new HomeModel(DateTime.Now);
app.MapGet("/home", () => Home.Create(homeModel));

var todos = work.TodoRepository.All();

// IReadOnlyList<Todo> todos =
// [
//   new() { Title = "Foo", Details = "Foo details", Completed = false },
//   new() { Title = "Bar", Details = "Bar details", Completed = false },
//   new() { Title = "Baz", Details = "Baz details", Completed = true },
// ];

var todosIndexModel = new TodosIndexModel { Todos = todos };

app.MapGet("/todos", () => Todos.Slices.Todos.Index.Create(todosIndexModel));

app.Run();

work.Dispose();
