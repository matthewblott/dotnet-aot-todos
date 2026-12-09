namespace Todos.Features.Todos;

using Models;
using RazorSlices;
using Features.Todos.Data;

public static partial class Routes
{
  public static void MapRoutes(IEndpointRouteBuilder app)
  {
    app.MapGet("/todos", Index);
  }

  private static RazorSlice<TodosIndexModel> Index(IUnitOfWork work)
  {
    var todos = work.TodoRepository.All();

    work.Dispose();

    var model = new TodosIndexModel { Todos = todos };

    return Slices.Todos.Index.Create(model);
  }
}
