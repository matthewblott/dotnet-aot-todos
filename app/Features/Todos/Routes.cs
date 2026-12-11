namespace Todos.Features.Todos;

using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using RazorSlices;
using Features.Todos.Data;
using Features.Todos.Data.Entities;
using Models;

public static partial class Routes
{
  public static void MapRoutes(IEndpointRouteBuilder app)
  {
    var routes = app.MapGroup("").RequireAuthorization();

    routes.MapGet("/{userId}/todos", Index);
    routes.MapGet("/{userId}/todos/new", New);
    routes.MapPost("/{userId}/todos", Create);
    routes.MapGet("/{userId}/todos/{todoId}", Edit);
    routes.MapPut("/{userId}/todos/{todoId}", Update);
    routes.MapDelete("/{userId}/todos/{todoId}", Delete);
  }

  private static RazorSlice<IndexModel> Index(
    int userId,
    [FromServices] IUnitOfWork work)
  {
    var todos = work.TodoRepository.All();
    var model = new IndexModel { Todos = todos };

    return Slices.Todos.Index.Create(model);
  }

  private static RazorSlice<NewModel> New(
    int userid,
    HttpContext context,
    IAntiforgery antiforgery,
    [FromServices] IUnitOfWork work)
  {
    var model = new NewModel
    {
      Tokens = antiforgery.GetAndStoreTokens(context),
    };
    return Slices.Todos.New.Create(model);
  }

  private static IResult Create(
    int userId,
    IFormCollection form,
    HttpContext context,
    IAntiforgery antiforgery,
    [FromServices] IUnitOfWork work)
  {
    if (!antiforgery.IsRequestValidAsync(context).GetAwaiter().GetResult())
    {
      return Results.BadRequest();
    }

    var title = form["Title"].ToString().Trim();
    var details = form["Details"].ToString().Trim();

    var todo = new Todo
    {
      Title = title,
      Details = details,
    };

    work.TodoRepository.Add(todo);
    work.Commit();

    return Results.Redirect($"/{userId}/todos");
  }

  private static RazorSlice<EditModel> Edit(
    int userId,
    int todoId,
    HttpContext context,
    IAntiforgery antiforgery,
    [FromServices] IUnitOfWork work)
  {
    var todo = work.TodoRepository.Find(todoId);
    var model = new EditModel
    {
      Todo = todo,
      Tokens = antiforgery.GetAndStoreTokens(context),
    };

    return Slices.Todos.Edit.Create(model);
  }

  private static IResult Update(
    int userId,
    int todoId,
    IFormCollection form,
    HttpContext context,
    IAntiforgery antiforgery,
    [FromServices] IUnitOfWork work)
  {
    if (!antiforgery.IsRequestValidAsync(context).GetAwaiter().GetResult())
    {
      return Results.BadRequest();
    }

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
    
    return Results.Redirect($"/{userId}/todos");
  }

  private static IResult Delete(
    int userId,
    int todoId,
    HttpContext context,
    IAntiforgery antiforgery,
    [FromServices] IUnitOfWork work)
  {
    if (!antiforgery.IsRequestValidAsync(context).GetAwaiter().GetResult())
    {
      return Results.BadRequest();
    }

    work.TodoRepository.Remove(todoId);
    work.Commit();
    
    return Results.Redirect($"/{userId}/todos");
  }

}
