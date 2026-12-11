namespace Todos.Features.Todos;

using Models;
using RazorSlices;
using Features.Todos.Data;
using Microsoft.AspNetCore.Authorization;

public static partial class Routes
{
  public static void MapRoutes(IEndpointRouteBuilder app)
  {
    app.MapGet("/todos", Index);

    // var secure = app.MapGroup("").RequireAuthorization();
    // secure.MapGet("/todos", Todos);

  }

  [Authorize]
  private static RazorSlice<TodosIndexModel> Index(IUnitOfWork work)
  {
    var todos = work.TodoRepository.All();
    var model = new TodosIndexModel { Todos = todos };

    return Slices.Todos.Index.Create(model);
  }
}
