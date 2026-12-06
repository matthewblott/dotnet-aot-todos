using Todos.Data.Repositories.Interfaces;

public interface IUnitOfWork : IDisposable
{
  ITodoRepository TodoRepository { get; }
  
  void Commit();
}
