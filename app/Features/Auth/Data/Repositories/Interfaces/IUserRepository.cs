namespace Todos.Features.Auth.Data.Repositories.Interfaces;

using Entities;

public interface IUserRepository : IRepositoryBase<User>
{
  IEnumerable<User> FindByEmail(string email);
}
