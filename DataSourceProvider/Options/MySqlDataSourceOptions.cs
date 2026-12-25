using Microsoft.EntityFrameworkCore;

namespace Gears.Data.MySql;

/// <summary>
/// MySql provider options: database settings plus the action that configures the
/// <see cref="DbContextOptionsBuilder"/> (e.g. calling <c>UseMySql</c>).
/// </summary>
public class MySqlDataSourceOptions : EntityFrameworkProviderOptions<DbContextOptionsBuilder>
{
}
