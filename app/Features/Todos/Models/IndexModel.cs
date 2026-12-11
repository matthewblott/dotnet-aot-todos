namespace Todos.Features.Todos.Models;

using Features.Todos.Data.Entities;

public class IndexModel 
{
  public IEnumerable<Todo> Todos { get; set; } = [];
}
