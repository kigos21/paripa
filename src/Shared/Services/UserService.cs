using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using Npgsql;
using Paripa.Domain;
using Paripa.Infra;

namespace Paripa.Shared.Services;

class UserService(AppDbContext db)
{
  private readonly AppDbContext _db = db;

  public async Task<User> GetOrCreateAsync(
    string authUserId,
    CancellationToken cancellationToken = default
  )
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(authUserId);

    var user = await _db.Users.SingleOrDefaultAsync(
      user => user.AuthUserId == authUserId,
      cancellationToken
    );

    if (user is null)
    {
      user = new User { AuthUserId = authUserId };
      _db.Users.Add(user);

      try
      {
        await _db.SaveChangesAsync(cancellationToken);
      }
      catch (DbUpdateException exception)
        when (exception.InnerException
            is PostgresException
            {
              SqlState: PostgresErrorCodes.UniqueViolation,
              ConstraintName: "ux_users_auth_user_id",
            }
        )
      {
        // Another request created this user after our initial lookup.
        _db.Entry(user).State = EntityState.Detached;

        user = await _db.Users.SingleAsync(
          user => user.AuthUserId == authUserId,
          cancellationToken
        );
      }
    }

    return user;
  }
}
