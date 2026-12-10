namespace Todos.Features.Auth.Data.Repositories.Implementations;

using System.Data;
using Entities;
using Interfaces;

public class SessionRepository(IDbTransaction transaction) :
  RepositoryBase<Session>(transaction), ISessionRepository
{
  public IEnumerable<Session> FindByToken(string deviceToken) =>
    Query(
      $"select {string.Join(",", Session.Columns)} from {Session.TableName} where Devicetoken = @deviceToken",
      Session.Read,
      cmd => cmd.AddParam("@deviceToken", deviceToken));

  public void DeleteByToken(string deviceToken)
  {
    using var cmd = Cmd($"delete from {Session.TableName} where DeviceToken = @deviceToken");
    cmd.AddParam("@deviceToken", deviceToken);
    cmd.ExecuteNonQuery();
  }

}
