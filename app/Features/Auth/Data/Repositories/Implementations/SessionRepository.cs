namespace Todos.Features.Auth.Data.Repositories.Implementations;

using System.Data;
using Entities;
using Interfaces;

public class SessionRepository(IDbTransaction transaction) :
  RepositoryBase<Session>(transaction), ISessionRepository
{
  
}
