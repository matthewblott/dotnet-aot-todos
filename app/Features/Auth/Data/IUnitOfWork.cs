namespace Todos.Features.Auth.Data;

using Features.Auth.Data.Repositories.Interfaces;

public interface IUnitOfWork : IDisposable
{
  IUserRepository UserRepository { get; }
  ISessionRepository SessionRepository { get; }  

  void Commit();
}
