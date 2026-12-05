namespace Todos.Data.Entities;

public class Category
{
  public Category()
  {
    // Products = new HashSet<Product>();
  }

  public int CategoryId { get; set; }
  public string CategoryName { get; set; } = string.Empty;
  public string Description { get; set; } = string.Empty;
  // public ICollection<Product> Products { get; private set; }
}
