using Repositories.Interfaces;

public interface IUnitOfWork : IDisposable, IAsyncDisposable
{
  // ICategoryRepository CategoryRepository { get; }
  
  void Commit();
  Task CommitAsync(CancellationToken cancellationToken = default);
}
