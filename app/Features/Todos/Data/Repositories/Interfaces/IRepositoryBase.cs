namespace Todos.Features.Todos.Data.Repositories.Interfaces;

public interface IRepositoryBase<T> where T : class
{
  IEnumerable<T> All();
  T Find(object id);
  object Add(T entity);
  void Update(T entity);
  void Remove(object id);
}

