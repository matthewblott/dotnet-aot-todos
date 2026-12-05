using Todos.Models;
using Todos.ViewModels;
using Todos.Slices;

var builder = WebApplication.CreateSlimBuilder(args);

builder.Services.AddOpenApi();


var app = builder.Build();

app.UseStaticFiles();

var homeModel = new HomeModel(DateTime.Now);
app.MapGet("/home", () => Home.Create(homeModel));

IReadOnlyList<Todo> todos =
[
  new() { Title = "Foo", Details = "Foo details", Completed = false },
  new() { Title = "Bar", Details = "Bar details", Completed = false },
  new() { Title = "Baz", Details = "Baz details", Completed = true },
];

var todosIndexModel = new TodosIndexModel { Todos = todos };

app.MapGet("/todos", () => Todos.Slices.Todos.Index.Create(todosIndexModel));

app.Run();
