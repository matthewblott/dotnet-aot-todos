namespace Todos.Features.Todos.Data.Repositories.Implementations;

using System.Data;
using Entities;
using Interfaces;

public class TodoRepository(IDbTransaction transaction) :
  RepositoryBase<Todo>(transaction), ITodoRepository
{
  
}
