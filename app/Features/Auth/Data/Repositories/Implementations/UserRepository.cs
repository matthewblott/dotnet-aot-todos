namespace Todos.Features.Auth.Data.Repositories.Implementations;

using System.Data;
using Entities;
using Interfaces;

public class UserRepository(IDbTransaction transaction) :
  RepositoryBase<User>(transaction), IUserRepository
{
  public IEnumerable<User> FindByEmail(string email) =>
    Query(
      $"select {string.Join(",", User.Columns)} from {User.TableName} where Email = @email",
      User.Read,
      cmd => cmd.AddParam("@email", email));
}
