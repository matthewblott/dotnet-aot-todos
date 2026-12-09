namespace Todos.Features.Todos.Models;

using Features.Todos.Data.Entities;

public class TodosIndexModel 
{
  public IEnumerable<Todo> Todos { get; set; } = [];
}
