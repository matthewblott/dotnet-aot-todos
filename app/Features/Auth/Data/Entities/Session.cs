namespace Todos.Features.Auth.Data.Entities;

[AuthEntity]
public partial class Session
{
  public int SessionId { get; set; }
  public string Email { get; set; } = string.Empty; 
  public string OtpSecret { get; set; } = string.Empty;
  public bool OtpEnabled { get; set; }
  public DateTime CreatedAt { get; set; }
  public DateTime UpdatedAt { get; set; }
}
