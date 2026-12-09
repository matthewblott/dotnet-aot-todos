namespace Todos.Features.Todos.Data;

using Features.Todos.Data.Repositories.Interfaces;

public interface IUnitOfWork : IDisposable
{
  ITodoRepository TodoRepository { get; }
  
  void Commit();
}
