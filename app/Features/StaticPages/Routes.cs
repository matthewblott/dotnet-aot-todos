namespace Todos.Features.StaticPages;

using RazorSlices;

public static partial class Routes
{
  public static void MapRoutes(IEndpointRouteBuilder app)
  {
    app.MapGet("/", Index);
  }

  private static RazorSlice Index()
  {
    return Slices.StaticPages.Index.Create();
  }
}
