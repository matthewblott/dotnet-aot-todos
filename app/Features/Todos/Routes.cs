namespace Todos.Features.Todos;

using Models;
using RazorSlices;
using Features.Todos.Data;
using Features.Todos.Data.Entities;
using Microsoft.AspNetCore.Mvc;

public static partial class Routes
{
  public static void MapRoutes(IEndpointRouteBuilder app)
  {
    // Index display /todos
    // Show display /todos/{todoId} 
    // Edit display /todos/{todoId}/edit
    // New display /todos/new
    // Create action /todos (post) 
    // Update action /todos/{todoId} (put)
    // Destroy action /todos/{todoId} (delete)

    var routes = app.MapGroup("").RequireAuthorization();

    routes.MapGet("/todos", Index);
    routes.MapGet("/todos/new", New);
    routes.MapPost("/todos", Create);
    routes.MapGet("/todos/{todoId}", Edit);
    routes.MapPut("/todos/{todoId}", Update);
    routes.MapDelete("/todos/{todoId}", Delete);
  }

  private static RazorSlice<IndexModel> Index(IUnitOfWork work)
  {
    var todos = work.TodoRepository.All();
    var model = new IndexModel { Todos = todos };

    return Slices.Todos.Index.Create(model);
  }

  private static RazorSlice<NewModel> New(HttpContext context, IUnitOfWork work)
  {
    var model = new NewModel();
    return Slices.Todos.New.Create(model);
  }

  private static void Create(IFormCollection form, HttpContext context, IUnitOfWork work)
  {
    var title = form["Title"].ToString().Trim();
    var details = form["Details"].ToString().Trim();

    var todo = new Todo
    {
      Title = title,
      Details = details,
    };

    work.TodoRepository.Add(todo);
    work.Commit();
    context.Response.Redirect("/todos");
  }

  private static RazorSlice<EditModel> Edit(int todoId, HttpContext context, IUnitOfWork work)
  {
    var todo = work.TodoRepository.Find(todoId);
    var model = new EditModel { Todo = todo };

    return Slices.Todos.Edit.Create(model);
  }

  private static void Update(int todoId, IFormCollection form, HttpContext context, [FromServices] IUnitOfWork work)
  {
    var title = form["Title"].ToString().Trim();
    var details = form["Details"].ToString().Trim();
    var createdAt = Convert.ToDateTime(form["CreatedAt"].ToString().Trim());

    var todo = new Todo
    {
      TodoId = todoId,
      Title = title,
      Details = details,
      CreatedAt = createdAt, 
      UpdatedAt = DateTime.Now,
    };

    work.TodoRepository.Update(todo);
    work.Commit();
    context.Response.Redirect("/todos");
  }

  private static void Delete(int todoId, HttpContext context, IUnitOfWork work)
  {
    work.TodoRepository.Remove(todoId);
    work.Commit();
    context.Response.Redirect("/todos");
  }

}
