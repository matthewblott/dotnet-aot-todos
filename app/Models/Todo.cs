namespace Todos.Models;

public class Todo
{
  public string Title { get; set; } = string.Empty; 
  public string Details { get; set; } = string.Empty;
  public bool Completed { get; set; }
}
