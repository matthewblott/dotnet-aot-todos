namespace Todos.Features.Todos.Data;

using System.Data;
using Features.Todos.Data.Repositories.Implementations;
using Features.Todos.Data.Repositories.Interfaces;

public class UnitOfWork : IUnitOfWork
{
  private readonly IDbConnection _connection;
  private IDbTransaction _transaction;
  private readonly ITodoRepository _todoRepository;
  
  private bool _disposed;

  public UnitOfWork(IDbConnection connection)
  {
    _connection = connection;
    _connection.Open();
    _transaction = _connection.BeginTransaction();
    _todoRepository = new TodoRepository(_transaction);
  }

  public ITodoRepository TodoRepository => _todoRepository;
  
  public void Commit()
  {
    ObjectDisposedException.ThrowIf(_disposed, this);

    try
    {
      _transaction.Commit();
    }
    catch
    {
      _transaction.Rollback();
      throw;
    }
    finally
    {
      _transaction.Dispose();
      _transaction = _connection.BeginTransaction();
    }
  }

  public void Dispose()
  {
    Dispose(true);
    GC.SuppressFinalize(this);
  }

  private void Dispose(bool disposing)
  {
    if (_disposed)
    {
      return;
    }
  
    _disposed = true;
    
    if(!disposing)
    {
      return;
    }

    _transaction.Dispose();
    _connection.Dispose();
  }

  ~UnitOfWork()
  {
    Dispose(false);
  }

}
