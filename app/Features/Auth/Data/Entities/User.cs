namespace Todos.Features.Auth.Data.Entities;

[AuthEntity]
public partial class User
{
  public int UserId { get; set; }
  public string Email { get; set; } = string.Empty; 
  public string OtpSecret { get; set; } = string.Empty;
  public bool OtpEnabled { get; set; }
  public DateTime CreatedAt { get; set; } = DateTime.Now;
  public DateTime UpdatedAt { get; set; } = DateTime.Now;
}
