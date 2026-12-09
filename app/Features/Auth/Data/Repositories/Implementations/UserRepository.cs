namespace Todos.Features.Auth.Data.Repositories.Implementations;

using System.Data;
using Entities;
using Interfaces;

public class UserRepository(IDbTransaction transaction) :
  RepositoryBase<User>(transaction), IUserRepository
{
  
}
