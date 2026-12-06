namespace Todos.ViewModels;

// using System.Collections;

// using Models;

using Data.Entities;

public class TodosIndexModel 
{
  // public string AntiforgeryToken { get; set; } = string.Empty;

  // public IReadOnlyList<Todo> Todos { get; set; } =
  // [
  //   new() { Title = "Foo", Details = "Foo details", Completed = false },
  //   new() { Title = "Bar", Details = "Bar details", Completed = false },
  //   new() { Title = "Baz", Details = "Baz details", Completed = true },
  // ];

  public IEnumerable<Todo> Todos { get; set; } = [];
}
