namespace Todos.Data.Repositories.Interfaces;

public interface IRepositoryBase<T> where T : class
{
  IEnumerable<T> All();
  Task<IEnumerable<T>> AllAsync();
  T Find(object id);
  Task<T> FindAsync(object id);
  object Add(T entity);
  Task<object> AddAsync(T entity);
  void Update(T entity);
  Task UpdateAsync(T entity);
  void Remove(object id);
  Task RemoveAsync(object id);
}

