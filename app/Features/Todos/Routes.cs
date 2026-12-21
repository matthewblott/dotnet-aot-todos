namespace Todos.Features.Todos;

using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using RazorSlices;
using Features.Todos.Data;
using Features.Todos.Data.Entities;
using Models;
using Services;

public static partial class Routes
{
  public static void MapRoutes(IEndpointRouteBuilder app)
  {
    var routes = app.MapGroup(string.Empty);
    
    routes.MapGet("/todos", Index);
    routes.MapGet("/todos/new", New);
    routes.MapPost("/todos", Create);
    routes.MapGet("/todos/{todoId}", Edit);
    routes.MapPut("/todos/{todoId}", Update);
    routes.MapDelete("/todos/{todoId}", Delete);
  }

  private static RazorSlice<PagedResult<Todo>> Index(
    int? page,
    int? size,
    [FromHeader(Name = "Turbo-Frame")] string? turboFrame,
    [FromServices] IUnitOfWork work)
  {
    var model = work.TodoRepository.Page(page ?? 1, size ?? 10, orderBy: nameof(Todo.CreatedAt), true);

    return turboFrame is null
      ? Views.Index.Create(model)
      : Views._Frame.Create(model);
  }

  private static RazorSlice<NewModel> New(
    HttpContext context,
    IAntiforgery antiforgery,
    [FromServices] IUnitOfWork work)
  {
    var model = new NewModel
    {
      Tokens = antiforgery.GetAndStoreTokens(context),
    };
    return Views.New.Create(model);
  }

  private static IResult Create(
    IFormCollection form,
    HttpContext context,
    ICurrentUser user,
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

    return Results.Redirect($"/{user.UserId}/todos");
  }

  private static RazorSlice<EditModel> Edit(
    int todoId,
    HttpContext context,
    IAntiforgery antiforgery,
    [FromServices] IUnitOfWork work)
  {
    var todo = work.TodoRepository.Find(todoId)!;
    var model = new EditModel
    {
      Todo = todo,
      Tokens = antiforgery.GetAndStoreTokens(context),
    };

    return Views.Edit.Create(model);
  }

  private static IResult Update(
    int todoId,
    IFormCollection form,
    HttpContext context,
    ICurrentUser user,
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
    
    return Results.Redirect($"/{user.UserId}/todos");
  }

  private static IResult Delete(
    int todoId,
    HttpContext context,
    ICurrentUser user,
    IAntiforgery antiforgery,
    [FromServices] IUnitOfWork work)
  {
    if (!antiforgery.IsRequestValidAsync(context).GetAwaiter().GetResult())
    {
      return Results.BadRequest();
    }

    work.TodoRepository.Remove(todoId);
    work.Commit();
    
    return Results.Redirect($"/{user.UserId}/todos");
  }

}
