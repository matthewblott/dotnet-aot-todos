namespace Todos.Features.Todos.Models;

using Microsoft.AspNetCore.Antiforgery;
using Features.Todos.Data.Entities;

public class NewModel 
{
  public Todo Todo { get; set; } = new Todo();
  public AntiforgeryTokenSet Tokens { get; set; }
}
