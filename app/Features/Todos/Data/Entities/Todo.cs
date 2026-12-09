namespace Todos.Features.Todos.Data.Entities;

[Entity]
public partial class Todo
{
  public int TodoId { get; set; }
  public string Title { get; set; } = string.Empty; 
  public string Details { get; set; } = string.Empty;
  public bool Completed { get; set; }
  public DateTime CreatedAt { get; set; }
  public DateTime UpdatedAt { get; set; }
}
