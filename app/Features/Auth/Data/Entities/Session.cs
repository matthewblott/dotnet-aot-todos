namespace Todos.Features.Auth.Data.Entities;

[AuthEntity]
public partial class Session
{
  public int SessionId { get; set; }
  public int UserId { get; set; }
  public string Devicetoken { get; set; } = string.Empty;
  public DateTime CreatedAt { get; set; } = DateTime.Now;
  public DateTime UpdatedAt { get; set; } = DateTime.Now;
}
