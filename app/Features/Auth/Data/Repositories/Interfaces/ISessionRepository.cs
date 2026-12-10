namespace Todos.Features.Auth.Data.Repositories.Interfaces;

using Entities;

public interface ISessionRepository : IRepositoryBase<Session>
{
  IEnumerable<Session> FindByToken(string deviceToken);
  void DeleteByToken(string deviceToken);
}
